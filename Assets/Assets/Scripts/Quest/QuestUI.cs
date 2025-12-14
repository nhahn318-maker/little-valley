using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class QuestUI : MonoBehaviour
{
    [Header("UI References - Quest List")]
    public Transform questListContainer;  // Container chứa danh sách quest (có Vertical Layout Group)
    public GameObject questItemPrefab;     // Prefab cho mỗi quest item (có QuestItemUI component)
    
    [Header("UI References - Legacy (deprecated)")]
    public TextMeshProUGUI questNameText;
    public TextMeshProUGUI questProgressText;
    public TextMeshProUGUI goldRewardText;
    
    [Header("Buttons")]
    public Button acceptQuestButton;  // Không dùng nữa - tự động giao quest
    public Button turnInButton;       // Không dùng nữa - mỗi quest có button riêng
    public Button closeButton;        // Button để đóng UI
    
    [Header("Quest Status - Legacy (deprecated)")]
    public GameObject completedIndicator;
    public GameObject inProgressIndicator;
    
    [Header("Refs")]
    public DailyQuestManager questManager;
    
    private List<QuestItemUI> questItemUIs = new List<QuestItemUI>();
    
    void Awake()
    {
        if (questManager == null)
            questManager = FindObjectOfType<DailyQuestManager>();
        
        if (closeButton != null)
            closeButton.onClick.AddListener(OnCloseClicked);
        
        // Đăng ký events
        if (questManager != null)
        {
            questManager.OnQuestAssigned += OnQuestAssigned;
            questManager.OnQuestProgressUpdated += OnQuestProgressUpdated;
            questManager.OnQuestCompleted += OnQuestCompleted;
        }
    }
    
    void OnEnable()
    {
        RefreshUI();
    }
    
    public void RefreshUI()
    {
        if (questManager == null) return;
        
        List<Quest> quests = questManager.GetCurrentQuests();
        
        // Nếu có quest list container và prefab, dùng UI mới
        if (questListContainer != null && questItemPrefab != null)
        {
            RefreshQuestListUI(quests);
            return;
        }
        
        // Fallback: dùng UI cũ (backward compatibility)
        RefreshLegacyUI(quests);
    }
    
    /// <summary>
    /// Refresh UI mới với danh sách quest
    /// </summary>
    private void RefreshQuestListUI(List<Quest> quests)
    {
        // Xóa các quest item cũ
        foreach (var itemUI in questItemUIs)
        {
            if (itemUI != null)
                Destroy(itemUI.gameObject);
        }
        questItemUIs.Clear();
        
        // Ẩn accept button (không dùng nữa)
        if (acceptQuestButton != null)
            acceptQuestButton.gameObject.SetActive(false);
        
        if (turnInButton != null)
            turnInButton.gameObject.SetActive(false);
        
        // Tạo UI cho mỗi quest
        if (quests != null && quests.Count > 0)
        {
            foreach (var quest in quests)
            {
                if (quest == null) continue;
                
                GameObject questItemObj = Instantiate(questItemPrefab, questListContainer);
                
                // Đảm bảo RectTransform được set đúng
                RectTransform rectTransform = questItemObj.GetComponent<RectTransform>();
                if (rectTransform != null)
                {
                    // Reset về identity để Layout Group tự động tính toán
                    rectTransform.localScale = Vector3.one;
                    rectTransform.localRotation = Quaternion.identity;
                    
                    // Set anchor và pivot phù hợp với Vertical Layout Group
                    rectTransform.anchorMin = new Vector2(0, 1);
                    rectTransform.anchorMax = new Vector2(1, 1);
                    rectTransform.pivot = new Vector2(0.5f, 1);
                    
                    // Giới hạn height tối đa để không vượt quá panel
                    float maxHeight = 90f; // Chiều cao tối đa cho mỗi quest card
                    float currentHeight = rectTransform.sizeDelta.y;
                    float finalHeight = Mathf.Min(currentHeight, maxHeight);
                    
                    // Đảm bảo width stretch full, height được giới hạn
                    rectTransform.anchoredPosition = Vector2.zero;
                    rectTransform.sizeDelta = new Vector2(0, finalHeight); // Width = 0 để stretch, height giới hạn
                }
                
                QuestItemUI questItemUI = questItemObj.GetComponent<QuestItemUI>();
                
                if (questItemUI == null)
                {
                    Debug.LogError("[QuestUI] QuestItemPrefab không có QuestItemUI component!");
                    Destroy(questItemObj);
                    continue;
                }
                
                questItemUI.Setup(quest, questManager);
                questItemUIs.Add(questItemUI);
            }
            
            // Force rebuild layout để đảm bảo kích thước đúng
            LayoutRebuilder.ForceRebuildLayoutImmediate(questListContainer as RectTransform);
        }
        else
        {
            // Không có quest nào
            Debug.Log("[QuestUI] Chưa có quest nào được giao.");
        }
    }
    
    /// <summary>
    /// Refresh UI cũ (backward compatibility)
    /// </summary>
    private void RefreshLegacyUI(List<Quest> quests)
    {
        Quest currentQuest = quests != null && quests.Count > 0 ? quests[0] : null;
        
        if (currentQuest == null || currentQuest.status == QuestStatus.TurnedIn)
        {
            ShowNoQuest();
            return;
        }
        
        // Ẩn accept button khi đã có quest
        if (acceptQuestButton != null)
        {
            acceptQuestButton.gameObject.SetActive(false);
        }
        
        // Hiển thị turn in button
        if (turnInButton != null)
        {
            turnInButton.gameObject.SetActive(true);
        }
        
        // Hiển thị thông tin quest
        if (questNameText != null)
            questNameText.text = currentQuest.questName;
        
        // Hiển thị progress
        if (questProgressText != null)
        {
            questProgressText.text = $"{currentQuest.currentQuantity} / {currentQuest.requiredQuantity}";
        }
        
        // Hiển thị reward
        if (goldRewardText != null)
            goldRewardText.text = $"{currentQuest.goldReward}";
        
        // Hiển thị status
        if (completedIndicator != null)
            completedIndicator.SetActive(currentQuest.isCompleted || currentQuest.status == QuestStatus.TurnedIn);
        
        if (inProgressIndicator != null)
            inProgressIndicator.SetActive(currentQuest.status == QuestStatus.InProgress);
        
        // Enable/Disable turn in button
        if (turnInButton != null)
        {
            turnInButton.interactable = currentQuest.canTurnIn;
            
            // Đổi text button
            var buttonText = turnInButton.GetComponentInChildren<TextMeshProUGUI>();
            if (buttonText != null)
            {
                if (currentQuest.status == QuestStatus.TurnedIn)
                    buttonText.text = "Done";
                else if (currentQuest.canTurnIn)
                    buttonText.text = "Turn In";
                else
                    buttonText.text = "Incomplete";
            }
        }
    }
    
    void ShowNoQuest()
    {
        // Ẩn accept button (không dùng nữa - tự động giao quest)
        if (acceptQuestButton != null)
        {
            acceptQuestButton.gameObject.SetActive(false);
        }
        
        // Ẩn turn in button khi chưa có quest
        if (turnInButton != null)
        {
            turnInButton.gameObject.SetActive(false);
        }
        
        if (questNameText != null)
            questNameText.text = "Chưa có quest";
        
        if (questProgressText != null)
            questProgressText.text = "";
        
        if (goldRewardText != null)
            goldRewardText.text = "";
        
        if (completedIndicator != null)
            completedIndicator.SetActive(false);
        
        if (inProgressIndicator != null)
            inProgressIndicator.SetActive(false);
    }
    
    void OnCloseClicked()
    {
        gameObject.SetActive(false);
    }
    
    /// <summary>
    /// Method để gán vào onClick của button - Toggle quest UI (mở/đóng)
    /// </summary>
    public void ToggleQuestUI()
    {
        bool show = !gameObject.activeSelf;
        
        if (show)
        {
            // Đảm bảo tất cả parents đều active
            Transform parent = transform.parent;
            while (parent != null)
            {
                if (!parent.gameObject.activeSelf)
                {
                    parent.gameObject.SetActive(true);
                }
                parent = parent.parent;
            }
            
            // Kiểm tra Canvas
            Canvas canvas = GetComponentInParent<Canvas>();
            if (canvas != null && !canvas.gameObject.activeSelf)
            {
                canvas.gameObject.SetActive(true);
            }
            
            // Cập nhật quest progress trước khi hiển thị
            if (questManager != null)
            {
                questManager.UpdateAllQuestProgress();
            }
        }
        
        gameObject.SetActive(show);
        
        if (show)
        {
            RefreshUI();
        }
    }
    
    // Event handlers
    void OnQuestAssigned(Quest quest)
    {
        RefreshUI();
    }
    
    void OnQuestProgressUpdated(Quest quest)
    {
        // Refresh UI để cập nhật progress
        RefreshUI();
        
        // Nếu dùng quest list UI, refresh quest item cụ thể
        if (questListContainer != null && questItemPrefab != null)
        {
            foreach (var itemUI in questItemUIs)
            {
                if (itemUI != null)
                    itemUI.RefreshUI();
            }
        }
    }
    
    void OnQuestCompleted(Quest quest)
    {
        RefreshUI();
    }
    
    void OnDestroy()
    {
        if (questManager != null)
        {
            questManager.OnQuestAssigned -= OnQuestAssigned;
            questManager.OnQuestProgressUpdated -= OnQuestProgressUpdated;
            questManager.OnQuestCompleted -= OnQuestCompleted;
        }
    }
}

