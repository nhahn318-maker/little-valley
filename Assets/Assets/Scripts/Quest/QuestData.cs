using UnityEngine;

[CreateAssetMenu(fileName = "QuestData", menuName = "Game/Quest Data")]
public class QuestData : ScriptableObject
{
    [Header("Quest Info")]
    [Tooltip("ID duy nhất của quest")]
    public string questId;
    
    [Tooltip("Tên quest hiển thị")]
    public string questName;
    
    [Tooltip("Mô tả quest")]
    [TextArea(3, 5)]
    public string description;
    
    [Header("Quest Requirements")]
    [Tooltip("Tên item cần nộp (phải khớp với ItemData.itemName)")]
    public string requiredItemName;
    
    [Tooltip("Số lượng item cần nộp")]
    public int requiredQuantity = 1;
    
    [Header("Reward")]
    [Tooltip("Số tiền thưởng khi hoàn thành quest")]
    public int goldReward = 100;
    
    [Header("Quest Type")]
    [Tooltip("Loại quest (có thể mở rộng sau)")]
    public QuestType questType = QuestType.CollectItems;
}

public enum QuestType
{
    CollectItems,    // Thu thập items
    // Có thể thêm: KillEnemies, TalkToNPC, etc.
}

