using System.Collections;
using System.Collections.Generic;
using Firebase.Database;
using UnityEngine;

[System.Serializable]
public struct StarterItem {
    public string itemName;   // TRÙNG hệt ItemData.itemName
    public int count;         // Tool để 1, đồ tiêu hao thì >1
}

[DefaultExecutionOrder(0)] // ItemManager (nếu có) nên chạy sớm hơn, VD: -50
public class InventoryPersistence : MonoBehaviour {
    [Header("Refs")]
    [SerializeField] private Player player;
    [SerializeField] private ItemManager itemManager;
    [SerializeField] private FirebaseDatabaseManager databaseManager;

    [Header("Fallback Item Database (kéo ItemData vào đây)")]
    [Tooltip("Kéo tất cả ItemData có thể xuất hiện trong inventory (Axe, Hoe, Pickaxe, Sickle, Fishing_Rod, Watering_Can, Beetroot, Beetroot_Seeds, Cabbage_Seeds, Tomato_Seeds, Watermelon_Seeds, Cabbage, Tomato, Watermelon, ...)")]
    [SerializeField] private List<ItemData> itemDatabase;

    [Header("Starter Kit (kéo/điền ở Inspector)")]
    [Tooltip("Tên phải khớp EXACT với ItemData.itemName")]
    [SerializeField]
    private List<StarterItem> starterItems = new List<StarterItem> {
        new StarterItem{ itemName = "Watering_Can",   count = 1 },
        new StarterItem{ itemName = "Pickaxe",        count = 1 },
        new StarterItem{ itemName = "Hoe",            count = 1 },
        new StarterItem{ itemName = "Axe",            count = 1 },
        new StarterItem{ itemName = "Sickle",         count = 1 },
        new StarterItem{ itemName = "FishingRod",     count = 1 },
        // Thêm seed nếu muốn cấp sẵn:
        // new StarterItem{ itemName = "Beetroot_Seeds",   count = 5 },
        // new StarterItem{ itemName = "Cabbage_Seeds",    count = 5 },
        // new StarterItem{ itemName = "Tomato_Seeds",     count = 5 },
        // new StarterItem{ itemName = "Watermelon_Seeds", count = 5 },
    };

    private const float SAVE_COOLDOWN = 0.3f;
    private float nextSaveTime;
    private bool pending;

    void Awake()
    {
        if (!player) player = FindObjectOfType<Player>();
        if (!itemManager) itemManager = FindObjectOfType<ItemManager>();
        if (!databaseManager) databaseManager = FindObjectOfType<FirebaseDatabaseManager>();
    }

    IEnumerator Start()
    {
        // chờ có uid
        yield return new WaitUntil(() => LoadDataManager.firebaseUser != null);

        // 1) LOAD từ Firebase
        yield return LoadInventoryFromFirebase();

        // 2) BÙ STARTER KIT nếu thiếu
        EnsureStarterKit();
    }

    void OnEnable() { Hook(); }
    void OnDisable() { Unhook(); if (pending) SaveNow(); }
    void OnApplicationPause(bool pause) { if (pause && pending) SaveNow(); }
    void OnApplicationQuit() { if (pending) SaveNow(); }

    void Hook() { if (player?.inventory != null) player.inventory.OnChanged += SaveDebounced; }
    void Unhook() { if (player?.inventory != null) player.inventory.OnChanged -= SaveDebounced; }

    void Update()
    {
        if (pending && Time.time >= nextSaveTime)
        {
            pending = false;
            SaveNow();
        }
    }
    void SaveDebounced()
    {
        pending = true;
        nextSaveTime = Time.time + SAVE_COOLDOWN;
    }

    // ===== SAVE: Users/{uid}/inventory => dictionary { itemName: count } =====
    public void SaveNow()
    {
        if (player?.inventory == null) return;
        var uid = LoadDataManager.firebaseUser?.UserId;
        if (string.IsNullOrEmpty(uid)) return;

        var invMap = new Dictionary<string, object>();
        for (int i = 0; i < player.inventory.slots.Count; i++)
        {
            var s = player.inventory.slots[i];
            var slotData = new Dictionary<string, object> {
            { "itemName", s.itemName },
            { "count", s.count }
        };
            invMap[i.ToString()] = slotData;
        }

        databaseManager.WriteObject($"Users/{uid}/inventory", invMap);
        Debug.Log("[InventoryPersistence] Saved full slot data.");
    }


    // ===== LOAD từ Firebase =====
    IEnumerator LoadInventoryFromFirebase()
    {
        var uid = LoadDataManager.firebaseUser.UserId;
        var task = FirebaseDatabase.DefaultInstance.RootReference
                     .Child("Users").Child(uid).Child("inventory")
                     .GetValueAsync();
        yield return new WaitUntil(() => task.IsCompleted);

        if (task.Exception != null)
        {
            Debug.LogError("[InventoryPersistence] Read inventory failed: " + task.Exception);
            yield break;
        }

        var snap = task.Result;
        if (player?.inventory == null) yield break;

        // clear trước
        for (int i = 0; i < player.inventory.slots.Count; i++)
        {
            var s = player.inventory.slots[i];
            s.itemName = "";
            s.icon = null;
            s.count = 0;
            player.inventory.slots[i] = s;
        }

        if (snap != null && snap.Exists)
        {
            foreach (var child in snap.Children)
            {
                int index;
                if (!int.TryParse(child.Key, out index)) continue;
                if (index < 0 || index >= player.inventory.slots.Count) continue;

                string itemName = child.Child("itemName").Value?.ToString();
                int count = int.TryParse(child.Child("count").Value?.ToString(), out var n) ? n : 0;

                var data = GetItemData(itemName);
                if (data != null)
                {
                    var slot = player.inventory.slots[index];
                    slot.itemName = itemName;
                    slot.count = count;
                    slot.icon = data.icon;
                    player.inventory.slots[index] = slot;
                }
            }
        }

        player.inventory.OnChanged?.Invoke();
    }


    // ===== Starter kit =====
    void EnsureStarterKit()
    {
        if (player?.inventory == null) return;

        bool changed = false;
        foreach (var st in starterItems)
        {
            if (string.IsNullOrEmpty(st.itemName) || st.count <= 0) continue;

            int have = CountInInventory(st.itemName);
            int need = st.count - have;
            if (need > 0)
            {
                var data = GetItemData(st.itemName);
                if (data == null)
                {
                    Debug.LogWarning($"[StarterKit] Thiếu ItemData cho '{st.itemName}'");
                    continue;
                }
                for (int i = 0; i < need; i++)
                    player.inventory.AddByData(data);
                changed = true;
            }
        }

        if (changed)
        {
            SaveNow();
            player.inventory.OnChanged?.Invoke();
        }
    }

    int CountInInventory(string itemName)
    {
        int total = 0;
        for (int i = 0; i < player.inventory.slots.Count; i++)
        {
            var s = player.inventory.slots[i];
            if (s.itemName == itemName) total += s.count;
        }
        return total;
    }

    // ===== Tra ItemData theo tên (exact + fallback) =====
    ItemData GetItemData(string itemName)
    {
        // 1) ItemManager exact
        var prefab = itemManager != null ? itemManager.GetItemByName(itemName) : null;
        if (prefab != null) return prefab.data;

        // 2) Fallback: itemDatabase exact
        if (itemDatabase != null)
        {
            for (int i = 0; i < itemDatabase.Count; i++)
            {
                var it = itemDatabase[i];
                if (it != null && it.itemName == itemName) return it;
            }
        }

        // 3) Fallback: normalized (space <-> '_' & ignore case) trong itemDatabase
        if (itemDatabase != null)
        {
            string Norm(string s) => string.IsNullOrEmpty(s) ? "" : s.Replace(' ', '_').ToLowerInvariant();
            string key = Norm(itemName);
            for (int i = 0; i < itemDatabase.Count; i++)
            {
                var it = itemDatabase[i];
                if (it == null) continue;
                if (Norm(it.itemName) == key)
                {
                    Debug.LogWarning($"[InventoryPersistence] gần đúng: '{it.itemName}' ≈ '{itemName}'");
                    return it;
                }
            }
        }

        return null;
    }
}
