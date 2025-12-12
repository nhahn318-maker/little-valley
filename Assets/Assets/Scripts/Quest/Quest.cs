using System;
using UnityEngine;

[System.Serializable]
public class Quest
{
    public string questId;
    public string questName;
    public string description;
    public string requiredItemName;
    public int requiredQuantity;
    public int currentQuantity; // Số lượng đã thu thập
    public int goldReward;
    public QuestType questType;
    public QuestStatus status;
    public DateTime assignedDate; // Ngày được giao quest
    public bool isCompleted => currentQuantity >= requiredQuantity;
    public bool canTurnIn => (status == QuestStatus.InProgress || status == QuestStatus.Completed) && currentQuantity >= requiredQuantity;
    
    public Quest()
    {
        status = QuestStatus.NotStarted;
        currentQuantity = 0;
        assignedDate = DateTime.Now;
    }
    
    public Quest(QuestData data) : this()
    {
        questId = data.questId;
        questName = data.questName;
        description = data.description;
        requiredItemName = data.requiredItemName;
        requiredQuantity = data.requiredQuantity;
        goldReward = data.goldReward;
        questType = data.questType;
        status = QuestStatus.InProgress;
    }
    
    public void UpdateProgress(int amount)
    {
        if (status != QuestStatus.InProgress) return;
        
        currentQuantity = Mathf.Min(currentQuantity + amount, requiredQuantity);
        
        if (currentQuantity >= requiredQuantity)
        {
            status = QuestStatus.Completed;
        }
    }
    
    public void Complete()
    {
        status = QuestStatus.Completed;
    }
}

public enum QuestStatus
{
    NotStarted,
    InProgress,
    Completed,
    TurnedIn
}

