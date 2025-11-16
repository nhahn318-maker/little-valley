using UnityEngine;

public class ChickenShopManager : MonoBehaviour
{
    [SerializeField] private ChickenShopDatabase database;
    [SerializeField] private ChickenShopUI shopUI;
    [SerializeField] private ChickenSpawner spawner;
    [SerializeField] private ChickenUnlockStorage unlockStorage;
    [SerializeField] private Wallet wallet;

    private void Awake()
    {
        if (unlockStorage == null) unlockStorage = FindObjectOfType<ChickenUnlockStorage>();
        if (spawner == null) spawner = FindObjectOfType<ChickenSpawner>();
        if (wallet == null) wallet = FindObjectOfType<Wallet>();
    }

    private void Start()
    {
        if (spawner && unlockStorage != null)
        {
            spawner.ApplyUnlocked(unlockStorage.UnlockedIds);
        }

        if (shopUI && database)
        {
            shopUI.Setup(database.chickens, OnBuyChicken, IsOwned, CanAfford);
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
}

