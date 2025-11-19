using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(menuName = "Shop/Chicken Database")]
public class ChickenShopDatabase : ScriptableObject
{
    [Header("Chickens (Unlock)")]
    [Tooltip("Danh sách gà có thể mua (unlock slots)")]
    public List<ChickenShopItem> chickens = new List<ChickenShopItem>();

    [Header("Items (Buy to Inventory)")]
    [Tooltip("Danh sách items có thể mua vào inventory (như Grain, thức ăn...)")]
    public List<ItemData> items = new List<ItemData>();
}

