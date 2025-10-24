using UnityEngine;

[CreateAssetMenu(fileName = "ShopDatabase", menuName = "Farm/Shop Database")]
public class ShopDatabase : ScriptableObject {
    public ItemData[] items;  // Kéo thả các ScriptableObject ItemData vào đây
}

