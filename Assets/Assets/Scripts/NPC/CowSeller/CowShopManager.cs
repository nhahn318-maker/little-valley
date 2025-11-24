using UnityEngine;

public class CowShopManager : MonoBehaviour
{
    [SerializeField] private CowShopDatabase database;
    [SerializeField] private CowShopUI shopUI;
    [SerializeField] private CowSpawner spawner;
    [SerializeField] private CowUnlockStorage unlockStorage;
    [SerializeField] private Wallet wallet;
    [SerializeField] private Player player;
    [SerializeField] private ItemManager itemManager;

    private void Awake()
    {
        if (unlockStorage == null) unlockStorage = FindObjectOfType<CowUnlockStorage>();
        if (spawner == null) spawner = FindObjectOfType<CowSpawner>();
        if (wallet == null) wallet = FindObjectOfType<Wallet>();
        if (player == null) player = FindObjectOfType<Player>();
        if (itemManager == null) itemManager = FindObjectOfType<ItemManager>();
    }

    private void Start()
    {
        if (spawner && unlockStorage != null)
        {
            spawner.ApplyUnlocked(unlockStorage.UnlockedIds);
        }

        if (shopUI && database)
        {
            shopUI.Setup(database.cows, database.items, OnBuyCow, OnBuyItem, IsOwned, CanAfford, CanAffordItem);
        }
    }

    public void OpenShop()
    {
        shopUI?.Open();
    }

    public void CloseShop()
    {
        shopUI?.Close();
    }

    private void OnBuyCow(CowShopItem item)
    {
        if (item == null)
        {
            Debug.LogWarning("[CowShop] OnBuyCow: item NULL");
            return;
        }

        if (unlockStorage == null)
        {
            Debug.LogError("[CowShop] OnBuyCow: unlockStorage NULL");
            return;
        }

        if (wallet == null)
        {
            Debug.LogError("[CowShop] OnBuyCow: wallet NULL");
            return;
        }

        Debug.Log($"[CowShop] Try buy '{item.displayName}' for slotId='{item.slotId}', price={item.price}");

        if (string.IsNullOrEmpty(item.slotId))
        {
            Debug.LogError("[CowShop] OnBuyCow: item.slotId EMPTY");
            return;
        }

        if (unlockStorage.IsUnlocked(item.slotId))
        {
            Debug.Log($"[CowShop] Slot '{item.slotId}' already unlocked -> skip");
            return;
        }

        if (!wallet.Spend(item.price))
        {
            Debug.LogWarning("[CowShop] Not enough gold to buy cow.");
            return;
        }

        unlockStorage.Unlock(item.slotId);
        Debug.Log($"[CowShop] Unlocked slot '{item.slotId}'. Activating slot in spawner...");

        bool activated = spawner != null && spawner.ActivateSlot(item.slotId);
        Debug.Log($"[CowShop] ActivateSlot('{item.slotId}') result = {activated}");

        shopUI?.Refresh();
        LoadDataManager.RaiseGoldChanged();
    }

    private bool IsOwned(CowShopItem item)
    {
        if (item == null || unlockStorage == null) return false;
        return unlockStorage.IsUnlocked(item.slotId);
    }

    private bool CanAfford(CowShopItem item)
    {
        if (item == null || wallet == null) return true;
        return wallet.CanAfford(item.price);
    }

    // ===== Items (Buy to Inventory) =====
    private void OnBuyItem(ItemData itemData)
    {
        if (itemData == null)
        {
            Debug.LogWarning("[CowShop] OnBuyItem: itemData NULL");
            return;
        }

        if (wallet == null)
        {
            Debug.LogError("[CowShop] OnBuyItem: wallet NULL");
            return;
        }

        if (player?.inventory == null)
        {
            Debug.LogError("[CowShop] OnBuyItem: player/inventory NULL");
            return;
        }

        if (itemManager == null)
        {
            Debug.LogError("[CowShop] OnBuyItem: itemManager NULL");
            return;
        }

        int price = itemData.buyPrice;
        if (price <= 0)
        {
            Debug.LogWarning($"[CowShop] Item '{itemData.itemName}' không có buyPrice hoặc giá = 0");
            return;
        }

        Debug.Log($"[CowShop] Try buy item '{itemData.itemName}', price={price}");

        if (!wallet.CanAfford(price))
        {
            Debug.LogWarning("[CowShop] Not enough gold to buy item.");
            return;
        }

        // Kiểm tra item có trong ItemManager không
        var itemPrefab = itemManager.GetItemByName(itemData.itemName);
        if (itemPrefab == null || itemPrefab.data == null)
        {
            Debug.LogWarning($"[CowShop] Không tìm thấy Item '{itemData.itemName}' trong ItemManager");
            return;
        }

        // Thêm vào inventory
        if (!TryAddItemToInventory(itemData))
        {
            Debug.LogWarning($"[CowShop] Inventory full, không thể mua {itemData.itemName}.");
            return;
        }

        // Trừ vàng
        wallet.Spend(price);
        Debug.Log($"[CowShop] Mua thành công {itemData.itemName} (-{price}G). Gold còn lại = {wallet.Gold}");

        shopUI?.Refresh();
        LoadDataManager.RaiseGoldChanged();
    }

    private bool TryAddItemToInventory(ItemData data)
    {
        if (player?.inventory == null || data == null) return false;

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

    public bool CanAffordItem(ItemData itemData)
    {
        if (itemData == null || wallet == null) return true;
        return wallet.CanAfford(itemData.buyPrice);
    }
}

