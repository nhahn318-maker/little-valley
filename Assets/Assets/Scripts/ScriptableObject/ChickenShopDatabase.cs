using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(menuName = "Shop/Animal Database")]
public class AnimalShopDatabase : ScriptableObject
{
    [Header("Chickens (Unlock)")]
    [Tooltip("Danh sách gà có thể mua (unlock slots)")]
    public List<ChickenShopItem> chickens = new List<ChickenShopItem>();

    [Header("Cows (Unlock)")]
    [Tooltip("Danh sách bò có thể mua (unlock slots)")]
    public List<CowShopItem> cows = new List<CowShopItem>();

    [Header("Items (Buy to Inventory)")]
    [Tooltip("Danh sách items có thể mua vào inventory (như Grain, Can_Milk_Empty, thức ăn...)")]
    public List<ItemData> items = new List<ItemData>();
}

