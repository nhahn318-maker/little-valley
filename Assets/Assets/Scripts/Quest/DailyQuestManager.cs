using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class DailyQuestManager : MonoBehaviour
{
    public static DailyQuestManager Instance { get; private set; }
    
    [Header("Quest Database")]
    [Tooltip("Danh sách tất cả quest có thể được giao")]
    public List<QuestData> availableQuests = new List<QuestData>();
    
    [Header("Daily Quest Settings")]
    [Tooltip("Số quest được giao mỗi ngày")]
    public int questsPerDay = 4;
    
    [Header("Refs")]
    public Player player;
    public Wallet wallet;
    
    private List<Quest> currentQuests = new List<Quest>();
    private DateTime lastQuestDate;
    private const string LAST_QUEST_DATE_KEY = "LastQuestDate";
    private const string CURRENT_QUESTS_KEY = "CurrentQuests";
    
    public System.Action<Quest> OnQuestAssigned;
    public System.Action<Quest> OnQuestProgressUpdated;
    public System.Action<Quest> OnQuestCompleted;
    
    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        
        if (player == null)
            player = FindObjectOfType<Player>();
        
        if (wallet == null)
            wallet = FindObjectOfType<Wallet>();
    }
    
    void Start()
    {
        StartCoroutine(CoInitializeQuests());
    }
    
    private IEnumerator CoInitializeQuests()
    {
        // Chờ Firebase user sẵn sàng
        yield return new WaitUntil(() => LoadDataManager.firebaseUser != null);
        
        // Thử load từ Firebase trước, nếu không có thì load từ PlayerPrefs
        yield return LoadQuestsFromFirebase();
        
        // Nếu không load được từ Firebase, load từ PlayerPrefs
        if (currentQuests == null || currentQuests.Count == 0)
        {
            LoadQuestData();
        }
        
        SyncCurrentQuestsWithData();
        
        // Tự động giao quest mới nếu chưa có hoặc đã qua ngày mới
        DateTime today = DateTime.Today;
        if (currentQuests.Count == 0 || today > lastQuestDate)
        {
            AssignNewDailyQuests();
        }
        else
        {
            // Nếu cùng ngày nhưng số quest ít hơn cấu hình, bổ sung thêm cho đủ
            TopUpDailyQuestsForToday();
            // Cập nhật progress cho các quest đang active
            UpdateAllQuestProgress();
        }
        
        // Đăng ký event để tự động cập nhật progress khi inventory thay đổi
        if (player != null && player.inventory != null)
        {
            player.inventory.OnChanged += UpdateAllQuestProgress;
        }
    }
    
    /// <summary>
    /// Load quests từ Firebase
    /// </summary>
    private IEnumerator LoadQuestsFromFirebase()
    {
        var uid = LoadDataManager.firebaseUser?.UserId;
        if (string.IsNullOrEmpty(uid)) yield break;
        
        // Load lastQuestDate
        var dateTask = Firebase.Database.FirebaseDatabase.DefaultInstance.RootReference
            .Child("Users").Child(uid).Child("lastQuestDate")
            .GetValueAsync();
        yield return new WaitUntil(() => dateTask.IsCompleted);
        
        if (dateTask.IsCompleted && !dateTask.IsFaulted && dateTask.Result.Exists)
        {
            string lastDateStr = dateTask.Result.Value?.ToString();
            if (!string.IsNullOrEmpty(lastDateStr) && DateTime.TryParse(lastDateStr, out DateTime parsedDate))
            {
                lastQuestDate = parsedDate;
            }
        }
        
        // Load quests
        var questsTask = Firebase.Database.FirebaseDatabase.DefaultInstance.RootReference
            .Child("Users").Child(uid).Child("quests")
            .GetValueAsync();
        yield return new WaitUntil(() => questsTask.IsCompleted);
        
        if (questsTask.IsCompleted && !questsTask.IsFaulted && questsTask.Result.Exists)
        {
            var snapshot = questsTask.Result;
            currentQuests = new List<Quest>();
            
            foreach (var child in snapshot.Children)
            {
                try
                {
                    var quest = new Quest
                    {
                        questId = child.Child("questId").Value?.ToString() ?? "",
                        questName = child.Child("questName").Value?.ToString() ?? "",
                        description = child.Child("description").Value?.ToString() ?? "",
                        requiredItemName = child.Child("requiredItemName").Value?.ToString() ?? "",
                        requiredQuantity = int.TryParse(child.Child("requiredQuantity").Value?.ToString(), out var rq) ? rq : 0,
                        currentQuantity = int.TryParse(child.Child("currentQuantity").Value?.ToString(), out var cq) ? cq : 0,
                        goldReward = int.TryParse(child.Child("goldReward").Value?.ToString(), out var gr) ? gr : 0,
                        questType = Enum.TryParse<QuestType>(child.Child("questType").Value?.ToString(), out var qt) ? qt : QuestType.CollectItems,
                        status = Enum.TryParse<QuestStatus>(child.Child("status").Value?.ToString(), out var st) ? st : QuestStatus.NotStarted
                    };
                    
                    if (DateTime.TryParse(child.Child("assignedDate").Value?.ToString(), out DateTime ad))
                        quest.assignedDate = ad;
                    
                    currentQuests.Add(quest);
                }
                catch (System.Exception e)
                {
                    Debug.LogWarning($"[DailyQuestManager] Lỗi khi load quest từ Firebase: {e.Message}");
                }
            }
            
            Debug.Log($"[DailyQuestManager] Đã load {currentQuests.Count} quest từ Firebase");
        }
        else
        {
            Debug.Log("[DailyQuestManager] Không có quest data trên Firebase, sẽ load từ PlayerPrefs");
        }
    }
    
    void OnDestroy()
    {
        if (player != null && player.inventory != null)
        {
            player.inventory.OnChanged -= UpdateQuestProgress;
        }
    }
    
    /// <summary>
    /// Giao 4 quest mới hàng ngày (tự động gọi khi mở game/ngày mới)
    /// </summary>
    public void AssignNewDailyQuests()
    {
        if (availableQuests == null || availableQuests.Count == 0)
        {
            Debug.LogWarning("[DailyQuestManager] Không có quest nào trong danh sách!");
            return;
        }
        
        // Xóa quest cũ
        currentQuests.Clear();
        
        // Random chọn quest từ danh sách (không trùng lặp)
        List<QuestData> availablePool = new List<QuestData>(availableQuests);
        int questsToAssign = Mathf.Min(questsPerDay, availablePool.Count);
        
        for (int i = 0; i < questsToAssign; i++)
        {
            if (availablePool.Count == 0) break;
            
            int randomIndex = UnityEngine.Random.Range(0, availablePool.Count);
            QuestData selectedQuestData = availablePool[randomIndex];
            availablePool.RemoveAt(randomIndex); // Tránh trùng lặp
            
            Quest newQuest = new Quest(selectedQuestData);
            currentQuests.Add(newQuest);
            
            OnQuestAssigned?.Invoke(newQuest);
            Debug.Log($"[DailyQuestManager] Đã giao quest mới: {newQuest.questName}");
        }
        
        lastQuestDate = DateTime.Today;
        SaveQuestData();
        
        // Cập nhật progress từ inventory hiện tại
        UpdateAllQuestProgress();
    }

    /// <summary>
    /// Nếu cùng ngày nhưng số quest đang có ít hơn questsPerDay, bổ sung thêm cho đủ.
    /// </summary>
    private void TopUpDailyQuestsForToday()
    {
        if (availableQuests == null || availableQuests.Count == 0)
        {
            Debug.LogWarning("[DailyQuestManager] Không có quest nào trong danh sách để bổ sung!");
            return;
        }

        int need = Mathf.Max(0, questsPerDay - currentQuests.Count);
        if (need == 0) return;

        // Loại bỏ các quest đã có để tránh trùng
        var existingIds = new HashSet<string>(currentQuests.Select(q => q.questId));
        List<QuestData> pool = availableQuests.Where(q => !existingIds.Contains(q.questId)).ToList();

        if (pool.Count == 0)
        {
            Debug.LogWarning("[DailyQuestManager] Hết quest để bổ sung (tất cả đã được dùng hôm nay).");
            return;
        }

        int toAssign = Mathf.Min(need, pool.Count);
        for (int i = 0; i < toAssign; i++)
        {
            int randomIndex = UnityEngine.Random.Range(0, pool.Count);
            QuestData selectedQuestData = pool[randomIndex];
            pool.RemoveAt(randomIndex);

            Quest newQuest = new Quest(selectedQuestData);
            currentQuests.Add(newQuest);
            OnQuestAssigned?.Invoke(newQuest);
            Debug.Log($"[DailyQuestManager] Bổ sung quest: {newQuest.questName}");
        }

        // Không thay đổi lastQuestDate (vẫn cùng ngày), nhưng cần lưu để lần mở sau không bổ sung lặp lại
        SaveQuestData();
        UpdateAllQuestProgress();
    }
    
    /// <summary>
    /// Cập nhật progress của tất cả quest từ inventory
    /// </summary>
    public void UpdateAllQuestProgress()
    {
        if (currentQuests == null || currentQuests.Count == 0)
            return;
        
        if (player == null || player.inventory == null)
            return;
        
        foreach (var quest in currentQuests)
        {
            if (quest == null || quest.status == QuestStatus.TurnedIn)
                continue;
            
            // Nếu quest chưa được assign, không cập nhật
            if (quest.status != QuestStatus.InProgress && quest.status != QuestStatus.Completed)
                continue;
            
            // Đếm số lượng item trong inventory
            int itemCount = CountItemInInventory(quest.requiredItemName);
            
            int oldQuantity = quest.currentQuantity;
            quest.currentQuantity = Mathf.Min(itemCount, quest.requiredQuantity);
            
            // Nếu đủ số lượng, đánh dấu completed
            if (quest.currentQuantity >= quest.requiredQuantity && quest.status != QuestStatus.Completed)
            {
                quest.status = QuestStatus.Completed;
                OnQuestCompleted?.Invoke(quest);
            }
            else if (quest.currentQuantity != oldQuantity)
            {
                OnQuestProgressUpdated?.Invoke(quest);
            }
        }
        
        SaveQuestData();
    }
    
    /// <summary>
    /// Cập nhật progress của 1 quest cụ thể (deprecated, dùng UpdateAllQuestProgress)
    /// </summary>
    [System.Obsolete("Use UpdateAllQuestProgress instead")]
    public void UpdateQuestProgress()
    {
        UpdateAllQuestProgress();
    }
    
    /// <summary>
    /// Đếm số lượng item trong inventory
    /// </summary>
    private int CountItemInInventory(string itemName)
    {
        if (player?.inventory?.slots == null) return 0;
        
        int total = 0;
        foreach (var slot in player.inventory.slots)
        {
            if (slot.itemName == itemName)
            {
                total += slot.count;
            }
        }
        return total;
    }
    
    /// <summary>
    /// Nộp quest và nhận thưởng
    /// </summary>
    public bool TurnInQuest(Quest quest)
    {
        if (quest == null)
        {
            Debug.LogWarning("[DailyQuestManager] Quest không hợp lệ!");
            return false;
        }
        
        if (!quest.canTurnIn)
        {
            Debug.LogWarning($"[DailyQuestManager] Quest chưa hoàn thành! Cần {quest.requiredQuantity}, đã có {quest.currentQuantity}");
            return false;
        }
        
        // Kiểm tra inventory có đủ items không
        int itemCount = CountItemInInventory(quest.requiredItemName);
        if (itemCount < quest.requiredQuantity)
        {
            Debug.LogWarning($"[DailyQuestManager] Không đủ items trong inventory!");
            return false;
        }
        
        // Xóa items khỏi inventory
        RemoveItemsFromInventory(quest.requiredItemName, quest.requiredQuantity);
        
        // Thưởng tiền
        if (wallet != null)
        {
            wallet.Add(quest.goldReward);
            Debug.Log($"[DailyQuestManager] Đã nhận {quest.goldReward} gold!");
            
            // Đồng bộ gold với UI HUD ngay lập tức
            SyncGoldToUser();
        }
        
        // Đánh dấu quest đã nộp
        quest.status = QuestStatus.TurnedIn;
        SaveQuestData();
        
        Debug.Log($"[DailyQuestManager] Đã nộp quest: {quest.questName}");
        
        return true;
    }
    
    /// <summary>
    /// Nộp quest hiện tại (backward compatibility)
    /// </summary>
    [System.Obsolete("Use TurnInQuest(Quest) instead")]
    public bool TurnInQuest()
    {
        if (currentQuests != null && currentQuests.Count > 0)
        {
            // Tìm quest đầu tiên có thể nộp
            foreach (var quest in currentQuests)
            {
                if (quest.canTurnIn)
                {
                    return TurnInQuest(quest);
                }
            }
        }
        return false;
    }
    
    /// <summary>
    /// Xóa items khỏi inventory
    /// </summary>
    private void RemoveItemsFromInventory(string itemName, int quantity)
    {
        if (player?.inventory?.slots == null) return;
        
        int remaining = quantity;
        foreach (var slot in player.inventory.slots)
        {
            if (slot.itemName == itemName && slot.count > 0)
            {
                int toRemove = Mathf.Min(remaining, slot.count);
                for (int i = 0; i < toRemove; i++)
                {
                    slot.RemoveItem();
                }
                remaining -= toRemove;
                
                if (remaining <= 0) break;
            }
        }
        
        player.inventory.OnChanged?.Invoke();
    }
    
    /// <summary>
    /// Lấy danh sách quest hiện tại
    /// </summary>
    public List<Quest> GetCurrentQuests()
    {
        return currentQuests;
    }
    
    /// <summary>
    /// Lấy quest hiện tại (backward compatibility - trả về quest đầu tiên)
    /// </summary>
    [System.Obsolete("Use GetCurrentQuests() instead")]
    public Quest GetCurrentQuest()
    {
        return currentQuests != null && currentQuests.Count > 0 ? currentQuests[0] : null;
    }
    
    // ===== SAVE/LOAD =====
    
    private void SaveQuestData()
    {
        // Lưu vào PlayerPrefs (backup local)
        if (currentQuests != null && currentQuests.Count > 0)
        {
            QuestListWrapper wrapper = new QuestListWrapper { quests = currentQuests };
            string questsJson = JsonUtility.ToJson(wrapper);
            PlayerPrefs.SetString(CURRENT_QUESTS_KEY, questsJson);
        }
        else
        {
            PlayerPrefs.DeleteKey(CURRENT_QUESTS_KEY);
        }
        
        PlayerPrefs.SetString(LAST_QUEST_DATE_KEY, lastQuestDate.ToString("yyyy-MM-dd"));
        PlayerPrefs.Save();
        
        // Lưu lên Firebase (nếu có user)
        if (LoadDataManager.firebaseUser != null)
        {
            SaveQuestsToFirebase();
        }
    }
    
    /// <summary>
    /// Lưu quest data lên Firebase (gọi từ SaveManager hoặc tự động)
    /// </summary>
    public void SaveQuestsToFirebase()
    {
        var uid = LoadDataManager.firebaseUser?.UserId;
        if (string.IsNullOrEmpty(uid)) return;
        
        var databaseManager = FindObjectOfType<FirebaseDatabaseManager>();
        if (databaseManager == null) return;
        
        // Lưu danh sách quest
        if (currentQuests != null && currentQuests.Count > 0)
        {
            var questsData = new System.Collections.Generic.Dictionary<string, object>();
            for (int i = 0; i < currentQuests.Count; i++)
            {
                var quest = currentQuests[i];
                if (quest == null) continue;
                
                var questDict = new System.Collections.Generic.Dictionary<string, object>
                {
                    { "questId", quest.questId },
                    { "questName", quest.questName },
                    { "description", quest.description },
                    { "requiredItemName", quest.requiredItemName },
                    { "requiredQuantity", quest.requiredQuantity },
                    { "currentQuantity", quest.currentQuantity },
                    { "goldReward", quest.goldReward },
                    { "questType", quest.questType.ToString() },
                    { "status", quest.status.ToString() },
                    { "assignedDate", quest.assignedDate.ToString("yyyy-MM-dd") }
                };
                
                questsData[i.ToString()] = questDict;
            }
            
            databaseManager.WriteObject($"Users/{uid}/quests", questsData);
        }
        else
        {
            // Xóa quests nếu không có
            Firebase.Database.FirebaseDatabase.DefaultInstance.RootReference
                .Child("Users").Child(uid).Child("quests")
                .SetValueAsync(null);
        }
        
        // Lưu lastQuestDate
        var lastQuestDateStr = lastQuestDate.ToString("yyyy-MM-dd");
        databaseManager.WriteObject($"Users/{uid}/lastQuestDate", lastQuestDateStr);
    }
    
    private void LoadQuestData()
    {
        // Load ngày quest cuối
        string lastDateStr = PlayerPrefs.GetString(LAST_QUEST_DATE_KEY, "");
        if (!string.IsNullOrEmpty(lastDateStr))
        {
            if (DateTime.TryParse(lastDateStr, out DateTime parsedDate))
            {
                lastQuestDate = parsedDate;
            }
        }
        
        // Load danh sách quest
        string questsJson = PlayerPrefs.GetString(CURRENT_QUESTS_KEY, "");
        if (!string.IsNullOrEmpty(questsJson))
        {
            try
            {
                QuestListWrapper wrapper = JsonUtility.FromJson<QuestListWrapper>(questsJson);
                if (wrapper != null && wrapper.quests != null)
                {
                    currentQuests = wrapper.quests;
                }
                else
                {
                    currentQuests = new List<Quest>();
                }
            }
            catch
            {
                currentQuests = new List<Quest>();
            }
        }
        else
        {
            currentQuests = new List<Quest>();
        }
    }
    
    [System.Serializable]
    private class QuestListWrapper
    {
        public List<Quest> quests;
    }
    
    private DateTime GetLastQuestDate()
    {
        string lastDateStr = PlayerPrefs.GetString(LAST_QUEST_DATE_KEY, "");
        if (!string.IsNullOrEmpty(lastDateStr))
        {
            if (DateTime.TryParse(lastDateStr, out DateTime parsedDate))
            {
                return parsedDate;
            }
        }
        return DateTime.MinValue;
    }
    
    // Đăng ký listener để cập nhật quest khi inventory thay đổi
    void OnEnable()
    {
        if (player?.inventory != null)
        {
            player.inventory.OnChanged += UpdateAllQuestProgress;
        }
    }
    
    void OnDisable()
    {
        if (player?.inventory != null)
        {
            player.inventory.OnChanged -= UpdateAllQuestProgress;
        }
    }

    /// <summary>
    /// Khi dữ liệu QuestData thay đổi (name/description/required...), đồng bộ lại quest đang lưu
    /// để UI luôn hiển thị giá trị mới, tránh giữ thông tin cũ từ PlayerPrefs.
    /// </summary>
    private void SyncCurrentQuestsWithData()
    {
        if (currentQuests == null || currentQuests.Count == 0) return;

        for (int i = currentQuests.Count - 1; i >= 0; i--)
        {
            var quest = currentQuests[i];
            if (quest == null) continue;

            var data = availableQuests.FirstOrDefault(q => q.questId == quest.questId);
            if (data == null)
            {
                // Quest cũ không còn trong danh sách → xóa khỏi list
                Debug.LogWarning($"[DailyQuestManager] Quest {quest.questId} không còn trong danh sách availableQuests. Xóa khỏi list.");
                currentQuests.RemoveAt(i);
                continue;
            }

            // Đồng bộ dữ liệu
            quest.questName = data.questName;
            quest.description = data.description;
            quest.requiredItemName = data.requiredItemName;
            quest.requiredQuantity = data.requiredQuantity;
            quest.goldReward = data.goldReward;
            quest.questType = data.questType;

            // Nếu quantity giảm, clamp progress để không vượt required mới
            quest.currentQuantity = Mathf.Min(quest.currentQuantity, quest.requiredQuantity);
        }
    }
    
    /// <summary>
    /// Đồng bộ Wallet.Gold -> userInGame.Gold và cập nhật UI HUD ngay lập tức
    /// </summary>
    private void SyncGoldToUser()
    {
        if (LoadDataManager.userInGame != null && wallet != null)
        {
            LoadDataManager.userInGame.Gold = wallet.Gold;
            LoadDataManager.RaiseGoldChanged();
            Debug.Log($"[DailyQuestManager] Đã đồng bộ gold với UI: {wallet.Gold}");
        }
    }
}

