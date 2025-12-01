using UnityEngine;
using System.Collections.Generic;

public class FishManager : MonoBehaviour
{
    [Header("Fish Database")]
    [SerializeField, Tooltip("Fish Database ScriptableObject chứa danh sách tất cả các loại cá")]
    private FishDatabase fishDatabase;
    
    [Header("Item References")]
    [SerializeField, Tooltip("ItemManager để tìm ItemData (tự động tìm nếu không gán)")]
    private ItemManager itemManager;
    
    [SerializeField, Tooltip("Item Database fallback (từ InventoryPersistence hoặc PlayerFarmController)")]
    private List<ItemData> itemDatabase;
    
    private void Awake()
    {
        // Tự động tìm ItemManager nếu chưa được gán
        if (itemManager == null)
        {
            itemManager = FindObjectOfType<ItemManager>();
        }
        
        // Tự động tìm itemDatabase từ InventoryPersistence
        if (itemDatabase == null || itemDatabase.Count == 0)
        {
            var inventoryPersistence = FindObjectOfType<InventoryPersistence>();
            if (inventoryPersistence != null)
            {
                // Sử dụng reflection để lấy itemDatabase (vì nó là private)
                var field = typeof(InventoryPersistence).GetField("itemDatabase", 
                    System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                if (field != null)
                {
                    itemDatabase = field.GetValue(inventoryPersistence) as List<ItemData>;
                }
            }
        }
    }
    
    /// <summary>
    /// Random một cá dựa trên spawnRate và trả về ItemData để thêm vào inventory
    /// </summary>
    public ItemData GetRandomFishItemData()
    {
        if (fishDatabase == null)
        {
            Debug.LogWarning("[FishManager] FishDatabase chưa được gán!");
            return null;
        }
        
        FishData randomFish = fishDatabase.GetRandomFish();
        if (randomFish == null)
        {
            Debug.LogWarning("[FishManager] Không thể random cá!");
            return null;
        }
        
        // Tìm ItemData tương ứng
        ItemData itemData = FindItemDataForFish(randomFish);
        
        if (itemData != null)
        {
            Debug.Log($"[FishManager] Đã bắt được cá: {randomFish.itemName} (spawnRate: {randomFish.spawnRate}%)");
        }
        else
        {
            Debug.LogWarning($"[FishManager] Không tìm thấy ItemData cho cá '{randomFish.itemName}'. Hãy tạo ItemData với itemName='{randomFish.itemName}' và itemType=Fish.");
        }
        
        return itemData;
    }
    
    /// <summary>
    /// Tìm ItemData tương ứng với FishData
    /// </summary>
    private ItemData FindItemDataForFish(FishData fishData)
    {
        if (fishData == null)
            return null;
        
        // Ưu tiên: dùng itemData reference trong FishData
        if (fishData.itemData != null)
        {
            return fishData.itemData;
        }
        
        // Fallback 1: Tìm trong ItemManager
        if (itemManager != null)
        {
            var item = itemManager.GetItemByName(fishData.itemName);
            if (item != null && item.data != null && item.data.itemType == ItemType.Fish)
            {
                return item.data;
            }
        }
        
        // Fallback 2: Tìm trong itemDatabase
        if (itemDatabase != null)
        {
            foreach (var data in itemDatabase)
            {
                if (data != null && data.itemName == fishData.itemName && data.itemType == ItemType.Fish)
                {
                    return data;
                }
            }
        }
        
        return null;
    }
    
    /// <summary>
    /// Lấy FishData theo tên
    /// </summary>
    public FishData GetFishByName(string fishName)
    {
        if (fishDatabase == null)
            return null;
            
        return fishDatabase.GetFishByName(fishName);
    }
}

