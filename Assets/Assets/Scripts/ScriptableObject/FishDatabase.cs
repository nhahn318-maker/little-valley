using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Fish Database", menuName = "Farm/Fish Database", order = 52)]
public class FishDatabase : ScriptableObject
{
    [Tooltip("Danh sách tất cả các loại cá có thể câu được")]
    public List<FishData> fishes = new List<FishData>();
    
    /// <summary>
    /// Random một cá dựa trên spawnRate của từng cá
    /// </summary>
    public FishData GetRandomFish()
    {
        if (fishes == null || fishes.Count == 0)
        {
            Debug.LogWarning("[FishDatabase] Không có cá nào trong database!");
            return null;
        }
        
        // Tính tổng spawnRate
        float totalSpawnRate = 0f;
        foreach (var fish in fishes)
        {
            if (fish != null)
            {
                totalSpawnRate += fish.spawnRate;
            }
        }
        
        if (totalSpawnRate <= 0f)
        {
            Debug.LogWarning("[FishDatabase] Tổng spawnRate = 0! Không thể random cá.");
            return fishes[0]; // Trả về cá đầu tiên làm fallback
        }
        
        // Random một giá trị từ 0 đến totalSpawnRate
        float randomValue = Random.Range(0f, totalSpawnRate);
        
        // Tìm cá tương ứng
        float currentSum = 0f;
        foreach (var fish in fishes)
        {
            if (fish != null)
            {
                currentSum += fish.spawnRate;
                if (randomValue <= currentSum)
                {
                    return fish;
                }
            }
        }
        
        // Fallback: trả về cá cuối cùng
        return fishes[fishes.Count - 1];
    }
    
    /// <summary>
    /// Lấy FishData theo tên
    /// </summary>
    public FishData GetFishByName(string fishName)
    {
        if (fishes == null || string.IsNullOrEmpty(fishName))
            return null;
            
        foreach (var fish in fishes)
        {
            if (fish != null && fish.itemName == fishName)
                return fish;
        }
        
        return null;
    }
}

