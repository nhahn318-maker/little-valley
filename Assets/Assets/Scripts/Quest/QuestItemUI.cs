using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Component hiển thị thông tin của 1 quest trong danh sách
/// </summary>
public class QuestItemUI : MonoBehaviour
{
    [Header("UI References")]
    public TextMeshProUGUI questNameText;
    public TextMeshProUGUI questProgressText;
    public TextMeshProUGUI goldRewardText;
    
    [Header("Buttons")]
    public Button turnInButton;
    
    [Header("Quest Status")]
    public GameObject completedIndicator;
    public GameObject inProgressIndicator;
    
    private Quest quest;
    private DailyQuestManager questManager;
    
    public void Setup(Quest questData, DailyQuestManager manager)
    {
        quest = questData;
        questManager = manager;
        
        if (turnInButton != null)
        {
            turnInButton.onClick.RemoveAllListeners();
            turnInButton.onClick.AddListener(OnTurnInClicked);
        }
        
        RefreshUI();
    }
    
    public void RefreshUI()
    {
        if (quest == null) return;
        
        // Hiển thị thông tin quest
        if (questNameText != null)
            questNameText.text = quest.questName;
        
        // Hiển thị progress
        if (questProgressText != null)
        {
            questProgressText.text = $"{quest.currentQuantity} / {quest.requiredQuantity}";
        }
        
        // Hiển thị reward
        if (goldRewardText != null)
            goldRewardText.text = $"{quest.goldReward}";
        
        // Hiển thị status indicators
        if (completedIndicator != null)
            completedIndicator.SetActive(quest.isCompleted || quest.status == QuestStatus.TurnedIn);
        
        if (inProgressIndicator != null)
            inProgressIndicator.SetActive(quest.status == QuestStatus.InProgress && !quest.isCompleted);
        
        // Cấu hình turn in button
        if (turnInButton != null)
        {
            // Button luôn hiển thị, nhưng chỉ interactable khi có thể turn in và chưa turned in
            turnInButton.gameObject.SetActive(true);
            turnInButton.interactable = quest.canTurnIn && quest.status != QuestStatus.TurnedIn;
            
            // Đổi text button
            var buttonText = turnInButton.GetComponentInChildren<TextMeshProUGUI>();
            if (buttonText != null)
            {
                if (quest.status == QuestStatus.TurnedIn)
                    buttonText.text = "Done";
                else if (quest.canTurnIn)
                    buttonText.text = "Turn In";
                else
                    buttonText.text = "Incomplete";
            }
        }
    }
    
    void OnTurnInClicked()
    {
        if (questManager == null || quest == null) return;
        
        if (questManager.TurnInQuest(quest))
        {
            RefreshUI();
            Debug.Log($"[QuestItemUI] Đã nộp quest thành công: {quest.questName}");
        }
        else
        {
            Debug.LogWarning($"[QuestItemUI] Không thể nộp quest: {quest.questName}");
        }
    }
}

