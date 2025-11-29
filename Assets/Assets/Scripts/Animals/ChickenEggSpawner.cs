using System.Collections.Generic;
using System.Linq;
using UnityEngine;

/// <summary>
/// Sinh trứng gà mỗi ngày dựa trên số slot gà đã mở trong Chicken Coop.
/// Tạo các prefab Item (có Component Collectable) để player có thể nhặt.
/// </summary>
public class ChickenEggSpawner : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private DayAndNightManager dayNightManager;
    [SerializeField] private ChickenUnlockStorage unlockStorage;
    [SerializeField] private ItemManager itemManager;
    [SerializeField] private ChickenSpawner chickenSpawner;

    [Header("Egg Settings")]
    [SerializeField] private string eggItemName = "Egg";
    [SerializeField] [Tooltip("GameObject chứa vùng spawn trứng. Nếu có children Transform sẽ dùng chúng làm spawn points, nếu không sẽ spawn quanh transform của nó.")]
    private GameObject eggSpawnLocation;
    [SerializeField] [Tooltip("Nếu không đủ spawn point sẽ cộng offset ngẫu nhiên trong bán kính này quanh transform.")]
    private float randomRadius = 0.5f;
    [SerializeField] [Tooltip("Sinh trứng ngay khi load scene nếu chưa sinh trong ngày hiện tại.")]
    private bool spawnOnStart = true;

    private Item _eggPrefab;
    private int _lastSpawnDay = -1;
    private string _saveKey;
    private readonly List<Item> _spawnedEggs = new List<Item>();

    private void Awake()
    {
        if (!dayNightManager) dayNightManager = FindObjectOfType<DayAndNightManager>();
        if (!unlockStorage) unlockStorage = FindObjectOfType<ChickenUnlockStorage>();
        if (!itemManager) itemManager = FindObjectOfType<ItemManager>();
        if (!chickenSpawner) chickenSpawner = FindObjectOfType<ChickenSpawner>();

        _saveKey = $"CHICKEN_EGG_DAY_{gameObject.GetInstanceID()}";
        _lastSpawnDay = PlayerPrefs.GetInt(_saveKey, -1);

        CacheEggPrefab();
    }

    private void Start()
    {
        if (spawnOnStart)
        {
            TrySpawnEggs(force: true);
        }
    }

    private void Update()
    {
        TrySpawnEggs(force: false);
        CleanupDestroyedEggs();
    }

    private void TrySpawnEggs(bool force)
    {
        if (dayNightManager == null || unlockStorage == null) return;
        if (!EnsureEggPrefab()) return;

        int currentDay = GetCurrentGameDay();
        if (!force && currentDay <= _lastSpawnDay) return;

        var unlockedIds = unlockStorage.UnlockedIds?.ToList() ?? new List<string>();
        if (unlockedIds.Count <= 0) return;

        // Đếm số gà đã được cho ăn grain ngày hôm trước
        int fedChickenCount = 0;
        foreach (string slotId in unlockedIds)
        {
            ChickenFeeder feeder = GetChickenFeederBySlotId(slotId);
            if (feeder != null && feeder.WasFedYesterday())
            {
                fedChickenCount++;
            }
        }

        // Chỉ spawn trứng cho số gà đã được cho ăn grain ngày hôm trước
        if (fedChickenCount <= 0)
        {
            Debug.Log("[ChickenEggSpawner] Không có gà nào được cho ăn grain ngày hôm trước, không spawn trứng.");
            _lastSpawnDay = currentDay;
            PlayerPrefs.SetInt(_saveKey, _lastSpawnDay);
            PlayerPrefs.Save();
            return;
        }

        for (int i = 0; i < fedChickenCount; i++)
        {
            Vector3 spawnPos = GetSpawnPosition(i);
            var egg = Instantiate(_eggPrefab, spawnPos, Quaternion.identity);
            // Giảm kích thước item khi spawn
            egg.transform.localScale = Vector3.one * 0.7f;
            _spawnedEggs.Add(egg);
        }

        _lastSpawnDay = currentDay;
        PlayerPrefs.SetInt(_saveKey, _lastSpawnDay);
        PlayerPrefs.Save();
        
        Debug.Log($"[ChickenEggSpawner] Đã spawn {fedChickenCount} trứng cho {unlockedIds.Count} gà (chỉ gà được cho ăn grain ngày hôm trước).");
    }

    /// <summary>
    /// Tìm ChickenFeeder component dựa trên SlotId.
    /// Tìm trong ChickenSlot có SlotId tương ứng, sau đó tìm ChickenFeeder trong children hoặc parent.
    /// </summary>
    private ChickenFeeder GetChickenFeederBySlotId(string slotId)
    {
        if (string.IsNullOrEmpty(slotId) || chickenSpawner == null) return null;

        // Tìm tất cả ChickenSlot trong scene
        ChickenSlot[] allSlots = FindObjectsOfType<ChickenSlot>();
        foreach (var slot in allSlots)
        {
            if (slot != null && slot.SlotId == slotId)
            {
                // Tìm ChickenFeeder trong children của slot
                ChickenFeeder feeder = slot.GetComponentInChildren<ChickenFeeder>();
                if (feeder != null) return feeder;

                // Nếu không tìm thấy trong children, tìm trong parent
                feeder = slot.GetComponentInParent<ChickenFeeder>();
                if (feeder != null) return feeder;
            }
        }

        return null;
    }

    private void CleanupDestroyedEggs()
    {
        for (int i = _spawnedEggs.Count - 1; i >= 0; i--)
        {
            if (_spawnedEggs[i] == null)
            {
                _spawnedEggs.RemoveAt(i);
            }
        }
    }

    private Vector3 GetSpawnPosition(int index)
    {
        // Ưu tiên dùng eggSpawnLocation nếu có
        if (eggSpawnLocation != null)
        {
            Transform spawnLocationTransform = eggSpawnLocation.transform;
            
            // Kiểm tra xem có children Transform không
            if (spawnLocationTransform.childCount > 0)
            {
                // Dùng children làm spawn points
                int childIndex = index % spawnLocationTransform.childCount;
                Transform child = spawnLocationTransform.GetChild(childIndex);
                if (child != null)
                {
                    return child.position + (Vector3)(Random.insideUnitCircle * randomRadius);
                }
            }
            
            // Nếu không có children, spawn quanh transform của eggSpawnLocation
            return spawnLocationTransform.position + (Vector3)(Random.insideUnitCircle * randomRadius);
        }

        // Fallback về transform của script nếu không có eggSpawnLocation
        return transform.position + (Vector3)(Random.insideUnitCircle * randomRadius);
    }

    private int GetCurrentGameDay()
    {
        if (dayNightManager == null) return 0;
        double absSeconds = dayNightManager.GetGameSecondsAbsolute();
        return Mathf.FloorToInt((float)(absSeconds / 86400.0));
    }

    private bool EnsureEggPrefab()
    {
        if (_eggPrefab != null) return true;
        return CacheEggPrefab();
    }

    private bool CacheEggPrefab()
    {
        if (itemManager == null || string.IsNullOrEmpty(eggItemName))
        {
            Debug.LogWarning("[ChickenEggSpawner] Thiếu ItemManager hoặc eggItemName chưa set.");
            return false;
        }

        _eggPrefab = itemManager.GetItemByName(eggItemName);
        if (_eggPrefab == null)
        {
            Debug.LogWarning($"[ChickenEggSpawner] Không tìm thấy Item '{eggItemName}' trong ItemManager.");
            return false;
        }

        if (_eggPrefab.GetComponent<Collectable>() == null)
        {
            Debug.LogWarning($"[ChickenEggSpawner] Prefab '{eggItemName}' không có Collectable nên player sẽ không nhặt được.");
        }

        return true;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        
        // Vẽ gizmo cho eggSpawnLocation nếu có
        if (eggSpawnLocation != null)
        {
            Transform spawnLocationTransform = eggSpawnLocation.transform;
            
            if (spawnLocationTransform.childCount > 0)
            {
                // Vẽ cho từng child
                for (int i = 0; i < spawnLocationTransform.childCount; i++)
                {
                    Transform child = spawnLocationTransform.GetChild(i);
                    if (child != null)
                    {
                        Gizmos.DrawWireSphere(child.position, randomRadius);
                    }
                }
            }
            else
            {
                // Vẽ quanh transform của eggSpawnLocation
                Gizmos.DrawWireSphere(spawnLocationTransform.position, randomRadius);
            }
        }
        else
        {
            // Fallback về transform của script nếu không có eggSpawnLocation
            Gizmos.DrawWireSphere(transform.position, randomRadius);
        }
    }
}

