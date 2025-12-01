using UnityEngine;

public enum ItemType { Tool, Seed, Crop, Fish }
public enum ToolType { None, Hoe, Watering_Can, Axe, Pickaxe, Sickle, Fishing_Rod }

[CreateAssetMenu(fileName = "Item Data", menuName = "Farm/Item Data", order = 50)]
public class ItemData : ScriptableObject {
    public string itemName = "Item Name";
    public Sprite icon;

    public ItemType itemType = ItemType.Tool;
    public ToolType toolType = ToolType.None;

    [Header("Shop Settings")]
    public int buyPrice = 10;   
    public int sellPrice = 5;   
}
