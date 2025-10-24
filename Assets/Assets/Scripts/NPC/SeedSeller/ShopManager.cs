using UnityEngine;
using System.Reflection;

public class ShopManager : MonoBehaviour {
    [Header("Refs")]
    [SerializeField] private Player player;
    [SerializeField] private Wallet wallet;
    [SerializeField] private ItemManager itemManager;
    [SerializeField] private InventoryPersistence inventoryPersistence;
    [SerializeField] private WalletPersistence walletPersistence; // optional

    void Awake()
    {
        if (player == null) player = FindObjectOfType<Player>();
        if (wallet == null) wallet = FindObjectOfType<Wallet>();
        if (itemManager == null) itemManager = FindObjectOfType<ItemManager>();
        if (inventoryPersistence == null) inventoryPersistence = FindObjectOfType<InventoryPersistence>();
        if (walletPersistence == null) walletPersistence = FindObjectOfType<WalletPersistence>();
    }

    // ===================== BUY =====================
    public bool TryBuyByName(string itemName, int price)
    {
        if (player?.inventory == null) { Debug.LogError("Player/Inventory NULL"); return false; }
        if (wallet == null) { Debug.LogError("Wallet NULL"); return false; }
        if (itemManager == null) { Debug.LogError("ItemManager NULL"); return false; }

        Debug.Log($"[Shop] Thử mua {itemName} với giá {price}. Gold hiện tại = {wallet.Gold}");

        if (!wallet.CanAfford(price))
        {
            Debug.LogWarning("[Shop] Không đủ vàng.");
            return false;
        }

        var prefab = itemManager.GetItemByName(itemName);
        if (prefab == null || prefab.data == null)
        {
            Debug.LogWarning($"[Shop] Không tìm thấy ItemData cho '{itemName}'");
            return false;
        }

        bool added = TryAddItemToInventory(prefab.data);
        if (!added)
        {
            Debug.LogWarning($"[Shop] Inventory full, không thể add {itemName}");
            return false;
        }

        // Trừ vàng
        wallet.Spend(price);
        SyncGoldToUser(); // ✅ đồng bộ HUD

        SafeInvoke(walletPersistence, "Save");
        Debug.Log($"[Shop] Mua thành công {itemName} (-{price}G). Gold còn lại = {wallet.Gold}");
        return true;
    }

    bool TryAddItemToInventory(ItemData data)
    {
        // Ưu tiên stack
        foreach (var slot in player.inventory.slots)
        {
            if (slot.itemName == data.itemName && slot.CanAddItem())
            {
                slot.itemName = data.itemName;
                slot.icon = data.icon;
                slot.count++;
                player.inventory.OnChanged?.Invoke();
                return true;
            }
        }
        // Tìm slot trống
        foreach (var slot in player.inventory.slots)
        {
            if (string.IsNullOrEmpty(slot.itemName))
            {
                slot.itemName = data.itemName;
                slot.icon = data.icon;
                slot.count = 1;
                player.inventory.OnChanged?.Invoke();
                return true;
            }
        }
        return false;
    }

    // ===================== SELL =====================
    public bool TrySellByName(string itemName, int unitPrice)
    {
        if (player?.inventory == null) { Debug.LogError("Player/Inventory NULL"); return false; }
        if (wallet == null) { Debug.LogError("Wallet NULL"); return false; }

        var slot = FindSlot(itemName);
        if (slot == null || slot.count <= 0)
        {
            Debug.LogWarning($"[Shop] Không có '{itemName}' trong kho để bán.");
            return false;
        }

        // Giảm 1 đơn vị
        slot.count--;
        if (slot.count == 0)
        {
            slot.itemName = "";
            slot.icon = null;
        }

        player.inventory.OnChanged?.Invoke();

        // Cộng vàng
        CreditGold(unitPrice);
        SyncGoldToUser(); // ✅ đồng bộ HUD

        SafeInvoke(walletPersistence, "Save");
        Debug.Log($"[Shop] Bán thành công {itemName} (+{unitPrice}G). Gold hiện tại = {wallet.Gold}");
        return true;
    }

    public bool TrySellAllByName(string itemName, int unitPrice)
    {
        var slot = FindSlot(itemName);
        if (slot == null || slot.count <= 0) return false;

        int qty = slot.count;
        slot.count = 0;
        slot.itemName = "";
        slot.icon = null;

        player.inventory.OnChanged?.Invoke();

        int gained = unitPrice * qty;
        CreditGold(gained);
        SyncGoldToUser(); // ✅ đồng bộ HUD

        SafeInvoke(walletPersistence, "Save");
        Debug.Log($"[Shop] Bán hết {qty} x {itemName} (+{gained}G). Gold hiện tại = {wallet.Gold}");
        return true;
    }

    // ===================== HELPERS =====================
    private Inventory.Slot FindSlot(string itemName)
        => player?.inventory?.slots?.Find(s => s.itemName == itemName);

    private void CreditGold(int amount)
    {
        if (wallet == null) return;

        var t = wallet.GetType();
        MethodInfo m =
            t.GetMethod("Earn") ??
            t.GetMethod("Add") ??
            t.GetMethod("Deposit") ??
            t.GetMethod("AddGold");

        if (m != null)
        {
            m.Invoke(wallet, new object[] { amount });
            return;
        }

        // Thử property Gold có setter
        var p = t.GetProperty("Gold", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
        if (p != null && p.CanRead && p.CanWrite && p.PropertyType == typeof(int))
        {
            int cur = (int)p.GetValue(wallet);
            p.SetValue(wallet, cur + amount);
            return;
        }

        Debug.LogWarning("[Shop] Không tìm thấy API cộng vàng trong Wallet. Hãy thêm Wallet.AddGold(int) hoặc Earn/Deposit.");
    }

    private void SafeInvoke(object obj, string method)
    {
        if (obj == null) return;
        var m = obj.GetType().GetMethod(method, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
        if (m != null) m.Invoke(obj, null);
    }

    // ✅ Đồng bộ Wallet.Gold -> userInGame.Gold và bắn event HUD
    private void SyncGoldToUser()
    {
        if (LoadDataManager.userInGame != null && wallet != null)
        {
            LoadDataManager.userInGame.Gold = wallet.Gold;
            LoadDataManager.RaiseGoldChanged();
        }
    }
}
