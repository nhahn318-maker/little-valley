using UnityEngine;

[CreateAssetMenu(fileName = "Fish Data", menuName = "Farm/Fish Data", order = 51)]
public class FishData : ScriptableObject
{
    [Header("Basic Info")]
    public string itemName = "Fish Name";
    public Sprite icon;
    
    [Header("Fishing Settings")]
    [Tooltip("Tỷ lệ xuất hiện khi câu cá (0-100). Số càng cao càng dễ bắt")]
    [Range(0f, 100f)]
    public float spawnRate = 50f;
    
    [Header("Shop Settings")]
    public int sellPrice = 10;
    
    [Header("Optional")]
    [Tooltip("Mô tả về loại cá này")]
    public string description = "";
    
    [Header("Item Data Reference")]
    [Tooltip("ItemData tương ứng với fish này (phải có itemType = Fish và itemName trùng với fish này)")]
    public ItemData itemData;
}

