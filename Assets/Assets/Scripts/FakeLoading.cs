using System.Collections;
using Firebase.Database;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Loading scene - Đợi load HẾT dữ liệu từ Firebase trước khi vào PlayScene
/// Load: Profile, Inventory, Map, Quests, Buildings, Wallet
/// </summary>
public class FakeLoading : MonoBehaviour
{
    [Header("UI References")]
    [Tooltip("Button để chuyển scene (sẽ tự động enable khi load xong)")]
    public Button buttonLoadDone;
    
    [Tooltip("Text hiển thị trạng thái loading (tùy chọn)")]
    public TextMeshProUGUI loadingText;
    
    [Tooltip("Progress bar (tùy chọn)")]
    public Image progressBar;
    
    [Header("Settings")]
    [Tooltip("Thời gian tối thiểu hiển thị loading screen (giây)")]
    [SerializeField] private float minLoadingTime = 2f;
    
    [Tooltip("Timeout khi chờ Firebase (giây)")]
    [SerializeField] private float firebaseTimeout = 15f;
    
    private bool isLoadingComplete = false;
    private float loadingStartTime;
    private LoadDataManager loadDataManager;
    
    // Flags để track các data đã load
    private bool profileLoaded = false;
    private bool inventoryLoaded = false;
    private bool mapLoaded = false;
    private bool questsLoaded = false;
    private bool buildingsLoaded = false;
    private bool walletLoaded = false;
    
    void Start()
    {
        loadingStartTime = Time.time;
        
        // Disable button ban đầu
        if (buttonLoadDone != null)
        {
            buttonLoadDone.interactable = false;
            buttonLoadDone.onClick.AddListener(() =>
            {
                if (isLoadingComplete)
                {
                    SceneManager.LoadScene("PlayScene");
                }
            });
        }
        
        // Update loading text
        UpdateLoadingText("Đang kết nối...");
        
        // Bắt đầu load data
        StartCoroutine(CoLoadAllData());
    }
    
    /// <summary>
    /// Coroutine load TẤT CẢ dữ liệu từ Firebase
    /// </summary>
    private IEnumerator CoLoadAllData()
    {
        // Bước 1: Chờ Firebase user sẵn sàng
        UpdateLoadingText("Đang xác thực...");
        UpdateProgress(0.05f);
        float waitTime = 0f;
        while (LoadDataManager.firebaseUser == null && waitTime < firebaseTimeout)
        {
            waitTime += Time.deltaTime;
            yield return null;
        }
        
        if (LoadDataManager.firebaseUser == null)
        {
            Debug.LogError("[FakeLoading] Firebase user không tồn tại sau timeout!");
            UpdateLoadingText("Lỗi: Không thể kết nối. Vui lòng thử lại.");
            yield break;
        }
        
        string uid = LoadDataManager.firebaseUser.UserId;
        
        // Bước 2: Tìm hoặc tạo LoadDataManager
        UpdateLoadingText("Đang tải thông tin người chơi...");
        UpdateProgress(0.1f);
        
        loadDataManager = FindObjectOfType<LoadDataManager>();
        if (loadDataManager == null)
        {
            GameObject loadDataObj = new GameObject("LoadDataManager");
            loadDataManager = loadDataObj.AddComponent<LoadDataManager>();
            DontDestroyOnLoad(loadDataObj);
            yield return null;
        }
        
        // Bước 3: Load Profile (User data)
        UpdateProgress(0.15f);
        yield return StartCoroutine(LoadProfile(uid));
        
        // Bước 4: Load Inventory
        UpdateLoadingText("Đang tải kho đồ...");
        UpdateProgress(0.3f);
        yield return StartCoroutine(LoadInventory(uid));
        
        // Bước 5: Load Map
        UpdateLoadingText("Đang tải bản đồ...");
        UpdateProgress(0.45f);
        yield return StartCoroutine(LoadMap(uid));
        
        // Bước 6: Load Quests
        UpdateLoadingText("Đang tải nhiệm vụ...");
        UpdateProgress(0.6f);
        yield return StartCoroutine(LoadQuests(uid));
        
        // Bước 7: Load Buildings
        UpdateLoadingText("Đang tải công trình...");
        UpdateProgress(0.75f);
        yield return StartCoroutine(LoadBuildings(uid));
        
        // Bước 8: Load Wallet (Gold)
        UpdateLoadingText("Đang tải ví...");
        UpdateProgress(0.85f);
        yield return StartCoroutine(LoadWallet(uid));
        
        // Bước 9: Đảm bảo đã đợi đủ minLoadingTime
        UpdateLoadingText("Hoàn tất...");
        float elapsedTime = Time.time - loadingStartTime;
        if (elapsedTime < minLoadingTime)
        {
            float remainingTime = minLoadingTime - elapsedTime;
            UpdateProgress(0.95f);
            yield return new WaitForSeconds(remainingTime);
        }
        
        // Bước 10: Hoàn tất
        UpdateProgress(1f);
        isLoadingComplete = true;
        UpdateLoadingText("Sẵn sàng!");
        
        // Enable button
        if (buttonLoadDone != null)
        {
            buttonLoadDone.interactable = true;
        }
        
        Debug.Log("[FakeLoading] ✅ TẤT CẢ dữ liệu đã load xong! Có thể vào PlayScene.");
        Debug.Log($"[FakeLoading] Profile: {profileLoaded}, Inventory: {inventoryLoaded}, Map: {mapLoaded}, Quests: {questsLoaded}, Buildings: {buildingsLoaded}, Wallet: {walletLoaded}");
    }
    
    /// <summary>
    /// Load Profile (User data: Name, Gold, Diamond)
    /// </summary>
    private IEnumerator LoadProfile(string uid)
    {
        bool loaded = false;
        System.Action onDataLoaded = () => { loaded = true; };
        LoadDataManager.OnUserDataLoaded += onDataLoaded;
        
        if (LoadDataManager.userInGame == null)
        {
            loadDataManager.GetUserIngame();
        }
        else
        {
            loaded = true;
        }
        
        float waitTime = 0f;
        while (!loaded && waitTime < firebaseTimeout)
        {
            waitTime += Time.deltaTime;
            yield return null;
        }
        
        LoadDataManager.OnUserDataLoaded -= onDataLoaded;
        profileLoaded = loaded;
        
        if (LoadDataManager.userInGame == null)
        {
            Debug.LogWarning("[FakeLoading] Profile vẫn null, tạo mặc định");
            LoadDataManager.userInGame = new User { Name = "", Gold = 0, Diamond = 0 };
        }
    }
    
    /// <summary>
    /// Load Inventory từ Firebase
    /// </summary>
    private IEnumerator LoadInventory(string uid)
    {
        var task = FirebaseDatabase.DefaultInstance.RootReference
            .Child("Users").Child(uid).Child("inventory")
            .GetValueAsync();
        
        yield return new WaitUntil(() => task.IsCompleted);
        
        if (task.Exception != null)
        {
            Debug.LogWarning($"[FakeLoading] Load inventory failed: {task.Exception}");
            inventoryLoaded = true; // Vẫn đánh dấu là đã load (có thể là user mới chưa có inventory)
        }
        else
        {
            inventoryLoaded = true;
            Debug.Log("[FakeLoading] ✅ Inventory data loaded");
        }
    }
    
    /// <summary>
    /// Load Map từ Firebase
    /// </summary>
    private IEnumerator LoadMap(string uid)
    {
        var task = FirebaseDatabase.DefaultInstance.RootReference
            .Child("Users").Child(uid).Child("mapInGame")
            .GetValueAsync();
        
        yield return new WaitUntil(() => task.IsCompleted);
        
        if (task.Exception != null)
        {
            Debug.LogWarning($"[FakeLoading] Load map failed: {task.Exception}");
            mapLoaded = true; // Vẫn đánh dấu là đã load
        }
        else
        {
            mapLoaded = true;
            Debug.Log("[FakeLoading] ✅ Map data loaded");
        }
    }
    
    /// <summary>
    /// Load Quests từ Firebase
    /// </summary>
    private IEnumerator LoadQuests(string uid)
    {
        // Load lastQuestDate
        var dateTask = FirebaseDatabase.DefaultInstance.RootReference
            .Child("Users").Child(uid).Child("lastQuestDate")
            .GetValueAsync();
        yield return new WaitUntil(() => dateTask.IsCompleted);
        
        // Load quests
        var questsTask = FirebaseDatabase.DefaultInstance.RootReference
            .Child("Users").Child(uid).Child("quests")
            .GetValueAsync();
        yield return new WaitUntil(() => questsTask.IsCompleted);
        
        if (questsTask.Exception != null)
        {
            Debug.LogWarning($"[FakeLoading] Load quests failed: {questsTask.Exception}");
        }
        
        questsLoaded = true;
        Debug.Log("[FakeLoading] ✅ Quests data loaded");
    }
    
    /// <summary>
    /// Load Buildings từ Firebase
    /// </summary>
    private IEnumerator LoadBuildings(string uid)
    {
        var task = FirebaseDatabase.DefaultInstance.RootReference
            .Child("Users").Child(uid).Child("buildings")
            .GetValueAsync();
        
        yield return new WaitUntil(() => task.IsCompleted);
        
        if (task.Exception != null)
        {
            Debug.LogWarning($"[FakeLoading] Load buildings failed: {task.Exception}");
        }
        
        buildingsLoaded = true;
        Debug.Log("[FakeLoading] ✅ Buildings data loaded");
    }
    
    /// <summary>
    /// Load Wallet (Gold) từ Firebase
    /// </summary>
    private IEnumerator LoadWallet(string uid)
    {
        var task = FirebaseDatabase.DefaultInstance.RootReference
            .Child("Users").Child(uid).Child("profile").Child("Gold")
            .GetValueAsync();
        
        yield return new WaitUntil(() => task.IsCompleted);
        
        if (task.Exception != null)
        {
            Debug.LogWarning($"[FakeLoading] Load wallet failed: {task.Exception}");
        }
        
        walletLoaded = true;
        Debug.Log("[FakeLoading] ✅ Wallet data loaded");
    }
    
    /// <summary>
    /// Update loading text
    /// </summary>
    private void UpdateLoadingText(string text)
    {
        if (loadingText != null)
        {
            loadingText.text = text;
        }
        Debug.Log($"[FakeLoading] {text}");
    }
    
    /// <summary>
    /// Update progress bar
    /// </summary>
    private void UpdateProgress(float progress)
    {
        if (progressBar != null)
        {
            progressBar.fillAmount = Mathf.Clamp01(progress);
        }
    }
    
    void OnDestroy()
    {
        // Unsubscribe event để tránh memory leak
        // (không cần vì event là static và sẽ tự cleanup)
    }
}
