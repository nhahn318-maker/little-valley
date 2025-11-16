using UnityEngine;
using System;
using System.Collections.Generic;

public class ChickenShopUI : MonoBehaviour
{
    [SerializeField] private GameObject panel;
    [SerializeField] private Transform listParent;
    [SerializeField] private GameObject rowPrefab;
    [SerializeField] private PlayerMovement playerMovement;

    private readonly List<ChickenShopRowUI> rows = new List<ChickenShopRowUI>();
    private Action<ChickenShopItem> onBuy;
    private Func<ChickenShopItem, bool> canAfford;
    private Func<ChickenShopItem, bool> isOwned;
    private List<ChickenShopItem> sourceItems;

    public void Setup(List<ChickenShopItem> items,
                      Action<ChickenShopItem> buyCallback,
                      Func<ChickenShopItem, bool> ownedChecker,
                      Func<ChickenShopItem, bool> affordChecker)
    {
        sourceItems = items;
        onBuy = buyCallback;
        isOwned = ownedChecker;
        canAfford = affordChecker;
        BuildList();
    }

    private void BuildList()
    {
        if (!listParent || !rowPrefab || sourceItems == null) return;
        foreach (Transform child in listParent)
            Destroy(child.gameObject);
        rows.Clear();

        foreach (var item in sourceItems)
        {
            if (!item) continue;
            var go = Instantiate(rowPrefab, listParent);
            var row = go.GetComponent<ChickenShopRowUI>();
            row.Bind(item, () => onBuy?.Invoke(item));
            rows.Add(row);
        }
        Refresh();
    }

    public void Refresh()
    {
        foreach (var row in rows)
        {
            bool owned = isOwned?.Invoke(row.Item) ?? false;
            bool afford = canAfford?.Invoke(row.Item) ?? true;
            row.UpdateState(owned, afford);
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

