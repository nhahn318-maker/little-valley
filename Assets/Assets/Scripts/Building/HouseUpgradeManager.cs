using System.Collections;
using UnityEngine;
using Firebase.Database;

/// <summary>
/// Quản lý việc upgrade nhà - active/inactive các GameObject nhà theo level
/// </summary>
public class HouseUpgradeManager : MonoBehaviour
{
    public static HouseUpgradeManager Instance { get; private set; }
    
    [Header("References")]
    [SerializeField] private Wallet playerWallet;
    [SerializeField] private FirebaseDatabaseManager databaseManager;
    [SerializeField] private LocationManager locationManager;
    [SerializeField] private Player player; // Cần để check inventory
    
    [Header("House Levels")]
    [Tooltip("Nhà level 1 (ngoài và trong) - sẽ inactive khi upgrade")]
    [SerializeField] private GameObject playerHome;
    [SerializeField] private GameObject homeInside;
    
    [Tooltip("Nhà level 2 (upgrade) - sẽ active khi upgrade lên level 2")]
    [SerializeField] private GameObject upgradeHome;
    [SerializeField] private GameObject upgradeHomeInside;
    
    [Header("Upgrade Requirements")]
    [Tooltip("Chi phí upgrade lên level 2 (Gold)")]
    [SerializeField] private int upgradeCostGold = 100;
    [Tooltip("Số lượng SmallRock cần")]
    [SerializeField] private int requiredStone = 1;
    [Tooltip("Số lượng Wood cần")]
    [SerializeField] private int requiredWood = 1;
    
    // Current level (1 = PlayerHome, 2 = UpgradeHome)
    private int currentLevel = 1;
    private const string SAVE_KEY = "houseLevel";
    
    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        
        // Auto find references
        if (!playerWallet) playerWallet = FindObjectOfType<Wallet>();
        if (!databaseManager) databaseManager = FindObjectOfType<FirebaseDatabaseManager>();
        if (!locationManager) locationManager = FindObjectOfType<LocationManager>();
        if (!player) player = FindObjectOfType<Player>();
    }
    
    IEnumerator Start()
    {
        // Chờ Firebase ready
        yield return new WaitUntil(() => LoadDataManager.firebaseUser != null);
        
        // Load house level từ Firebase
        yield return LoadHouseLevelFromFirebase();
        
        // Apply level hiện tại
        ApplyCurrentLevel();
        
        // Update LocationManager nếu cần
        UpdateLocationManager();
    }
    
    /// <summary>
    /// Lấy level hiện tại
    /// </summary>
    public int GetCurrentLevel()
    {
        return currentLevel;
    }
    
    /// <summary>
    /// Kiểm tra có thể upgrade không
    /// </summary>
    public bool CanUpgrade()
    {
        Debug.Log($"[HouseUpgradeManager] === Bắt đầu check điều kiện upgrade ===");
        Debug.Log($"[HouseUpgradeManager] Current Level: {currentLevel}");
        
        if (currentLevel >= 2)
        {
            Debug.LogWarning("[HouseUpgradeManager] ❌ Đã đạt level tối đa!");
            return false;
        }
        
        if (playerWallet == null)
        {
            Debug.LogWarning("[HouseUpgradeManager] ❌ Wallet reference missing!");
            return false;
        }
        
        int currentGold = playerWallet.Gold;
        Debug.Log($"[HouseUpgradeManager] Gold: {currentGold} / {upgradeCostGold}");
        if (!playerWallet.CanAfford(upgradeCostGold))
        {
            Debug.LogWarning($"[HouseUpgradeManager] ❌ Không đủ vàng! Cần {upgradeCostGold} Gold, hiện có {currentGold}");
            return false;
        }
        
        if (player == null)
        {
            Debug.LogWarning("[HouseUpgradeManager] ❌ Player reference missing!");
            return false;
        }
        
        if (player.inventory == null)
        {
            Debug.LogWarning("[HouseUpgradeManager] ❌ Inventory reference missing!");
            return false;
        }
        
        // Check SmallRock
        int stoneCount = CountItemInInventory("SmallRock");
        Debug.Log($"[HouseUpgradeManager] SmallRock: {stoneCount} / {requiredStone}");
        if (stoneCount < requiredStone)
        {
            Debug.LogWarning($"[HouseUpgradeManager] ❌ Không đủ đá! Cần {requiredStone} SmallRock, hiện có {stoneCount}");
            return false;
        }
        
        // Check Wood
        int woodCount = CountItemInInventory("Wood");
        Debug.Log($"[HouseUpgradeManager] Wood: {woodCount} / {requiredWood}");
        if (woodCount < requiredWood)
        {
            Debug.LogWarning($"[HouseUpgradeManager] ❌ Không đủ gỗ! Cần {requiredWood} Wood, hiện có {woodCount}");
            return false;
        }
        
        Debug.Log("[HouseUpgradeManager] ✅ Tất cả điều kiện đều đạt!");
        return true;
    }
    
    /// <summary>
    /// Đếm số lượng item trong inventory
    /// </summary>
    private int CountItemInInventory(string itemName)
    {
        if (player?.inventory?.slots == null)
        {
            Debug.LogWarning($"[HouseUpgradeManager] Player hoặc inventory slots null khi đếm {itemName}");
            return 0;
        }
        
        int total = 0;
        Debug.Log($"[HouseUpgradeManager] Đang đếm {itemName} trong {player.inventory.slots.Count} slots...");
        
        foreach (var slot in player.inventory.slots)
        {
            if (slot.itemName == itemName)
            {
                total += slot.count;
                Debug.Log($"[HouseUpgradeManager] Tìm thấy {slot.count} {itemName} trong slot");
            }
        }
        
        // Debug: In tất cả items trong inventory để kiểm tra
        if (total == 0)
        {
            Debug.LogWarning($"[HouseUpgradeManager] Không tìm thấy {itemName} trong inventory. Danh sách items hiện có:");
            foreach (var slot in player.inventory.slots)
            {
                if (!string.IsNullOrEmpty(slot.itemName))
                {
                    Debug.Log($"[HouseUpgradeManager]   - {slot.itemName}: {slot.count}");
                }
            }
        }
        
        return total;
    }
    
    /// <summary>
    /// Xóa items khỏi inventory
    /// </summary>
    private bool RemoveItemsFromInventory(string itemName, int count)
    {
        if (player?.inventory?.slots == null) return false;
        
        int remaining = count;
        for (int i = 0; i < player.inventory.slots.Count && remaining > 0; i++)
        {
            var slot = player.inventory.slots[i];
            if (slot.itemName == itemName && slot.count > 0)
            {
                int toRemove = Mathf.Min(remaining, slot.count);
                for (int j = 0; j < toRemove; j++)
                {
                    slot.RemoveItem();
                }
                player.inventory.slots[i] = slot;
                remaining -= toRemove;
            }
        }
        
        if (remaining > 0)
        {
            Debug.LogWarning($"[HouseUpgradeManager] Không thể xóa đủ {count} {itemName}, chỉ xóa được {count - remaining}");
            return false;
        }
        
        player.inventory.OnChanged?.Invoke();
        return true;
    }
    
    /// <summary>
    /// Upgrade house
    /// </summary>
    public bool UpgradeHouse()
    {
        if (!CanUpgrade())
        {
            Debug.LogWarning("[HouseUpgradeManager] Không thể upgrade house!");
            return false;
        }
        
        // Trừ vàng
        if (playerWallet != null)
        {
            if (!playerWallet.Spend(upgradeCostGold))
            {
                Debug.LogWarning("[HouseUpgradeManager] Không thể trừ vàng!");
                return false;
            }
        }
        
        // Trừ SmallRock
        if (!RemoveItemsFromInventory("SmallRock", requiredStone))
        {
            Debug.LogWarning("[HouseUpgradeManager] Không thể trừ SmallRock!");
            return false;
        }
        
        // Trừ Wood
        if (!RemoveItemsFromInventory("Wood", requiredWood))
        {
            Debug.LogWarning("[HouseUpgradeManager] Không thể trừ Wood!");
            return false;
        }
        
        // Nâng level
        currentLevel = 2;
        
        // Apply level mới
        ApplyCurrentLevel();
        
        // Update LocationManager
        UpdateLocationManager();
        
        // Lưu vào Firebase
        SaveHouseLevelToFirebase();
        
        Debug.Log("[HouseUpgradeManager] ✅ Đã upgrade house lên level 2!");
        return true;
    }
    
    /// <summary>
    /// Apply level hiện tại - active/inactive các nhà tương ứng
    /// </summary>
    private void ApplyCurrentLevel()
    {
        if (currentLevel == 1)
        {
            // Level 1: Active PlayerHome, HomeInside
            if (playerHome != null) playerHome.SetActive(true);
            if (homeInside != null) homeInside.SetActive(true);
            
            // Inactive UpgradeHome
            if (upgradeHome != null) upgradeHome.SetActive(false);
            if (upgradeHomeInside != null) upgradeHomeInside.SetActive(false);
            
            Debug.Log("[HouseUpgradeManager] Applied level 1: PlayerHome active");
        }
        else if (currentLevel == 2)
        {
            // Level 2: Inactive PlayerHome, HomeInside
            if (playerHome != null) playerHome.SetActive(false);
            if (homeInside != null) homeInside.SetActive(false);
            
            // Active UpgradeHome
            if (upgradeHome != null) upgradeHome.SetActive(true);
            if (upgradeHomeInside != null) upgradeHomeInside.SetActive(true);
            
            Debug.Log("[HouseUpgradeManager] Applied level 2: UpgradeHome active");
        }
    }
    
    /// <summary>
    /// Update LocationManager với location mới sau khi upgrade
    /// </summary>
    private void UpdateLocationManager()
    {
        if (locationManager == null) return;
        
        // Tìm location trong LocationManager và update root
        for (int i = 0; i < locationManager.locations.Length; i++)
        {
            var loc = locationManager.locations[i];
            
            // Update Home_Inside location
            if (loc.id == "Home_Inside" || loc.id == "home_inside")
            {
                // Thay đổi root dựa trên level
                if (currentLevel == 1 && homeInside != null)
                {
                    loc.root = homeInside;
                }
                else if (currentLevel == 2 && upgradeHomeInside != null)
                {
                    loc.root = upgradeHomeInside;
                }
                
                Debug.Log($"[HouseUpgradeManager] Updated LocationManager: {loc.id} -> {loc.root?.name}");
            }
            
            // Nếu có location cho nhà ngoài (tùy chọn)
            if (loc.id == "Home" || loc.id == "home")
            {
                if (currentLevel == 1 && playerHome != null)
                {
                    loc.root = playerHome;
                }
                else if (currentLevel == 2 && upgradeHome != null)
                {
                    loc.root = upgradeHome;
                }
            }
        }
    }
    
    /// <summary>
    /// Lưu house level vào Firebase
    /// </summary>
    private void SaveHouseLevelToFirebase()
    {
        if (databaseManager == null || LoadDataManager.firebaseUser == null) return;
        
        var uid = LoadDataManager.firebaseUser.UserId;
        if (string.IsNullOrEmpty(uid)) return;
        
        databaseManager.WriteObject($"Users/{uid}/houseLevel", currentLevel);
        Debug.Log($"[HouseUpgradeManager] Saved house level {currentLevel} to Firebase");
    }
    
    /// <summary>
    /// Load house level từ Firebase
    /// </summary>
    private IEnumerator LoadHouseLevelFromFirebase()
    {
        var uid = LoadDataManager.firebaseUser?.UserId;
        if (string.IsNullOrEmpty(uid))
        {
            Debug.LogWarning("[HouseUpgradeManager] Cannot load house level: UID is null");
            currentLevel = 1;
            yield break;
        }
        
        var task = FirebaseDatabase.DefaultInstance.RootReference
            .Child("Users").Child(uid).Child("houseLevel")
            .GetValueAsync();
        
        yield return new WaitUntil(() => task.IsCompleted);
        
        if (task.Exception != null)
        {
            Debug.LogError("[HouseUpgradeManager] Load house level failed: " + task.Exception);
            currentLevel = 1;
            yield break;
        }
        
        var snap = task.Result;
        if (snap != null && snap.Exists)
        {
            int loadedLevel = 1;
            if (int.TryParse(snap.Value?.ToString(), out loadedLevel))
            {
                currentLevel = loadedLevel;
                Debug.Log($"[HouseUpgradeManager] Loaded house level {currentLevel} from Firebase");
            }
            else
            {
                currentLevel = 1;
            }
        }
        else
        {
            currentLevel = 1;
            Debug.Log("[HouseUpgradeManager] No house level found, using default level 1");
        }
    }
}

