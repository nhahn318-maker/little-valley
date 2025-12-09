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
    [Tooltip("Vị trí X bắt đầu của con đường (bên trái màn hình). Giá trị này sẽ được dùng trực tiếp cho Transform position")]
    [SerializeField] private float pathStartX = -8f;
    [Tooltip("Vị trí X kết thúc của con đường (bên phải màn hình). Giá trị này sẽ được dùng trực tiếp cho Transform position")]
    [SerializeField] private float pathEndX = 8f;
    [Tooltip("Vị trí Y của con đường (chiều cao). Giá trị này sẽ được dùng trực tiếp cho Transform position")]
    [SerializeField] private float pathY = -2f;
    [Tooltip("Player có nằm trong Canvas không? (Nếu có, script sẽ dùng local position thay vì world position)")]
    [SerializeField] private bool playerInCanvas = true;
    [Tooltip("Z position (chỉ dùng khi Player In Canvas = true). Thường = 0 hoặc giá trị gần camera")]
    [SerializeField] private float zPosition = 0f;
    
    [Header("Loading Settings")]
    [Tooltip("Thời gian loading tối thiểu (giây). Giảm giá trị này để loading nhanh hơn")]
    [SerializeField] private float minLoadingTime = 2f;
    [Tooltip("Tốc độ nhân thêm cho cả player và progress bar. >1 = nhanh hơn, <1 = chậm hơn. Ví dụ: 1.5 = nhanh hơn 50%")]
    [SerializeField] private float loadingSpeedMultiplier = 1f;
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
        else
        {
            // Debug: Log player position và settings
            Canvas canvas = playerTransform.GetComponentInParent<Canvas>();
            if (canvas != null)
            {
                Debug.Log($"[LoadingScreenManager] Player in Canvas: {canvas.name}, Render Mode: {canvas.renderMode}, Plane Distance: {canvas.planeDistance}");
            }
            Debug.Log($"[LoadingScreenManager] Player In Canvas setting: {playerInCanvas}, Path Start X: {pathStartX}, Path End X: {pathEndX}, Path Y: {pathY}");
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
        Vector3 startPos = CalculatePosition(pathStartX, pathY);
        SetPlayerPosition(startPos);
        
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
        
        // Tính vị trí X dựa trên progress (đã được nhân với speed multiplier trong coroutine)
        float currentX = Mathf.Lerp(pathStartX, pathEndX, loadingProgress);
        Vector3 newPos = CalculatePosition(currentX, pathY);
        SetPlayerPosition(newPos);
    }
    
    /// <summary>
    /// Tính toán position từ path coordinates
    /// Nếu player trong Canvas, dùng local position
    /// Nếu không, dùng world position
    /// </summary>
    private Vector3 CalculatePosition(float x, float y)
    {
        return new Vector3(x, y, zPosition);
    }
    
    /// <summary>
    /// Set player position (local hoặc world tùy vào playerInCanvas)
    /// </summary>
    private void SetPlayerPosition(Vector3 pos)
    {
        if (playerTransform == null) return;
        
        if (playerInCanvas)
        {
            // Nếu player trong Canvas, dùng local position
            playerTransform.localPosition = pos;
        }
        else
        {
            // Nếu không trong Canvas, dùng world position
            playerTransform.position = pos;
        }
        
        // Debug log (có thể comment lại sau khi fix xong)
        if (Time.frameCount % 60 == 0) // Log mỗi 60 frames để không spam
        {
            if (playerInCanvas)
            {
                Debug.Log($"[LoadingScreenManager] Local Position: {playerTransform.localPosition}, World Position: {playerTransform.position}, Input: ({pos.x}, {pos.y}, {pos.z})");
            }
            else
            {
                Debug.Log($"[LoadingScreenManager] World Position: {playerTransform.position}, Input: ({pos.x}, {pos.y}, {pos.z})");
            }
        }
    }
    
    private void UpdateProgressBar()
    {
        if (progressBarFill == null || progressBarContainer == null) return;
        
        // Tính progress dựa trên vị trí thực tế của player để đồng bộ hoàn toàn
        float currentProgress = CalculateProgressFromPlayerPosition();
        
        // Cập nhật progress bar fill
        if (progressBarFill.type == Image.Type.Filled)
        {
            // Dùng fillAmount nếu Image Type = Filled
            progressBarFill.fillAmount = currentProgress;
        }
        else
        {
            // Tính width dựa trên progress
            float containerWidth = progressBarContainer.rect.width;
            float fillWidth = containerWidth * currentProgress;
            
            RectTransform fillRect = progressBarFill.rectTransform;
            fillRect.sizeDelta = new Vector2(fillWidth, fillRect.sizeDelta.y);
        }
        
        // Update text nếu có
        if (loadingText != null)
        {
            int percent = Mathf.RoundToInt(currentProgress * 100f);
            loadingText.text = $"Loading... {percent}%";
        }
    }
    
    /// <summary>
    /// Tính progress (0-1) dựa trên vị trí thực tế của player
    /// Đảm bảo progress bar đồng bộ với vị trí player
    /// </summary>
    private float CalculateProgressFromPlayerPosition()
    {
        if (playerTransform == null)
        {
            // Fallback: dùng loadingProgress nếu không có player
            return loadingProgress;
        }
        
        // Lấy vị trí X thực tế của player
        float currentPlayerX;
        if (playerInCanvas)
        {
            currentPlayerX = playerTransform.localPosition.x;
        }
        else
        {
            currentPlayerX = playerTransform.position.x;
        }
        
        // Tính progress dựa trên vị trí X của player
        // Progress = (currentX - startX) / (endX - startX)
        float pathLength = pathEndX - pathStartX;
        if (Mathf.Abs(pathLength) < 0.001f)
        {
            // Tránh chia cho 0
            return loadingProgress;
        }
        
        float progress = (currentPlayerX - pathStartX) / pathLength;
        
        // Clamp về 0-1 để đảm bảo an toàn
        progress = Mathf.Clamp01(progress);
        
        return progress;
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
        
        // Simulate loading progress với tốc độ điều chỉnh
        float adjustedLoadingTime = minLoadingTime / loadingSpeedMultiplier;
        while (elapsed < adjustedLoadingTime)
        {
            elapsed += Time.deltaTime;
            
            // Tăng progress từ 0 đến 1 với tốc độ đã điều chỉnh
            loadingProgress = Mathf.Clamp01(elapsed / adjustedLoadingTime);
            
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

