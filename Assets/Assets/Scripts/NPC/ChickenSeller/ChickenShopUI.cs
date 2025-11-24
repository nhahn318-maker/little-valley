using UnityEngine;
using System;
using System.Collections.Generic;

public class ChickenShopUI : MonoBehaviour
{
    [SerializeField] private GameObject panel;
    [SerializeField] private Transform listParent;
    [SerializeField] private GameObject rowPrefab;
    [SerializeField] private PlayerMovement playerMovement;

    private readonly List<ChickenShopRowUI> chickenRows = new List<ChickenShopRowUI>();
    private readonly List<ChickenShopRowUI> cowRows = new List<ChickenShopRowUI>();
    private readonly List<ChickenShopRowUI> itemRows = new List<ChickenShopRowUI>();
    private Action<ChickenShopItem> onBuyChicken;
    private Action<CowShopItem> onBuyCow;
    private Action<ItemData> onBuyItem;
    private Func<ChickenShopItem, bool> canAffordChicken;
    private Func<CowShopItem, bool> canAffordCow;
    private Func<ItemData, bool> canAffordItem;
    private Func<ChickenShopItem, bool> isOwnedChicken;
    private Func<CowShopItem, bool> isOwnedCow;
    private List<ChickenShopItem> chickenItems;
    private List<CowShopItem> cowItems;
    private List<ItemData> shopItems;

    public void Setup(List<ChickenShopItem> chickens,
                      List<ItemData> items,
                      Action<ChickenShopItem> buyChickenCallback,
                      Action<ItemData> buyItemCallback,
                      Func<ChickenShopItem, bool> ownedChecker,
                      Func<ChickenShopItem, bool> affordChickenChecker,
                      Func<ItemData, bool> affordItemChecker)
    {
        Setup(chickens, new List<CowShopItem>(), items, buyChickenCallback, null, buyItemCallback, ownedChecker, null, affordChickenChecker, null, affordItemChecker);
    }

    public void Setup(List<ChickenShopItem> chickens,
                      List<CowShopItem> cows,
                      List<ItemData> items,
                      Action<ChickenShopItem> buyChickenCallback,
                      Action<CowShopItem> buyCowCallback,
                      Action<ItemData> buyItemCallback,
                      Func<ChickenShopItem, bool> ownedChickenChecker,
                      Func<CowShopItem, bool> ownedCowChecker,
                      Func<ChickenShopItem, bool> affordChickenChecker,
                      Func<CowShopItem, bool> affordCowChecker,
                      Func<ItemData, bool> affordItemChecker)
    {
        chickenItems = chickens;
        cowItems = cows;
        shopItems = items;
        onBuyChicken = buyChickenCallback;
        onBuyCow = buyCowCallback;
        onBuyItem = buyItemCallback;
        isOwnedChicken = ownedChickenChecker;
        isOwnedCow = ownedCowChecker;
        canAffordChicken = affordChickenChecker;
        canAffordCow = affordCowChecker;
        canAffordItem = affordItemChecker;
        BuildList();
    }

    // Overload để tương thích với code cũ
    public void Setup(List<ChickenShopItem> items,
                      Action<ChickenShopItem> buyCallback,
                      Func<ChickenShopItem, bool> ownedChecker,
                      Func<ChickenShopItem, bool> affordChecker)
    {
        Setup(items, new List<ItemData>(), buyCallback, null, ownedChecker, affordChecker, null);
    }

    private void BuildList()
    {
        if (!listParent || !rowPrefab) return;

        // Xóa tất cả rows cũ
        foreach (Transform child in listParent)
            Destroy(child.gameObject);
        chickenRows.Clear();
        cowRows.Clear();
        itemRows.Clear();

        // Build chicken rows
        if (chickenItems != null)
        {
            foreach (var item in chickenItems)
            {
                if (!item) continue;
                var go = Instantiate(rowPrefab, listParent);
                var row = go.GetComponent<ChickenShopRowUI>();
                if (row != null)
                {
                    row.Bind(item, () => onBuyChicken?.Invoke(item));
                    chickenRows.Add(row);
                }
            }
        }

        // Build cow rows (tạo temporary ChickenShopItem để bind)
        if (cowItems != null)
        {
            foreach (var cowItem in cowItems)
            {
                if (!cowItem) continue;
                var go = Instantiate(rowPrefab, listParent);
                var row = go.GetComponent<ChickenShopRowUI>();
                if (row != null)
                {
                    // Tạo temporary ChickenShopItem để bind (chỉ dùng cho display)
                    var tempItem = ScriptableObject.CreateInstance<ChickenShopItem>();
                    tempItem.displayName = cowItem.displayName;
                    tempItem.icon = cowItem.icon;
                    tempItem.price = cowItem.price;
                    tempItem.slotId = cowItem.slotId;

                    row.Bind(tempItem, () => onBuyCow?.Invoke(cowItem));
                    cowRows.Add(row);
                }
            }
        }

        // Build item rows (dùng cùng prefab nhưng bind với ItemData)
        if (shopItems != null)
        {
            foreach (var itemData in shopItems)
            {
                if (!itemData) continue;
                var go = Instantiate(rowPrefab, listParent);
                var row = go.GetComponent<ChickenShopRowUI>();
                if (row != null)
                {
                    // Tạo temporary ChickenShopItem để bind (chỉ dùng cho display)
                    var tempItem = ScriptableObject.CreateInstance<ChickenShopItem>();
                    tempItem.displayName = itemData.itemName;
                    tempItem.icon = itemData.icon;
                    tempItem.price = itemData.buyPrice;
                    tempItem.slotId = ""; // Không dùng cho items

                    row.Bind(tempItem, () => onBuyItem?.Invoke(itemData));
                    itemRows.Add(row);
                }
            }
        }

        Refresh();
    }

    public void Refresh()
    {
        // Refresh chicken rows
        foreach (var row in chickenRows)
        {
            bool owned = isOwnedChicken?.Invoke(row.Item) ?? false;
            bool afford = canAffordChicken?.Invoke(row.Item) ?? true;
            row.UpdateState(owned, afford);
        }

        // Refresh cow rows
        if (cowItems != null)
        {
            int cowIndex = 0;
            foreach (var row in cowRows)
            {
                if (cowIndex < cowItems.Count)
                {
                    var cowItem = cowItems[cowIndex];
                    bool owned = isOwnedCow?.Invoke(cowItem) ?? false;
                    bool afford = canAffordCow?.Invoke(cowItem) ?? true;
                    row.UpdateState(owned, afford);
                }
                cowIndex++;
            }
        }

        // Refresh item rows (không có owned state, chỉ check afford)
        foreach (var row in itemRows)
        {
            // Tìm ItemData tương ứng từ shopItems
            ItemData itemData = null;
            if (shopItems != null)
            {
                itemData = shopItems.Find(i => i != null && i.itemName == row.Item.displayName);
            }
            
            bool afford = itemData != null && (canAffordItem?.Invoke(itemData) ?? true);
            row.UpdateState(false, afford); // Items không có owned state
        }
    }

    public void Open()
    {
        if (panel) panel.SetActive(true);
        if (playerMovement) playerMovement.enabled = false;
        Refresh();
    }

    public void Close()
    {
        if (panel) panel.SetActive(false);
        if (playerMovement) playerMovement.enabled = true;
    }
}

