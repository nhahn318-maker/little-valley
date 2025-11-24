using UnityEngine;
using System.Collections;

/// <summary>
/// Component xử lý vắt sữa bò khi click chuột trái hoặc nhấn F.
/// Yêu cầu: Player phải có Can_Milk_Empty trong inventory.
/// Sau khi vắt sữa, nhận được Milk_Bottle và giữ lại Can_Milk_Empty.
/// </summary>
[RequireComponent(typeof(CowAI))]
public class CowMilker : MonoBehaviour
{
    [Header("Interaction")]
    [SerializeField] private KeyCode interactKey = KeyCode.F;
    [SerializeField] private float interactionRange = 1.5f;
    [SerializeField] private string emptyCanItemName = "Can_Milk_Empty";
    [SerializeField] private string milkBottleItemName = "Milk_Bottle";

    [Header("Visual Effects")]
    [Tooltip("GameObject trái tim trong Cow prefab. Nếu để trống sẽ tự động tìm 'CowHeart' trong children.")]
    [SerializeField] private GameObject heartEffectObject;
    [SerializeField] private float heartDuration = 2f; // Thời gian hiển thị trái tim
    [Header("Message")]
    [Tooltip("Text object trong Cow prefab (hoặc child). Nếu để trống sẽ tự động tìm 'CowMessage' trong children.")]
    [SerializeField] private GameObject messageObject;
    [SerializeField] private float messageDuration = 1f; // Thời gian hiển thị message (1 giây)

    [Header("References")]
    [SerializeField] private CowAI cowAI;
    [SerializeField] private CowFeeder cowFeeder;
    [SerializeField] private Player player;
    [SerializeField] private DayAndNightManager dayNightManager;
    [SerializeField] private ItemManager itemManager;

    private int _lastMilkedDay = -1; // Ngày vắt sữa lần cuối (-1 = chưa vắt sữa lần nào)
    private bool _playerInRange = false;
    private Camera _mainCamera;
    private string _saveKey; // Key để lưu PlayerPrefs

    void Reset()
    {
        // Tự động thêm Collider2D nếu chưa có
        var col = GetComponent<Collider2D>();
        if (col == null)
        {
            var circleCol = gameObject.AddComponent<CircleCollider2D>();
            circleCol.isTrigger = true;
            circleCol.radius = interactionRange;
        }
    }

    void Awake()
    {
        if (!cowAI) cowAI = GetComponent<CowAI>();
        if (!cowFeeder) cowFeeder = GetComponent<CowFeeder>();
        if (!player) player = FindObjectOfType<Player>();
        if (!dayNightManager) dayNightManager = FindObjectOfType<DayAndNightManager>();
        if (!itemManager) itemManager = FindObjectOfType<ItemManager>();
        _mainCamera = Camera.main;

        // Tạo unique key dựa trên vị trí hoặc tên
        _saveKey = $"COW_MILKED_{gameObject.GetInstanceID()}";
        LoadLastMilkedDay();
    }

    private void LoadLastMilkedDay()
    {
        _lastMilkedDay = PlayerPrefs.GetInt(_saveKey, -1);
    }

    private void SaveLastMilkedDay()
    {
        PlayerPrefs.SetInt(_saveKey, _lastMilkedDay);
        PlayerPrefs.Save();
    }

    void Update()
    {
        CheckPlayerDistance();

        // Kiểm tra input: click chuột trái hoặc nhấn F
        bool shouldInteract = false;
        if (_playerInRange)
        {
            if (Input.GetMouseButtonDown(0))
            {
                // Kiểm tra click có trúng bò không
                Vector3 mouseWorld = _mainCamera.ScreenToWorldPoint(Input.mousePosition);
                mouseWorld.z = 0;
                float distance = Vector2.Distance(mouseWorld, transform.position);
                if (distance <= interactionRange)
                {
                    shouldInteract = true;
                }
            }
            else if (Input.GetKeyDown(interactKey))
            {
                shouldInteract = true;
            }
        }

        if (shouldInteract)
        {
            TryMilkCow();
        }
    }

    private void CheckPlayerDistance()
    {
        if (!player)
        {
            _playerInRange = false;
            return;
        }

        float distance = Vector2.Distance(transform.position, player.transform.position);
        _playerInRange = distance <= interactionRange;
    }

    private void TryMilkCow()
    {
        if (player?.inventory == null) return;

        // Kiểm tra có Can_Milk_Empty trong inventory không
        if (!HasEmptyCanInInventory())
        {
            Debug.Log("[CowMilker] Không có Can_Milk_Empty trong inventory!");
            ShowMessage("Need empty milk can");
            return;
        }

        // Kiểm tra bò có được cho ăn grain ngày hôm trước không
        if (cowFeeder == null || !cowFeeder.WasFedYesterday())
        {
            Debug.Log("[CowMilker] Bò chưa được cho ăn grain ngày hôm trước!");
            ShowMessage("Cow needs to be fed grain yesterday");
            return;
        }

        // Kiểm tra đã đủ 1 day chưa
        int currentDay = GetCurrentGameDay();
        if (_lastMilkedDay >= 0 && currentDay == _lastMilkedDay)
        {
            // Chưa đủ 1 day, hiển thị message
            ShowMessage("Cow already milked today");
            return;
        }

        // Lấy ItemData của Milk_Bottle từ ItemManager
        var milkBottlePrefab = itemManager?.GetItemByName(milkBottleItemName);
        if (milkBottlePrefab == null || milkBottlePrefab.data == null)
        {
            Debug.LogWarning($"[CowMilker] Không tìm thấy ItemData cho '{milkBottleItemName}' trong ItemManager");
            ShowMessage("Milk bottle item not found");
            return;
        }

        // Thêm Milk_Bottle vào inventory
        player.inventory.AddByData(milkBottlePrefab.data);

        // Lưu ngày vắt sữa
        _lastMilkedDay = currentDay;
        SaveLastMilkedDay();

        // Hiển thị trái tim
        ShowHeartEffect();

        Debug.Log($"[CowMilker] Đã vắt sữa {name}! Nhận được {milkBottleItemName}. Ngày: {currentDay}");
    }

    private bool HasEmptyCanInInventory()
    {
        if (player?.inventory == null) return false;

        foreach (var slot in player.inventory.slots)
        {
            if (slot.itemName == emptyCanItemName && slot.count > 0)
            {
                return true;
            }
        }
        return false;
    }

    private int GetCurrentGameDay()
    {
        if (dayNightManager == null) return 0;
        double abs = dayNightManager.GetGameSecondsAbsolute();
        return Mathf.FloorToInt((float)(abs / 86400.0)); // 86400 = 1 day in seconds
    }

    private void ShowHeartEffect()
    {
        GameObject heartObj = heartEffectObject;
        
        // Nếu không gán heartEffectObject, tự động tìm "CowHeart" trong children
        if (heartObj == null)
        {
            Transform[] children = GetComponentsInChildren<Transform>(true);
            foreach (Transform child in children)
            {
                if (child.name == "CowHeart")
                {
                    heartObj = child.gameObject;
                    break;
                }
            }
        }

        if (heartObj == null)
        {
            Debug.Log($"[CowMilker] Không tìm thấy CowHeart GameObject!");
            return;
        }

        // Activate GameObject
        heartObj.SetActive(true);

        // Tự động ẩn sau heartDuration giây
        StartCoroutine(HideHeartAfterDelay(heartObj, heartDuration));
    }

    private System.Collections.IEnumerator HideHeartAfterDelay(GameObject heartObj, float delay)
    {
        yield return new WaitForSeconds(delay);
        if (heartObj != null)
        {
            heartObj.SetActive(false);
        }
    }

    private void ShowMessage(string message)
    {
        GameObject msgObj = messageObject;
        
        // Nếu không gán messageObject, tự động tìm "CowMessage" trong children
        if (msgObj == null)
        {
            Transform[] children = GetComponentsInChildren<Transform>(true);
            foreach (Transform child in children)
            {
                if (child.name == "CowMessage")
                {
                    msgObj = child.gameObject;
                    break;
                }
            }
        }

        if (msgObj == null)
        {
            Debug.Log($"[CowMilker] Không tìm thấy CowMessage GameObject!");
            return;
        }

        // Activate GameObject
        msgObj.SetActive(true);

        // Tìm và set text (nếu có text component)
        var tmpText = msgObj.GetComponent<TMPro.TextMeshProUGUI>();
        if (tmpText == null) tmpText = msgObj.GetComponentInChildren<TMPro.TextMeshProUGUI>();
        
        if (tmpText != null)
        {
            tmpText.text = message;
            tmpText.enabled = true;
            tmpText.ForceMeshUpdate();
        }
        else
        {
            var uiText = msgObj.GetComponent<UnityEngine.UI.Text>();
            if (uiText == null) uiText = msgObj.GetComponentInChildren<UnityEngine.UI.Text>();
            
            if (uiText != null)
            {
                uiText.text = message;
                uiText.enabled = true;
            }
            else
            {
                var worldText = msgObj.GetComponent<TMPro.TextMeshPro>();
                if (worldText == null) worldText = msgObj.GetComponentInChildren<TMPro.TextMeshPro>();
                
                if (worldText != null)
                {
                    worldText.text = message;
                    worldText.enabled = true;
                }
            }
        }

        // Tự động ẩn sau messageDuration giây
        StartCoroutine(HideMessageAfterDelay(msgObj, messageDuration));
    }

    private System.Collections.IEnumerator HideMessageAfterDelay(GameObject msgObj, float delay)
    {
        yield return new WaitForSeconds(delay);
        if (msgObj != null)
        {
            msgObj.SetActive(false);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            _playerInRange = true;
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            _playerInRange = false;
        }
    }

    void OnDrawGizmosSelected()
    {
        // Vẽ vùng tương tác
        Gizmos.color = _playerInRange ? Color.green : Color.yellow;
        Gizmos.DrawWireSphere(transform.position, interactionRange);
    }
}

