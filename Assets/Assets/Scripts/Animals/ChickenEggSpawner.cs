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

    [Header("Egg Settings")]
    [SerializeField] private string eggItemName = "Egg";
    [SerializeField] private Transform[] spawnPoints;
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

        int chickenCount = unlockStorage.UnlockedIds?.Count() ?? 0;
        if (chickenCount <= 0) return;

        for (int i = 0; i < chickenCount; i++)
        {
            Vector3 spawnPos = GetSpawnPosition(i);
            var egg = Instantiate(_eggPrefab, spawnPos, Quaternion.identity);
            _spawnedEggs.Add(egg);
        }

        _lastSpawnDay = currentDay;
        PlayerPrefs.SetInt(_saveKey, _lastSpawnDay);
        PlayerPrefs.Save();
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
        if (spawnPoints != null && spawnPoints.Length > 0)
        {
            Transform point = spawnPoints[index % spawnPoints.Length];
            if (point != null)
            {
                return point.position + (Vector3)(Random.insideUnitCircle * randomRadius);
            }
        }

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
        if (spawnPoints != null && spawnPoints.Length > 0)
        {
            foreach (var point in spawnPoints)
            {
                if (point == null) continue;
                Gizmos.DrawWireSphere(point.position, randomRadius);
            }
        }
        else
        {
            Gizmos.DrawWireSphere(transform.position, randomRadius);
        }
    }
}

