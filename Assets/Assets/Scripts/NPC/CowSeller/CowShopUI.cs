using UnityEngine;
using System;
using System.Collections.Generic;

public class CowShopUI : MonoBehaviour
{
    [SerializeField] private GameObject panel;
    [SerializeField] private Transform listParent;
    [SerializeField] private GameObject rowPrefab;
    [SerializeField] private PlayerMovement playerMovement;

    private readonly List<CowShopRowUI> cowRows = new List<CowShopRowUI>();
    private readonly List<CowShopRowUI> itemRows = new List<CowShopRowUI>();
    private Action<CowShopItem> onBuyCow;
    private Action<ItemData> onBuyItem;
    private Func<CowShopItem, bool> canAffordCow;
    private Func<ItemData, bool> canAffordItem;
    private Func<CowShopItem, bool> isOwned;
    private List<CowShopItem> cowItems;
    private List<ItemData> shopItems;

    public void Setup(List<CowShopItem> cows,
                      List<ItemData> items,
                      Action<CowShopItem> buyCowCallback,
                      Action<ItemData> buyItemCallback,
                      Func<CowShopItem, bool> ownedChecker,
                      Func<CowShopItem, bool> affordCowChecker,
                      Func<ItemData, bool> affordItemChecker)
    {
        cowItems = cows;
        shopItems = items;
        onBuyCow = buyCowCallback;
        onBuyItem = buyItemCallback;
        isOwned = ownedChecker;
        canAffordCow = affordCowChecker;
        canAffordItem = affordItemChecker;
        BuildList();
    }

    // Overload để tương thích với code cũ
    public void Setup(List<CowShopItem> items,
                      Action<CowShopItem> buyCallback,
                      Func<CowShopItem, bool> ownedChecker,
                      Func<CowShopItem, bool> affordChecker)
    {
        Setup(items, new List<ItemData>(), buyCallback, null, ownedChecker, affordChecker, null);
    }

    private void BuildList()
    {
        if (!listParent || !rowPrefab) return;

        // Xóa tất cả rows cũ
        foreach (Transform child in listParent)
            Destroy(child.gameObject);
        cowRows.Clear();
        itemRows.Clear();

        // Build cow rows
        if (cowItems != null)
        {
            foreach (var item in cowItems)
            {
                if (!item) continue;
                var go = Instantiate(rowPrefab, listParent);
                var row = go.GetComponent<CowShopRowUI>();
                if (row != null)
                {
                    row.Bind(item, () => onBuyCow?.Invoke(item));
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
                var row = go.GetComponent<CowShopRowUI>();
                if (row != null)
                {
                    // Tạo temporary CowShopItem để bind (chỉ dùng cho display)
                    var tempItem = ScriptableObject.CreateInstance<CowShopItem>();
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
        // Refresh cow rows
        foreach (var row in cowRows)
        {
            bool owned = isOwned?.Invoke(row.Item) ?? false;
            bool afford = canAffordCow?.Invoke(row.Item) ?? true;
            row.UpdateState(owned, afford);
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

