// SeedRowUI.cs
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;


public class ShopRowUI : MonoBehaviour {
    public Image itemImage;
    public TMP_Text itemName;
    public TMP_Text itemPrice;

    [SerializeField] private string buyPrefix = "Giá mua: ";
    [SerializeField] private string sellPrefix = "Giá bán: ";
    [SerializeField] private string currencySuffix = "G";

    // Row dùng chung cho cả Buy/Sell
    public void Setup(ShopMode mode, string name, int price, Sprite icon, Action onClick)
    {
        if (itemImage) itemImage.sprite = icon;
        if (itemName) itemName.text = name;

        string prefix = (mode == ShopMode.Buy) ? buyPrefix : sellPrefix;
        if (itemPrice) itemPrice.text = $"{prefix}{price}{currencySuffix}";

        var btn = GetComponent<Button>();
        if (btn)
        {
            btn.onClick.RemoveAllListeners();
            btn.onClick.AddListener(() => onClick?.Invoke());
        }
    }
}
