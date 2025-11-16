using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(menuName = "Shop/Chicken Database")]
public class ChickenShopDatabase : ScriptableObject
{
    public List<ChickenShopItem> chickens = new List<ChickenShopItem>();
}

