using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ChickenShopRowUI : MonoBehaviour
{
    [SerializeField] private Image icon;
    [SerializeField] private TMP_Text nameText;
    [SerializeField] private TMP_Text priceText;
    [SerializeField] private TMP_Text ownedLabel;
    [SerializeField] private Button buyButton;

    private ChickenShopItem item;

    public ChickenShopItem Item => item;

    public void Bind(ChickenShopItem data, System.Action onBuy)
    {
        item = data;
        if (icon) icon.sprite = data.icon;
        if (nameText) nameText.text = data.displayName;
        if (priceText) priceText.text = data.price.ToString();

        if (buyButton)
        {
            buyButton.onClick.RemoveAllListeners();
            buyButton.onClick.AddListener(() => onBuy?.Invoke());
        }
    }

    public void UpdateState(bool owned, bool canAfford)
    {
        if (ownedLabel) ownedLabel.gameObject.SetActive(owned);
        if (buyButton)
        {
            buyButton.gameObject.SetActive(!owned);
            buyButton.interactable = canAfford;
        }

        if (priceText)
        {
            priceText.color = canAfford ? Color.white : Color.red;
        }
    }
}

