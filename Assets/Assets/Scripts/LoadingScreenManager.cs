using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LoadingScreenManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform playerTransform;
    [SerializeField] private Animator playerAnimator;
    [SerializeField] private Image progressBarFill;
    [SerializeField] private RectTransform progressBarContainer;
    
    [Header("Path Settings")]
    [Tooltip("Vị trí X bắt đầu của con đường (bên trái màn hình). Lưu ý: Nếu player trong Canvas, dùng giá trị theo camera space (ví dụ: -8 đến 8)")]
    [SerializeField] private float pathStartX = -8f;
    [Tooltip("Vị trí X kết thúc của con đường (bên phải màn hình). Lưu ý: Nếu player trong Canvas, dùng giá trị theo camera space (ví dụ: -8 đến 8)")]
    [SerializeField] private float pathEndX = 8f;
    [Tooltip("Vị trí Y của con đường (chiều cao). Lưu ý: Nếu player trong Canvas, dùng giá trị theo camera space")]
    [SerializeField] private float pathY = -2f;
    [Tooltip("Player có nằm trong Canvas không? (Nếu có, script sẽ tự động convert vị trí)")]
    [SerializeField] private bool playerInCanvas = true;
    
    [Header("Loading Settings")]
    [Tooltip("Thời gian loading tối thiểu (giây)")]
    [SerializeField] private float minLoadingTime = 2f;
    [Tooltip("Thời gian timeout tối đa khi chờ Firebase (giây). Nếu quá thời gian này sẽ bỏ qua và tiếp tục")]
    [SerializeField] private float firebaseTimeout = 10f;
    [Tooltip("Tên scene tiếp theo sau khi loading xong")]
    [SerializeField] private string nextSceneName = "MainMenu";
    
    [Header("Animation Settings")]
    [Tooltip("Dùng controller đơn giản (chỉ có 1 state Run) hay controller phức tạp (như PlayerAnimator)")]
    [SerializeField] private bool useSimpleController = false;
    [Tooltip("Tên state animation để play (chỉ dùng khi Use Simple Controller = true, ví dụ: 'Run')")]
    [SerializeField] private string runStateName = "Run";
    
    [Header("UI Text (Optional)")]
    [SerializeField] private TMPro.TextMeshProUGUI loadingText;
    
    private float loadingProgress = 0f;
    private bool isLoadingComplete = false;
    
    private void Start()
    {
        // Validate references
        if (playerTransform == null)
        {
            Debug.LogError("[LoadingScreenManager] Player Transform is not assigned!");
        }
        
        if (progressBarFill == null)
        {
            Debug.LogWarning("[LoadingScreenManager] Progress Bar Fill is not assigned!");
        }
        
        if (progressBarContainer == null)
        {
            Debug.LogWarning("[LoadingScreenManager] Progress Bar Container is not assigned!");
        }
        
        InitializePlayer();
        InitializeProgressBar();
        StartCoroutine(LoadGameData());
    }
    
    private void InitializePlayer()
    {
        if (playerTransform == null) return;
        
        // Đặt player ở vị trí bắt đầu
        Vector3 startPos = new Vector3(pathStartX, pathY, 0f);
        playerTransform.position = startPos;
        
        // Đảm bảo player quay mặt sang phải
        Vector3 scale = playerTransform.localScale;
        if (scale.x < 0) scale.x *= -1;
        playerTransform.localScale = scale;
        
        // Bắt đầu animation walk/run
        if (playerAnimator != null)
        {
            if (useSimpleController)
            {
                // Controller đơn giản: chỉ cần play state
                if (!string.IsNullOrEmpty(runStateName))
                {
                    playerAnimator.Play(runStateName);
                }
            }
            else
            {
                // Controller phức tạp: set parameters để player chạy sang phải
                playerAnimator.SetFloat("MoveX", 1f);
                playerAnimator.SetFloat("MoveY", 0f);
                playerAnimator.SetFloat("MoveMagnitude", 1f);
            }
        }
    }
    
    private void InitializeProgressBar()
    {
        if (progressBarFill == null) return;
        
        // Reset progress bar về 0
        if (progressBarFill.type == Image.Type.Filled)
        {
            progressBarFill.fillAmount = 0f;
        }
        else
        {
            RectTransform fillRect = progressBarFill.rectTransform;
            fillRect.sizeDelta = new Vector2(0f, fillRect.sizeDelta.y);
        }
    }
    
    private void Update()
    {
        if (!isLoadingComplete)
        {
            UpdatePlayerPosition();
            UpdateProgressBar();
        }
    }
    
    private void UpdatePlayerPosition()
    {
        if (playerTransform == null) return;
        
        // Tính vị trí X dựa trên progress (0 = start, 1 = end)
        float currentX = Mathf.Lerp(pathStartX, pathEndX, loadingProgress);
        Vector3 newPos = new Vector3(currentX, pathY, 0f);
        playerTransform.position = newPos;
    }
    
    private void UpdateProgressBar()
    {
        if (progressBarFill == null || progressBarContainer == null) return;
        
        // Cập nhật progress bar fill
        if (progressBarFill.type == Image.Type.Filled)
        {
            // Dùng fillAmount nếu Image Type = Filled
            progressBarFill.fillAmount = loadingProgress;
        }
        else
        {
            // Tính width dựa trên progress
            float containerWidth = progressBarContainer.rect.width;
            float fillWidth = containerWidth * loadingProgress;
            
            RectTransform fillRect = progressBarFill.rectTransform;
            fillRect.sizeDelta = new Vector2(fillWidth, fillRect.sizeDelta.y);
        }
        
        // Update text nếu có
        if (loadingText != null)
        {
            int percent = Mathf.RoundToInt(loadingProgress * 100f);
            loadingText.text = $"Loading... {percent}%";
        }
    }
    
    private IEnumerator LoadGameData()
    {
        float elapsed = 0f;
        loadingProgress = 0f;
        bool firebaseLoaded = false;
        
        // Chờ LoadDataManager load dữ liệu từ Firebase (với timeout)
        float waitTime = 0f;
        while (LoadDataManager.firebaseUser == null && waitTime < firebaseTimeout)
        {
            waitTime += Time.deltaTime;
            yield return null;
        }
        
        if (LoadDataManager.firebaseUser != null)
        {
            firebaseLoaded = true;
            yield return new WaitForSeconds(0.5f); // Chờ thêm một chút để đảm bảo data đã load
        }
        else
        {
            Debug.LogWarning("[LoadingScreenManager] Firebase timeout, tiếp tục loading mà không có user data");
        }
        
        // Simulate loading progress
        while (elapsed < minLoadingTime)
        {
            elapsed += Time.deltaTime;
            
            // Tăng progress từ 0 đến 1
            loadingProgress = Mathf.Clamp01(elapsed / minLoadingTime);
            
            yield return null;
        }
        
        // Đảm bảo progress = 1 (100%)
        loadingProgress = 1f;
        isLoadingComplete = true;
        
        // Chờ player đến cuối đường (nếu cần)
        yield return new WaitForSeconds(0.3f);
        
        // Chuyển scene
        if (!string.IsNullOrEmpty(nextSceneName))
        {
            SceneManager.LoadScene(nextSceneName);
        }
        else
        {
            Debug.LogError("[LoadingScreenManager] Next scene name is empty!");
        }
    }
    
    /// <summary>
    /// Hàm để set next scene từ script khác (nếu cần)
    /// </summary>
    public void SetNextScene(string sceneName)
    {
        nextSceneName = sceneName;
    }
    
    /// <summary>
    /// Hàm để set loading progress thủ công (nếu cần)
    /// </summary>
    public void SetLoadingProgress(float progress)
    {
        loadingProgress = Mathf.Clamp01(progress);
    }
}

