using UnityEngine;

public class ChickenShopManager : MonoBehaviour
{
    [SerializeField] private ChickenShopDatabase database;
    [SerializeField] private ChickenShopUI shopUI;
    [SerializeField] private ChickenSpawner spawner;
    [SerializeField] private ChickenUnlockStorage unlockStorage;
    [SerializeField] private Wallet wallet;
    [SerializeField] private Player player;
    [SerializeField] private ItemManager itemManager;

    private void Awake()
    {
        if (unlockStorage == null) unlockStorage = FindObjectOfType<ChickenUnlockStorage>();
        if (spawner == null) spawner = FindObjectOfType<ChickenSpawner>();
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
            shopUI.Setup(database.chickens, database.items, OnBuyChicken, OnBuyItem, IsOwned, CanAfford, CanAffordItem);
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

    private void OnBuyChicken(ChickenShopItem item)
    {
        if (item == null)
        {
            Debug.LogWarning("[ChickenShop] OnBuyChicken: item NULL");
            return;
        }

        if (unlockStorage == null)
        {
            Debug.LogError("[ChickenShop] OnBuyChicken: unlockStorage NULL");
            return;
        }

        if (wallet == null)
        {
            Debug.LogError("[ChickenShop] OnBuyChicken: wallet NULL");
            return;
        }

        Debug.Log($"[ChickenShop] Try buy '{item.displayName}' for slotId='{item.slotId}', price={item.price}");

        if (string.IsNullOrEmpty(item.slotId))
        {
            Debug.LogError("[ChickenShop] OnBuyChicken: item.slotId EMPTY");
            return;
        }

        if (unlockStorage.IsUnlocked(item.slotId))
        {
            Debug.Log($"[ChickenShop] Slot '{item.slotId}' already unlocked -> skip");
            return;
        }

        if (!wallet.Spend(item.price))
        {
            Debug.LogWarning("[ChickenShop] Not enough gold to buy chicken.");
            return;
        }

        unlockStorage.Unlock(item.slotId);
        Debug.Log($"[ChickenShop] Unlocked slot '{item.slotId}'. Activating slot in spawner...");

        bool activated = spawner != null && spawner.ActivateSlot(item.slotId);
        Debug.Log($"[ChickenShop] ActivateSlot('{item.slotId}') result = {activated}");

        shopUI?.Refresh();
        LoadDataManager.RaiseGoldChanged();
    }

    private bool IsOwned(ChickenShopItem item)
    {
        if (item == null || unlockStorage == null) return false;
        return unlockStorage.IsUnlocked(item.slotId);
    }

    private bool CanAfford(ChickenShopItem item)
    {
        if (item == null || wallet == null) return true;
        return wallet.CanAfford(item.price);
    }

    // ===== Items (Buy to Inventory) =====
    private void OnBuyItem(ItemData itemData)
    {
        if (itemData == null)
        {
            Debug.LogWarning("[ChickenShop] OnBuyItem: itemData NULL");
            return;
        }

        if (wallet == null)
        {
            Debug.LogError("[ChickenShop] OnBuyItem: wallet NULL");
            return;
        }

        if (player?.inventory == null)
        {
            Debug.LogError("[ChickenShop] OnBuyItem: player/inventory NULL");
            return;
        }

        if (itemManager == null)
        {
            Debug.LogError("[ChickenShop] OnBuyItem: itemManager NULL");
            return;
        }

        int price = itemData.buyPrice;
        if (price <= 0)
        {
            Debug.LogWarning($"[ChickenShop] Item '{itemData.itemName}' không có buyPrice hoặc giá = 0");
            return;
        }

        Debug.Log($"[ChickenShop] Try buy item '{itemData.itemName}', price={price}");

        if (!wallet.CanAfford(price))
        {
            Debug.LogWarning("[ChickenShop] Not enough gold to buy item.");
            return;
        }

        // Kiểm tra item có trong ItemManager không
        var itemPrefab = itemManager.GetItemByName(itemData.itemName);
        if (itemPrefab == null || itemPrefab.data == null)
        {
            Debug.LogWarning($"[ChickenShop] Không tìm thấy Item '{itemData.itemName}' trong ItemManager");
            return;
        }

        // Thêm vào inventory
        if (!TryAddItemToInventory(itemData))
        {
            Debug.LogWarning($"[ChickenShop] Inventory full, không thể mua {itemData.itemName}.");
            return;
        }

        // Trừ vàng
        wallet.Spend(price);
        Debug.Log($"[ChickenShop] Mua thành công {itemData.itemName} (-{price}G). Gold còn lại = {wallet.Gold}");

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

