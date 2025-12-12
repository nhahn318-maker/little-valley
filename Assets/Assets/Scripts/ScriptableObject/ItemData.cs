using UnityEngine;

public enum ItemType { Tool, Seed, Crop, Fish }
public enum ToolType { None, Hoe, Watering_Can, Axe, Pickaxe, Sickle, Fishing_Rod }

[CreateAssetMenu(fileName = "Item Data", menuName = "Farm/Item Data", order = 50)]
public class ItemData : ScriptableObject {
    [Tooltip("Tên item dùng cho logic (phải khớp chính xác, không nên đổi)")]
    public string itemName = "Item Name";
    
    [Tooltip("Tên hiển thị trong game (có thể đổi, nếu để trống sẽ dùng itemName)")]
    public string displayName = "";
    
    public Sprite icon;

    public ItemType itemType = ItemType.Tool;
    public ToolType toolType = ToolType.None;

    [Header("Shop Settings")]
    public int buyPrice = 10;   
    public int sellPrice = 5;
    
    /// <summary>
    /// Lấy tên hiển thị (dùng displayName nếu có, nếu không dùng itemName)
    /// </summary>
    public string GetDisplayName()
    {
        return string.IsNullOrEmpty(displayName) ? itemName : displayName;
    }
}
