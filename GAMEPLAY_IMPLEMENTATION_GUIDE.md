# Hướng Dẫn Triển Khai Gameplay - Little Valley
## Hướng dẫn implement các hệ thống gameplay từ COMPLETE_GAMEPLAY_DESIGN.md

---

## 📋 MỤC LỤC

1. [Daily Goals System](#daily-goals-system)
2. [Quest System](#quest-system)
3. [Level & Progression System](#level--progression-system)
4. [Economy Balance](#economy-balance)
5. [Reward System](#reward-system)
6. [Achievement System](#achievement-system)

---

## 🎯 DAILY GOALS SYSTEM

### 1.1. Tạo Script DailyGoalsManager.cs

```csharp
using System;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class DailyGoal
{
    public string id;
    public string title;
    public string description;
    public GoalType type;
    public int targetValue;
    public int currentValue;
    public Reward reward;
    public bool isCompleted;
    
    public enum GoalType
    {
        HarvestCrops,
        PlantCrops,
        FeedAnimals,
        CatchFish,
        CollectItems,
        EarnGold,
        CompleteQuests
    }
}

[System.Serializable]
public class Reward
{
    public int gold;
    public int xp;
    public string itemId;
}

public class DailyGoalsManager : MonoBehaviour
{
    public static DailyGoalsManager Instance;
    
    [SerializeField] private List<DailyGoal> dailyGoals = new List<DailyGoal>();
    public System.Action<DailyGoal> OnGoalCompleted;
    public System.Action OnAllGoalsCompleted;
    
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
    
    private void Start()
    {
        // Generate daily goals mỗi ngày mới
        if (IsNewDay())
        {
            GenerateDailyGoals();
        }
        else
        {
            LoadDailyGoals();
        }
    }
    
    private bool IsNewDay()
    {
        // Kiểm tra xem có phải ngày mới không
        // So sánh với ngày đã lưu
        string lastDate = PlayerPrefs.GetString("LastDailyGoalsDate", "");
        string currentDate = System.DateTime.Now.ToString("yyyy-MM-dd");
        
        if (lastDate != currentDate)
        {
            PlayerPrefs.SetString("LastDailyGoalsDate", currentDate);
            return true;
        }
        return false;
    }
    
    private void GenerateDailyGoals()
    {
        dailyGoals.Clear();
        
        // Generate 3-5 goals mỗi ngày
        int goalCount = UnityEngine.Random.Range(3, 6);
        
        for (int i = 0; i < goalCount; i++)
        {
            DailyGoal goal = CreateRandomGoal();
            dailyGoals.Add(goal);
        }
        
        SaveDailyGoals();
    }
    
    private DailyGoal CreateRandomGoal()
    {
        DailyGoal goal = new DailyGoal();
        goal.id = System.Guid.NewGuid().ToString();
        goal.isCompleted = false;
        goal.currentValue = 0;
        
        // Random goal type
        Array values = Enum.GetValues(typeof(DailyGoal.GoalType));
        goal.type = (DailyGoal.GoalType)values.GetValue(UnityEngine.Random.Range(0, values.Length));
        
        // Set target và reward dựa trên type
        switch (goal.type)
        {
            case DailyGoal.GoalType.HarvestCrops:
                goal.title = "Thu hoạch cây trồng";
                goal.description = "Thu hoạch {0} cây trồng";
                goal.targetValue = UnityEngine.Random.Range(5, 15);
                goal.reward = new Reward { gold = 100, xp = 50 };
                break;
                
            case DailyGoal.GoalType.PlantCrops:
                goal.title = "Trồng cây";
                goal.description = "Trồng {0} cây";
                goal.targetValue = UnityEngine.Random.Range(3, 10);
                goal.reward = new Reward { gold = 50, xp = 30 };
                break;
                
            case DailyGoal.GoalType.FeedAnimals:
                goal.title = "Cho động vật ăn";
                goal.description = "Cho {0} động vật ăn";
                goal.targetValue = UnityEngine.Random.Range(1, 5);
                goal.reward = new Reward { gold = 75, xp = 40 };
                break;
                
            case DailyGoal.GoalType.CatchFish:
                goal.title = "Câu cá";
                goal.description = "Bắt {0} cá";
                goal.targetValue = UnityEngine.Random.Range(3, 8);
                goal.reward = new Reward { gold = 150, xp = 60 };
                break;
                
            case DailyGoal.GoalType.EarnGold:
                goal.title = "Kiếm vàng";
                goal.description = "Kiếm {0} vàng";
                goal.targetValue = UnityEngine.Random.Range(200, 500);
                goal.reward = new Reward { gold = 100, xp = 50 };
                break;
        }
        
        return goal;
    }
    
    public void UpdateGoalProgress(DailyGoal.GoalType type, int amount = 1)
    {
        foreach (var goal in dailyGoals)
        {
            if (goal.type == type && !goal.isCompleted)
            {
                goal.currentValue += amount;
                
                if (goal.currentValue >= goal.targetValue)
                {
                    CompleteGoal(goal);
                }
            }
        }
        
        SaveDailyGoals();
    }
    
    private void CompleteGoal(DailyGoal goal)
    {
        goal.isCompleted = true;
        goal.currentValue = goal.targetValue;
        
        // Give rewards
        if (goal.reward.gold > 0)
        {
            Wallet wallet = FindObjectOfType<Wallet>();
            if (wallet != null)
                wallet.Add(goal.reward.gold);
        }
        
        if (goal.reward.xp > 0)
        {
            // Give XP to player level system
            // PlayerLevelSystem.Instance?.AddXP(goal.reward.xp);
        }
        
        OnGoalCompleted?.Invoke(goal);
        
        // Check if all goals completed
        if (AreAllGoalsCompleted())
        {
            OnAllGoalsCompleted?.Invoke();
        }
    }
    
    private bool AreAllGoalsCompleted()
    {
        foreach (var goal in dailyGoals)
        {
            if (!goal.isCompleted)
                return false;
        }
        return true;
    }
    
    public List<DailyGoal> GetDailyGoals()
    {
        return dailyGoals;
    }
    
    private void SaveDailyGoals()
    {
        // Save to PlayerPrefs or Firebase
        string json = JsonUtility.ToJson(new DailyGoalsData { goals = dailyGoals });
        PlayerPrefs.SetString("DailyGoals", json);
    }
    
    private void LoadDailyGoals()
    {
        string json = PlayerPrefs.GetString("DailyGoals", "");
        if (!string.IsNullOrEmpty(json))
        {
            DailyGoalsData data = JsonUtility.FromJson<DailyGoalsData>(json);
            dailyGoals = data.goals;
        }
    }
}

[System.Serializable]
public class DailyGoalsData
{
    public List<DailyGoal> goals;
}
```

### 1.2. Tích hợp vào các hệ thống hiện có

#### **Trong CropSystem.cs** (khi thu hoạch):
```csharp
// Khi thu hoạch cây
DailyGoalsManager.Instance?.UpdateGoalProgress(DailyGoal.GoalType.HarvestCrops, 1);

// Khi trồng cây
DailyGoalsManager.Instance?.UpdateGoalProgress(DailyGoal.GoalType.PlantCrops, 1);
```

#### **Trong AnimalSystem.cs** (khi cho ăn):
```csharp
// Khi cho động vật ăn
DailyGoalsManager.Instance?.UpdateGoalProgress(DailyGoal.GoalType.FeedAnimals, 1);
```

#### **Trong FishingSystem.cs** (khi bắt cá):
```csharp
// Khi bắt được cá
DailyGoalsManager.Instance?.UpdateGoalProgress(DailyGoal.GoalType.CatchFish, 1);
```

#### **Trong Wallet.cs** (khi kiếm vàng):
```csharp
// Trong hàm Add()
public void Add(int amount) 
{ 
    gold += amount; 
    OnChanged?.Invoke();
    
    // Update daily goal
    DailyGoalsManager.Instance?.UpdateGoalProgress(DailyGoal.GoalType.EarnGold, amount);
}
```

### 1.3. Tạo UI Daily Goals

1. **Tạo GameObject**: `DailyGoalsPanel` trong Canvas
2. **Layout**: Vertical Layout Group
3. **Prefab Goal Item**: Mỗi goal hiển thị:
   - Title
   - Progress bar (currentValue / targetValue)
   - Reward icon + amount
   - Checkmark khi completed

---

## 📜 QUEST SYSTEM

### 2.1. Tạo Script Quest.cs

```csharp
using System;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class Quest
{
    public string id;
    public string title;
    public string description;
    public QuestType type;
    public QuestStatus status;
    public int targetValue;
    public int currentValue;
    public Reward reward;
    public List<string> prerequisiteQuestIds;
    
    public enum QuestType
    {
        TalkToNPC,
        CollectItem,
        PlantCrop,
        HarvestCrop,
        BuildBuilding,
        ReachLevel,
        CompleteDailyGoals
    }
    
    public enum QuestStatus
    {
        NotStarted,
        InProgress,
        Completed,
        Claimed
    }
}

public class QuestManager : MonoBehaviour
{
    public static QuestManager Instance;
    
    [SerializeField] private List<Quest> allQuests = new List<Quest>();
    [SerializeField] private List<Quest> activeQuests = new List<Quest>();
    
    public System.Action<Quest> OnQuestStarted;
    public System.Action<Quest> OnQuestCompleted;
    public System.Action<Quest> OnQuestClaimed;
    
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            InitializeQuests();
        }
        else
        {
            Destroy(gameObject);
        }
    }
    
    private void InitializeQuests()
    {
        // Quest 1: Chào mừng đến Little Valley
        Quest quest1 = new Quest
        {
            id = "quest_001",
            title = "Chào mừng đến Little Valley",
            description = "Gặp Thị trưởng tại Town Square",
            type = Quest.QuestType.TalkToNPC,
            status = Quest.QuestStatus.NotStarted,
            targetValue = 1,
            currentValue = 0,
            reward = new Reward { gold = 100, xp = 50 },
            prerequisiteQuestIds = new List<string>()
        };
        
        // Quest 2: Trồng cây đầu tiên
        Quest quest2 = new Quest
        {
            id = "quest_002",
            title = "Trồng cây đầu tiên",
            description = "Trồng 1 cây trồng bất kỳ",
            type = Quest.QuestType.PlantCrop,
            status = Quest.QuestStatus.NotStarted,
            targetValue = 1,
            currentValue = 0,
            reward = new Reward { gold = 50, xp = 30 },
            prerequisiteQuestIds = new List<string> { "quest_001" }
        };
        
        // Quest 3: Thu hoạch đầu tiên
        Quest quest3 = new Quest
        {
            id = "quest_003",
            title = "Thu hoạch đầu tiên",
            description = "Thu hoạch 5 cây trồng",
            type = Quest.QuestType.HarvestCrop,
            status = Quest.QuestStatus.NotStarted,
            targetValue = 5,
            currentValue = 0,
            reward = new Reward { gold = 200, xp = 100 },
            prerequisiteQuestIds = new List<string> { "quest_002" }
        };
        
        allQuests.Add(quest1);
        allQuests.Add(quest2);
        allQuests.Add(quest3);
        
        // Load saved quest progress
        LoadQuestProgress();
        
        // Start available quests
        CheckAvailableQuests();
    }
    
    private void CheckAvailableQuests()
    {
        foreach (var quest in allQuests)
        {
            if (quest.status == Quest.QuestStatus.NotStarted)
            {
                // Check prerequisites
                bool canStart = true;
                foreach (var prereqId in quest.prerequisiteQuestIds)
                {
                    Quest prereq = allQuests.Find(q => q.id == prereqId);
                    if (prereq == null || prereq.status != Quest.QuestStatus.Claimed)
                    {
                        canStart = false;
                        break;
                    }
                }
                
                if (canStart)
                {
                    StartQuest(quest);
                }
            }
        }
    }
    
    public void StartQuest(Quest quest)
    {
        quest.status = Quest.QuestStatus.InProgress;
        activeQuests.Add(quest);
        OnQuestStarted?.Invoke(quest);
        SaveQuestProgress();
    }
    
    public void UpdateQuestProgress(Quest.QuestType type, int amount = 1)
    {
        foreach (var quest in activeQuests)
        {
            if (quest.type == type && quest.status == Quest.QuestStatus.InProgress)
            {
                quest.currentValue += amount;
                
                if (quest.currentValue >= quest.targetValue)
                {
                    CompleteQuest(quest);
                }
            }
        }
        
        SaveQuestProgress();
    }
    
    private void CompleteQuest(Quest quest)
    {
        quest.status = Quest.QuestStatus.Completed;
        quest.currentValue = quest.targetValue;
        OnQuestCompleted?.Invoke(quest);
        
        // Check for new available quests
        CheckAvailableQuests();
        
        SaveQuestProgress();
    }
    
    public void ClaimQuestReward(Quest quest)
    {
        if (quest.status == Quest.QuestStatus.Completed)
        {
            // Give rewards
            if (quest.reward.gold > 0)
            {
                Wallet wallet = FindObjectOfType<Wallet>();
                if (wallet != null)
                    wallet.Add(quest.reward.gold);
            }
            
            if (quest.reward.xp > 0)
            {
                // Give XP
                // PlayerLevelSystem.Instance?.AddXP(quest.reward.xp);
            }
            
            quest.status = Quest.QuestStatus.Claimed;
            activeQuests.Remove(quest);
            OnQuestClaimed?.Invoke(quest);
            
            SaveQuestProgress();
            CheckAvailableQuests();
        }
    }
    
    public List<Quest> GetActiveQuests()
    {
        return activeQuests;
    }
    
    private void SaveQuestProgress()
    {
        // Save to PlayerPrefs or Firebase
        string json = JsonUtility.ToJson(new QuestData { quests = allQuests });
        PlayerPrefs.SetString("Quests", json);
    }
    
    private void LoadQuestProgress()
    {
        string json = PlayerPrefs.GetString("Quests", "");
        if (!string.IsNullOrEmpty(json))
        {
            QuestData data = JsonUtility.FromJson<QuestData>(json);
            allQuests = data.quests;
            
            // Restore active quests
            activeQuests.Clear();
            foreach (var quest in allQuests)
            {
                if (quest.status == Quest.QuestStatus.InProgress || quest.status == Quest.QuestStatus.Completed)
                {
                    activeQuests.Add(quest);
                }
            }
        }
    }
}

[System.Serializable]
public class QuestData
{
    public List<Quest> quests;
}
```

### 2.2. Tích hợp Quest System

Tương tự như Daily Goals, tích hợp vào các hệ thống:
- CropSystem → UpdateQuestProgress(Quest.QuestType.PlantCrop/HarvestCrop)
- AnimalSystem → UpdateQuestProgress(Quest.QuestType.FeedAnimals)
- FishingSystem → UpdateQuestProgress(Quest.QuestType.CatchFish)
- NPCSystem → UpdateQuestProgress(Quest.QuestType.TalkToNPC)

---

## 📊 LEVEL & PROGRESSION SYSTEM

### 3.1. Tạo Script PlayerLevelSystem.cs

```csharp
using System;
using UnityEngine;

[System.Serializable]
public class SkillLevel
{
    public string skillName;
    public int level;
    public int currentXP;
    public int xpToNextLevel;
    
    public SkillLevel(string name)
    {
        skillName = name;
        level = 1;
        currentXP = 0;
        xpToNextLevel = 100;
    }
    
    public void AddXP(int amount)
    {
        currentXP += amount;
        
        while (currentXP >= xpToNextLevel)
        {
            currentXP -= xpToNextLevel;
            level++;
            xpToNextLevel = CalculateXPForLevel(level);
        }
    }
    
    private int CalculateXPForLevel(int level)
    {
        // XP tăng theo công thức: baseXP * (level ^ 1.5)
        return Mathf.RoundToInt(100 * Mathf.Pow(level, 1.5f));
    }
}

public class PlayerLevelSystem : MonoBehaviour
{
    public static PlayerLevelSystem Instance;
    
    [SerializeField] private int playerLevel = 1;
    [SerializeField] private int playerXP = 0;
    [SerializeField] private int xpToNextLevel = 100;
    
    [SerializeField] private SkillLevel farmingSkill = new SkillLevel("Farming");
    [SerializeField] private SkillLevel animalSkill = new SkillLevel("Animal");
    [SerializeField] private SkillLevel fishingSkill = new SkillLevel("Fishing");
    [SerializeField] private SkillLevel miningSkill = new SkillLevel("Mining");
    [SerializeField] private SkillLevel foragingSkill = new SkillLevel("Foraging");
    
    public System.Action<int> OnPlayerLevelUp;
    public System.Action<string, int> OnSkillLevelUp;
    
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            LoadLevelData();
        }
        else
        {
            Destroy(gameObject);
        }
    }
    
    public void AddPlayerXP(int amount)
    {
        playerXP += amount;
        
        while (playerXP >= xpToNextLevel)
        {
            playerXP -= xpToNextLevel;
            playerLevel++;
            xpToNextLevel = CalculateXPForLevel(playerLevel);
            OnPlayerLevelUp?.Invoke(playerLevel);
        }
        
        SaveLevelData();
    }
    
    public void AddSkillXP(string skillName, int amount)
    {
        SkillLevel skill = GetSkill(skillName);
        if (skill != null)
        {
            int oldLevel = skill.level;
            skill.AddXP(amount);
            
            if (skill.level > oldLevel)
            {
                OnSkillLevelUp?.Invoke(skillName, skill.level);
            }
            
            // Player XP cũng tăng khi skill XP tăng
            AddPlayerXP(amount / 2);
        }
        
        SaveLevelData();
    }
    
    private SkillLevel GetSkill(string skillName)
    {
        switch (skillName.ToLower())
        {
            case "farming": return farmingSkill;
            case "animal": return animalSkill;
            case "fishing": return fishingSkill;
            case "mining": return miningSkill;
            case "foraging": return foragingSkill;
            default: return null;
        }
    }
    
    private int CalculateXPForLevel(int level)
    {
        return Mathf.RoundToInt(100 * Mathf.Pow(level, 1.5f));
    }
    
    public int GetPlayerLevel() => playerLevel;
    public int GetPlayerXP() => playerXP;
    public int GetXPToNextLevel() => xpToNextLevel;
    
    public SkillLevel GetFarmingSkill() => farmingSkill;
    public SkillLevel GetAnimalSkill() => animalSkill;
    public SkillLevel GetFishingSkill() => fishingSkill;
    public SkillLevel GetMiningSkill() => miningSkill;
    public SkillLevel GetForagingSkill() => foragingSkill;
    
    private void SaveLevelData()
    {
        // Save to PlayerPrefs or Firebase
        PlayerPrefs.SetInt("PlayerLevel", playerLevel);
        PlayerPrefs.SetInt("PlayerXP", playerXP);
        // Save skills...
    }
    
    private void LoadLevelData()
    {
        playerLevel = PlayerPrefs.GetInt("PlayerLevel", 1);
        playerXP = PlayerPrefs.GetInt("PlayerXP", 0);
        xpToNextLevel = CalculateXPForLevel(playerLevel);
        // Load skills...
    }
}
```

### 3.2. Tích hợp vào các hệ thống

#### **Trong CropSystem.cs**:
```csharp
// Khi trồng cây
PlayerLevelSystem.Instance?.AddSkillXP("Farming", 5);

// Khi thu hoạch
PlayerLevelSystem.Instance?.AddSkillXP("Farming", 10);
```

#### **Trong AnimalSystem.cs**:
```csharp
// Khi thu sản phẩm động vật
PlayerLevelSystem.Instance?.AddSkillXP("Animal", 15);
```

#### **Trong FishingSystem.cs**:
```csharp
// Khi bắt cá
PlayerLevelSystem.Instance?.AddSkillXP("Fishing", 10);
```

---

## 💰 ECONOMY BALANCE

### 4.1. Tạo Script EconomyBalance.cs

```csharp
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "EconomyBalance", menuName = "Game/Economy Balance")]
public class EconomyBalance : ScriptableObject
{
    [System.Serializable]
    public class CropData
    {
        public string cropName;
        public int buyPrice;
        public int sellPrice;
        public int daysToGrow;
    }
    
    [System.Serializable]
    public class AnimalData
    {
        public string animalName;
        public int buyPrice;
        public string productName;
        public int productSellPrice;
        public int daysToROI;
    }
    
    [Header("Crop Prices")]
    public List<CropData> cropPrices = new List<CropData>();
    
    [Header("Animal Prices")]
    public List<AnimalData> animalPrices = new List<AnimalData>();
    
    [Header("Building Prices")]
    public int coopPrice = 4000;
    public int barnPrice = 6000;
    public int shedPrice = 15000;
    
    [Header("Tool Prices")]
    public int basicToolPrice = 500;
    public int upgradedToolPrice = 2000;
    public int masterToolPrice = 10000;
    
    public int GetCropBuyPrice(string cropName)
    {
        CropData crop = cropPrices.Find(c => c.cropName == cropName);
        return crop != null ? crop.buyPrice : 0;
    }
    
    public int GetCropSellPrice(string cropName)
    {
        CropData crop = cropPrices.Find(c => c.cropName == cropName);
        return crop != null ? crop.sellPrice : 0;
    }
    
    public int GetAnimalBuyPrice(string animalName)
    {
        AnimalData animal = animalPrices.Find(a => a.animalName == animalName);
        return animal != null ? animal.buyPrice : 0;
    }
}
```

### 4.2. Setup Economy Balance trong Unity

1. Tạo ScriptableObject: `Assets/Data/EconomyBalance.asset`
2. Điền giá theo bảng trong COMPLETE_GAMEPLAY_DESIGN.md
3. Sử dụng trong ShopManager để set giá

---

## 🎁 REWARD SYSTEM

### 5.1. Tạo Script RewardManager.cs

```csharp
using UnityEngine;

public class RewardManager : MonoBehaviour
{
    public static RewardManager Instance;
    
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
    
    public void GiveReward(Reward reward)
    {
        if (reward.gold > 0)
        {
            Wallet wallet = FindObjectOfType<Wallet>();
            if (wallet != null)
            {
                wallet.Add(reward.gold);
                ShowRewardNotification($"+{reward.gold} Gold");
            }
        }
        
        if (reward.xp > 0)
        {
            PlayerLevelSystem.Instance?.AddPlayerXP(reward.xp);
            ShowRewardNotification($"+{reward.xp} XP");
        }
        
        if (!string.IsNullOrEmpty(reward.itemId))
        {
            // Give item to inventory
            // InventoryManager.Instance?.AddItem(reward.itemId, 1);
            ShowRewardNotification($"Received: {reward.itemId}");
        }
    }
    
    private void ShowRewardNotification(string message)
    {
        // Show UI notification
        Debug.Log($"[Reward] {message}");
        // TODO: Show UI popup
    }
}
```

---

## 🏆 ACHIEVEMENT SYSTEM

### 6.1. Tạo Script AchievementSystem.cs

```csharp
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class Achievement
{
    public string id;
    public string title;
    public string description;
    public int targetValue;
    public int currentValue;
    public Reward reward;
    public bool isUnlocked;
}

public class AchievementSystem : MonoBehaviour
{
    public static AchievementSystem Instance;
    
    [SerializeField] private List<Achievement> achievements = new List<Achievement>();
    
    public System.Action<Achievement> OnAchievementUnlocked;
    
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            InitializeAchievements();
            LoadAchievementProgress();
        }
        else
        {
            Destroy(gameObject);
        }
    }
    
    private void InitializeAchievements()
    {
        // Farming Achievements
        achievements.Add(new Achievement
        {
            id = "ach_farming_001",
            title = "First Crop",
            description = "Trồng cây đầu tiên",
            targetValue = 1,
            currentValue = 0,
            reward = new Reward { gold = 100, xp = 50 },
            isUnlocked = false
        });
        
        achievements.Add(new Achievement
        {
            id = "ach_farming_002",
            title = "Harvest Master",
            description = "Thu hoạch 1000 cây",
            targetValue = 1000,
            currentValue = 0,
            reward = new Reward { gold = 5000, xp = 500 },
            isUnlocked = false
        });
        
        // Animal Achievements
        achievements.Add(new Achievement
        {
            id = "ach_animal_001",
            title = "Chicken Keeper",
            description = "Có 10 con gà",
            targetValue = 10,
            currentValue = 0,
            reward = new Reward { gold = 2000, xp = 200 },
            isUnlocked = false
        });
        
        // Fishing Achievements
        achievements.Add(new Achievement
        {
            id = "ach_fishing_001",
            title = "First Catch",
            description = "Bắt cá đầu tiên",
            targetValue = 1,
            currentValue = 0,
            reward = new Reward { gold = 50, xp = 25 },
            isUnlocked = false
        });
        
        // ... More achievements
    }
    
    public void UpdateAchievement(string achievementId, int amount = 1)
    {
        Achievement achievement = achievements.Find(a => a.id == achievementId);
        if (achievement != null && !achievement.isUnlocked)
        {
            achievement.currentValue += amount;
            
            if (achievement.currentValue >= achievement.targetValue)
            {
                UnlockAchievement(achievement);
            }
            
            SaveAchievementProgress();
        }
    }
    
    private void UnlockAchievement(Achievement achievement)
    {
        achievement.isUnlocked = true;
        achievement.currentValue = achievement.targetValue;
        
        // Give reward
        RewardManager.Instance?.GiveReward(achievement.reward);
        
        OnAchievementUnlocked?.Invoke(achievement);
        SaveAchievementProgress();
    }
    
    public List<Achievement> GetAchievements()
    {
        return achievements;
    }
    
    private void SaveAchievementProgress()
    {
        // Save to PlayerPrefs or Firebase
        string json = JsonUtility.ToJson(new AchievementData { achievements = achievements });
        PlayerPrefs.SetString("Achievements", json);
    }
    
    private void LoadAchievementProgress()
    {
        string json = PlayerPrefs.GetString("Achievements", "");
        if (!string.IsNullOrEmpty(json))
        {
            AchievementData data = JsonUtility.FromJson<AchievementData>(json);
            // Merge với achievements hiện tại
            foreach (var savedAchievement in data.achievements)
            {
                Achievement achievement = achievements.Find(a => a.id == savedAchievement.id);
                if (achievement != null)
                {
                    achievement.currentValue = savedAchievement.currentValue;
                    achievement.isUnlocked = savedAchievement.isUnlocked;
                }
            }
        }
    }
}

[System.Serializable]
public class AchievementData
{
    public List<Achievement> achievements;
}
```

### 6.2. Tích hợp Achievement System

Tương tự như Daily Goals và Quests, tích hợp vào các hệ thống để track progress.

---

## 📝 CHECKLIST IMPLEMENTATION

### Phase 1: Core Systems
- [ ] DailyGoalsManager.cs
- [ ] QuestManager.cs
- [ ] PlayerLevelSystem.cs
- [ ] EconomyBalance.cs
- [ ] RewardManager.cs
- [ ] AchievementSystem.cs

### Phase 2: Integration
- [ ] Tích hợp Daily Goals vào CropSystem
- [ ] Tích hợp Daily Goals vào AnimalSystem
- [ ] Tích hợp Daily Goals vào FishingSystem
- [ ] Tích hợp Quest System vào các hệ thống
- [ ] Tích hợp Level System vào các hệ thống

### Phase 3: UI
- [ ] Daily Goals UI
- [ ] Quest Log UI
- [ ] Level & Skills UI
- [ ] Achievement UI
- [ ] Reward Notification UI

### Phase 4: Testing
- [ ] Test daily goals generation
- [ ] Test quest progression
- [ ] Test level system
- [ ] Test economy balance
- [ ] Test rewards

---

## 🎯 KẾT LUẬN

Tài liệu này cung cấp code cụ thể để implement các hệ thống gameplay. 

### Bước tiếp theo:
1. Copy code vào Unity project
2. Tạo các ScriptableObjects cần thiết
3. Tích hợp vào các hệ thống hiện có
4. Tạo UI cho các hệ thống
5. Test và balance

**Chúc bạn thành công! 🚀**

