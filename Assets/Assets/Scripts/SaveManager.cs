using System.Collections;
using UnityEngine;

/// <summary>
/// Quản lý việc lưu tất cả dữ liệu game lên Firebase khi nhấn nút Save
/// </summary>
public class SaveManager : MonoBehaviour
{
    public static SaveManager Instance { get; private set; }
    
    [Header("References")]
    [SerializeField] private TileMapManager tileMapManager;
    [SerializeField] private InventoryPersistence inventoryPersistence;
    [SerializeField] private WalletPersistence walletPersistence;
    [SerializeField] private BuildingPersistence buildingPersistence;
    [SerializeField] private DailyQuestManager questManager;
    
    [Header("Settings")]
    [Tooltip("Hiển thị thông báo khi save thành công")]
    [SerializeField] private bool showSaveNotification = true;
    
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        
        // Tự động tìm references nếu chưa được gán
        if (tileMapManager == null)
            tileMapManager = FindObjectOfType<TileMapManager>();
        
        if (inventoryPersistence == null)
            inventoryPersistence = FindObjectOfType<InventoryPersistence>();
        
        if (walletPersistence == null)
            walletPersistence = FindObjectOfType<WalletPersistence>();
        
        if (buildingPersistence == null)
            buildingPersistence = FindObjectOfType<BuildingPersistence>();
        
        if (questManager == null)
            questManager = FindObjectOfType<DailyQuestManager>();
    }
    
    /// <summary>
    /// Lưu tất cả dữ liệu lên Firebase
    /// </summary>
    public void SaveAll()
    {
        if (LoadDataManager.firebaseUser == null)
        {
            Debug.LogWarning("[SaveManager] Không thể lưu vì chưa đăng nhập Firebase!");
            return;
        }
        
        StartCoroutine(CoSaveAll());
    }
    
    private IEnumerator CoSaveAll()
    {
        Debug.Log("[SaveManager] Bắt đầu lưu tất cả dữ liệu lên Firebase...");
        
        // 1. Lưu TileMap
        if (tileMapManager != null)
        {
            tileMapManager.ForceSaveMapNow();
            Debug.Log("[SaveManager] ✓ Đã lưu TileMap");
        }
        else
        {
            Debug.LogWarning("[SaveManager] TileMapManager không tồn tại!");
        }
        
        yield return new WaitForSeconds(0.1f);
        
        // 2. Lưu Inventory
        if (inventoryPersistence != null)
        {
            inventoryPersistence.SaveNow();
            Debug.Log("[SaveManager] ✓ Đã lưu Inventory");
        }
        else
        {
            Debug.LogWarning("[SaveManager] InventoryPersistence không tồn tại!");
        }
        
        yield return new WaitForSeconds(0.1f);
        
        // 3. Lưu Wallet (Gold)
        if (walletPersistence != null)
        {
            walletPersistence.SaveGoldNow();
            Debug.Log("[SaveManager] ✓ Đã lưu Wallet");
        }
        else
        {
            Debug.LogWarning("[SaveManager] WalletPersistence không tồn tại!");
        }
        
        yield return new WaitForSeconds(0.1f);
        
        // 4. Lưu Buildings
        if (buildingPersistence != null)
        {
            // Lưu tất cả buildings
            var allBuildings = FindObjectsOfType<BuildingInstance>();
            int savedCount = 0;
            foreach (var building in allBuildings)
            {
                if (building != null)
                {
                    buildingPersistence.SaveBuilding(building);
                    savedCount++;
                }
            }
            Debug.Log($"[SaveManager] ✓ Đã lưu {savedCount} Buildings");
        }
        else
        {
            Debug.LogWarning("[SaveManager] BuildingPersistence không tồn tại!");
        }
        
        yield return new WaitForSeconds(0.1f);
        
        // 5. Lưu Quest System
        if (questManager != null)
        {
            questManager.SaveQuestsToFirebase();
            Debug.Log("[SaveManager] ✓ Đã lưu Quest System");
        }
        else
        {
            Debug.LogWarning("[SaveManager] DailyQuestManager không tồn tại!");
        }
        
        yield return new WaitForSeconds(0.2f);
        
        Debug.Log("[SaveManager] ✅ Đã lưu tất cả dữ liệu lên Firebase thành công!");
        
        if (showSaveNotification)
        {
            // Có thể thêm UI notification ở đây nếu cần
            Debug.Log("[SaveManager] 💾 Game đã được lưu!");
        }
    }
}

