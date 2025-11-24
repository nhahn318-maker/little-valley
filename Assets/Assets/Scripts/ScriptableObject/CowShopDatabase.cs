using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(menuName = "Shop/Cow Database")]
public class CowShopDatabase : ScriptableObject
{
    [Header("Cows (Unlock)")]
    [Tooltip("Danh sách bò có thể mua (unlock slots)")]
    public List<CowShopItem> cows = new List<CowShopItem>();

    [Header("Items (Buy to Inventory)")]
    [Tooltip("Danh sách items có thể mua vào inventory (như Can_Milk_Empty, thức ăn...)")]
    public List<ItemData> items = new List<ItemData>();
}

