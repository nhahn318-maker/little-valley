using UnityEngine;

[CreateAssetMenu(menuName = "Shop/Chicken Item")]
public class ChickenShopItem : ScriptableObject
{
    [Tooltip("ID trùng với ChickenSlot trong scene")]
    public string slotId;

    [Tooltip("Tên hiển thị trong UI")]
    public string displayName;

    [Tooltip("Icon hiển thị trong danh sách")]
    public Sprite icon;

    [Tooltip("Giá mua (Gold)")]
    public int price = 50;
}


