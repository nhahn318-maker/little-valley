using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class FishingMinigameUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private FishingMinigame minigame;
    [SerializeField] private GameObject minigamePanel;
    [SerializeField, Tooltip("Canvas chứa minigame UI (kéo FishingMinigameCanvas vào đây)")]
    private Canvas minigameCanvas;
    
    [Header("Progress Bar")]
    [SerializeField] private Image progressBarFill;
    [SerializeField] private TextMeshProUGUI progressText;
    
    [Header("Sweet Spot Indicator")]
    [SerializeField, Tooltip("Sweet Spot Indicator (phải là child của ProgressBarContainer, anchor Center)")]
    private RectTransform sweetSpotIndicator;
    [SerializeField, Tooltip("Progress Bar Container (parent chứa progress bar và các indicator)")]
    private RectTransform progressBarContainer;
    
    [Header("Player Indicator")]
    [SerializeField, Tooltip("Player Indicator (phải là child của ProgressBarContainer, anchor Center)")]
    private RectTransform playerIndicator;
    
    [Header("Timer (Optional)")]
    [SerializeField] private TextMeshProUGUI timerText;
    [SerializeField] private GameObject timerPanel;
    
    [Header("Visual Feedback")]
    [SerializeField] private Color inSweetSpotColor = Color.green;
    [SerializeField] private Color outOfSweetSpotColor = Color.red;
    [SerializeField] private Image playerIndicatorImage;
    
    private void Start()
    {
        // Tắt minigame panel mặc định (chỉ hiện khi minigame active)
        if (minigamePanel != null)
            minigamePanel.SetActive(false);
        
        if (timerPanel != null)
            timerPanel.SetActive(false);
        
        // Tắt canvas mặc định
        if (minigameCanvas != null)
        {
            minigameCanvas.gameObject.SetActive(false);
        }
        else
        {
            // Fallback: Tìm canvas trong parent nếu chưa được gán
            Canvas canvas = GetComponentInParent<Canvas>();
            if (canvas != null)
            {
                canvas.gameObject.SetActive(false);
            }
        }
        
        // Kết nối event để bật canvas khi minigame start
        if (minigame != null)
        {
            minigame.OnMinigameStart.AddListener(OnMinigameStarted);
            minigame.OnMinigameEnd.AddListener(OnMinigameEnded);
        }
    }
    
    private void OnDestroy()
    {
        // Hủy kết nối events khi destroy
        if (minigame != null)
        {
            minigame.OnMinigameStart.RemoveListener(OnMinigameStarted);
            minigame.OnMinigameEnd.RemoveListener(OnMinigameEnded);
        }
    }
    
    private void OnMinigameStarted()
    {
        // Bật canvas khi minigame bắt đầu
        if (minigameCanvas != null)
        {
            minigameCanvas.gameObject.SetActive(true);
            Debug.Log("[FishingMinigameUI] Canvas enabled!");
        }
        else
        {
            // Fallback: Tìm canvas trong parent
            Canvas canvas = GetComponentInParent<Canvas>();
            if (canvas != null)
            {
                canvas.gameObject.SetActive(true);
                Debug.Log("[FishingMinigameUI] Canvas enabled (found in parent)!");
            }
            else
            {
                Debug.LogWarning("[FishingMinigameUI] ⚠️ Không tìm thấy Canvas! Hãy gán minigameCanvas vào Inspector.");
            }
        }
    }
    
    private void OnMinigameEnded()
    {
        // Tắt canvas khi minigame kết thúc
        if (minigameCanvas != null)
        {
            minigameCanvas.gameObject.SetActive(false);
            Debug.Log("[FishingMinigameUI] Canvas disabled!");
        }
        else
        {
            // Fallback: Tìm canvas trong parent
            Canvas canvas = GetComponentInParent<Canvas>();
            if (canvas != null)
            {
                canvas.gameObject.SetActive(false);
            }
        }
    }
    
    private void Update()
    {
        if (minigame == null || !minigame.IsActive)
        {
            // Tắt panel khi minigame không active (canvas sẽ được tắt bởi OnMinigameEnded)
            if (minigamePanel != null && minigamePanel.activeSelf)
                minigamePanel.SetActive(false);
            
            return;
        }
        
        // Hiển thị panel khi minigame active (canvas đã được bật bởi OnMinigameStarted)
        if (minigamePanel != null && !minigamePanel.activeSelf)
            minigamePanel.SetActive(true);
        
        // Cập nhật progress bar
        UpdateProgressBar();
        
        // Cập nhật sweet spot position
        UpdateSweetSpotPosition();
        
        // Cập nhật player indicator
        UpdatePlayerIndicator();
        
        // Cập nhật timer
        UpdateTimer();
        
        // Visual feedback
        UpdateVisualFeedback();
    }
    
    private void UpdateProgressBar()
    {
        if (progressBarFill != null)
        {
            // Thử dùng fillAmount trước (nếu Image Type = Filled)
            if (progressBarFill.type == Image.Type.Filled)
            {
                progressBarFill.fillAmount = minigame.CurrentProgress;
            }
            else
            {
                // Nếu không có Filled type, dùng cách khác: thay đổi width
                RectTransform fillRect = progressBarFill.rectTransform;
                
                // Lấy parent của fill (ProgressBarFillBox) để tính width
                RectTransform fillBox = fillRect.parent as RectTransform;
                if (fillBox == null)
                {
                    // Fallback: dùng ProgressBarContainer nếu không có parent
                    fillBox = progressBarContainer;
                }
                
                if (fillBox != null)
                {
                    // Tính width thực tế của fillBox (xử lý cả stretch anchor)
                    float fillBoxWidth = fillBox.rect.width;
                    if (fillBoxWidth <= 0f)
                    {
                        // Fallback: tính từ container nếu fillBox width = 0
                        fillBoxWidth = GetContainerWidth();
                    }
                    
                    float newWidth = fillBoxWidth * minigame.CurrentProgress;
                    
                    // Kiểm tra anchor của fill
                    Vector2 anchorMin = fillRect.anchorMin;
                    Vector2 anchorMax = fillRect.anchorMax;
                    
                    if (Mathf.Approximately(anchorMin.x, anchorMax.x))
                    {
                        // Anchor không stretch (left, center, right)
                        // Nếu anchor left (0, 0), đảm bảo Pos X = 0 và Pivot X = 0
                        if (Mathf.Approximately(anchorMin.x, 0f))
                        {
                            // Đảm bảo pivot X = 0 để mở rộng từ left edge
                            Vector2 pivot = fillRect.pivot;
                            if (!Mathf.Approximately(pivot.x, 0f))
                            {
                                pivot.x = 0f;
                                fillRect.pivot = pivot;
                            }
                            
                            // Đảm bảo Pos X = 0 (bắt đầu từ left edge)
                            Vector2 anchoredPos = fillRect.anchoredPosition;
                            anchoredPos.x = 0f;
                            fillRect.anchoredPosition = anchoredPos;
                        }
                        
                        // Set width bằng sizeDelta
                        Vector2 sizeDelta = fillRect.sizeDelta;
                        sizeDelta.x = newWidth;
                        fillRect.sizeDelta = sizeDelta;
                    }
                    else
                    {
                        // Anchor stretch - set right offset
                        Vector2 offsetMin = fillRect.offsetMin;
                        Vector2 offsetMax = fillRect.offsetMax;
                        offsetMin.x = 0f; // Đảm bảo bắt đầu từ left edge
                        offsetMax.x = fillBoxWidth - newWidth; // Right offset
                        fillRect.offsetMin = offsetMin;
                        fillRect.offsetMax = offsetMax;
                    }
                }
            }
        }
        
        if (progressText != null)
        {
            progressText.text = $"{(minigame.CurrentProgress * 100f):F0}%";
        }
    }
    
    /// <summary>
    /// Tính width thực tế của container, xử lý cả trường hợp stretch anchor
    /// </summary>
    private float GetContainerWidth()
    {
        if (progressBarContainer == null) return 0f;
        
        // Dùng rect.width - Unity tự động tính đúng cho cả stretch anchor
        // rect.width luôn trả về width thực tế sau khi layout được tính toán
        float width = progressBarContainer.rect.width;
        
        // Nếu width = 0 hoặc không hợp lệ, có thể layout chưa được tính
        // Thử tính từ parent width và offsets (cho stretch anchor)
        if (width <= 0f)
        {
            RectTransform parent = progressBarContainer.parent as RectTransform;
            if (parent != null)
            {
                Vector2 anchorMin = progressBarContainer.anchorMin;
                Vector2 anchorMax = progressBarContainer.anchorMax;
                
                // Nếu anchor stretch (min.x != max.x)
                if (!Mathf.Approximately(anchorMin.x, anchorMax.x))
                {
                    float parentWidth = parent.rect.width;
                    float leftOffset = progressBarContainer.offsetMin.x;
                    float rightOffset = progressBarContainer.offsetMax.x;
                    width = parentWidth - leftOffset - rightOffset;
                }
            }
        }
        
        return Mathf.Max(0f, width);
    }
    
    /// <summary>
    /// Tính vị trí X trong local space của container dựa trên normalized position (0-1)
    /// 0 = left edge, 0.5 = center, 1 = right edge
    /// Trả về giá trị để set vào anchoredPosition.x của indicator (child của container với anchor center)
    /// </summary>
    private float GetLocalXFromNormalized(float normalizedPos, RectTransform indicator = null)
    {
        if (progressBarContainer == null) return 0f;
        
        // Tính width của container
        float containerWidth = GetContainerWidth();
        if (containerWidth <= 0f) return 0f;
        
        // Lấy rect của container
        Rect containerRect = progressBarContainer.rect;
        
        // Tính left và right edge của container trong local space
        float leftEdge = containerRect.xMin;
        float rightEdge = containerRect.xMax;
        
        // Nếu có indicator, cần tính toán để đảm bảo toàn bộ indicator nằm trong container
        if (indicator != null)
        {
            float indicatorWidth = indicator.rect.width;
            float halfIndicatorWidth = indicatorWidth * 0.5f;
            
            // Điều chỉnh left và right edge để đảm bảo indicator không vượt ra ngoài
            // Left edge có thể di chuyển tối đa: leftEdge + halfIndicatorWidth
            // Right edge có thể di chuyển tối đa: rightEdge - halfIndicatorWidth
            float adjustedLeftEdge = leftEdge + halfIndicatorWidth;
            float adjustedRightEdge = rightEdge - halfIndicatorWidth;
            
            // Chuyển từ normalized (0-1) sang local X trong space của container
            // normalized 0 → adjustedLeftEdge, normalized 0.5 → center (0), normalized 1 → adjustedRightEdge
            float localX = Mathf.Lerp(adjustedLeftEdge, adjustedRightEdge, normalizedPos);
            
            // Clamp để đảm bảo an toàn
            localX = Mathf.Clamp(localX, adjustedLeftEdge, adjustedRightEdge);
            
            return localX;
        }
        else
        {
            // Nếu không có indicator, dùng cách tính bình thường
            float localX = Mathf.Lerp(leftEdge, rightEdge, normalizedPos);
            return localX;
        }
    }
    
    private void UpdateSweetSpotPosition()
    {
        if (sweetSpotIndicator == null || progressBarContainer == null)
            return;
        
        // Đảm bảo indicator là child của container
        if (sweetSpotIndicator.parent != progressBarContainer)
        {
            Debug.LogWarning("[FishingMinigameUI] ⚠️ SweetSpotIndicator phải là child của ProgressBarContainer! " +
                           $"Hiện tại parent: {(sweetSpotIndicator.parent != null ? sweetSpotIndicator.parent.name : "null")}");
            return;
        }
        
        // Kiểm tra anchor của indicator - phải là center
        Vector2 indicatorAnchorMin = sweetSpotIndicator.anchorMin;
        Vector2 indicatorAnchorMax = sweetSpotIndicator.anchorMax;
        if (!Mathf.Approximately(indicatorAnchorMin.x, indicatorAnchorMax.x) || 
            !Mathf.Approximately(indicatorAnchorMin.x, 0.5f))
        {
            Debug.LogWarning($"[FishingMinigameUI] ⚠️ SweetSpotIndicator phải có Anchor Center (0.5, 0.5)! " +
                           $"Hiện tại: Min=({indicatorAnchorMin.x:F2}, {indicatorAnchorMin.y:F2}), Max=({indicatorAnchorMax.x:F2}, {indicatorAnchorMax.y:F2})");
            // Tự động sửa anchor về center
            sweetSpotIndicator.anchorMin = new Vector2(0.5f, 0.5f);
            sweetSpotIndicator.anchorMax = new Vector2(0.5f, 0.5f);
            sweetSpotIndicator.pivot = new Vector2(0.5f, 0.5f);
            Debug.Log("[FishingMinigameUI] ✅ Đã tự động sửa SweetSpotIndicator anchor về Center!");
        }
        
        // Tính vị trí sweet spot trên progress bar
        float containerWidth = GetContainerWidth();
        if (containerWidth <= 0f)
        {
            Debug.LogWarning("[FishingMinigameUI] ⚠️ ProgressBarContainer width = 0 hoặc không hợp lệ!");
            return;
        }
        
        float sweetSpotPosNormalized = Mathf.Clamp01(minigame.SweetSpotPosition); // 0-1, đảm bảo trong range
        
        // Tính vị trí X trong local space của container (truyền indicator để tính chính xác)
        float sweetSpotX = GetLocalXFromNormalized(sweetSpotPosNormalized, sweetSpotIndicator);
        
        // Đặt vị trí sweet spot indicator (giữ nguyên Y)
        Vector2 anchoredPos = sweetSpotIndicator.anchoredPosition;
        float oldX = anchoredPos.x;
        anchoredPos.x = sweetSpotX;
        sweetSpotIndicator.anchoredPosition = anchoredPos;
        
        // Debug log để kiểm tra
        if (Time.frameCount % 60 == 0)
        {
            Vector2 actualPos = sweetSpotIndicator.anchoredPosition;
            Rect indicatorRect = sweetSpotIndicator.rect;
            Debug.Log($"[SweetSpot] Normalized: {sweetSpotPosNormalized:F3}, " +
                      $"Set X: {sweetSpotX:F1}, Actual X: {actualPos.x:F1}, " +
                      $"Rect: xMin={indicatorRect.xMin:F1}, xMax={indicatorRect.xMax:F1}, " +
                      $"Anchor: {indicatorAnchorMin.x:F2}, Pivot: {sweetSpotIndicator.pivot.x:F2}");
        }
        
        // Đặt kích thước sweet spot (đảm bảo không vượt quá container)
        float sweetSpotSize = Mathf.Clamp(minigame.SweetSpotSize * containerWidth, 0f, containerWidth);
        sweetSpotIndicator.sizeDelta = new Vector2(sweetSpotSize, sweetSpotIndicator.sizeDelta.y);
    }
    
    private void UpdatePlayerIndicator()
    {
        if (playerIndicator == null || progressBarContainer == null)
            return;
        
        // Đảm bảo indicator là child của container
        if (playerIndicator.parent != progressBarContainer)
        {
            Debug.LogWarning("[FishingMinigameUI] ⚠️ PlayerIndicator phải là child của ProgressBarContainer! " +
                           $"Hiện tại parent: {(playerIndicator.parent != null ? playerIndicator.parent.name : "null")}");
            return;
        }
        
        // Kiểm tra anchor của indicator - phải là center
        Vector2 indicatorAnchorMin = playerIndicator.anchorMin;
        Vector2 indicatorAnchorMax = playerIndicator.anchorMax;
        if (!Mathf.Approximately(indicatorAnchorMin.x, indicatorAnchorMax.x) || 
            !Mathf.Approximately(indicatorAnchorMin.x, 0.5f))
        {
            Debug.LogWarning($"[FishingMinigameUI] ⚠️ PlayerIndicator phải có Anchor Center (0.5, 0.5)! " +
                           $"Hiện tại: Min=({indicatorAnchorMin.x:F2}, {indicatorAnchorMin.y:F2}), Max=({indicatorAnchorMax.x:F2}, {indicatorAnchorMax.y:F2})");
            // Tự động sửa anchor về center
            playerIndicator.anchorMin = new Vector2(0.5f, 0.5f);
            playerIndicator.anchorMax = new Vector2(0.5f, 0.5f);
            playerIndicator.pivot = new Vector2(0.5f, 0.5f);
            Debug.Log("[FishingMinigameUI] ✅ Đã tự động sửa PlayerIndicator anchor về Center!");
        }
        
        // Tính vị trí player trên progress bar
        float containerWidth = GetContainerWidth();
        if (containerWidth <= 0f)
        {
            Debug.LogWarning("[FishingMinigameUI] ⚠️ ProgressBarContainer width = 0 hoặc không hợp lệ!");
            return;
        }
        
        float playerPosNormalized = Mathf.Clamp01(minigame.PlayerPosition); // 0-1, đảm bảo trong range
        
        // Tính vị trí X trong local space của container (truyền indicator để tính chính xác)
        float playerPosX = GetLocalXFromNormalized(playerPosNormalized, playerIndicator);
        
        // Đặt vị trí player indicator (giữ nguyên Y)
        Vector2 anchoredPos = playerIndicator.anchoredPosition;
        float oldX = anchoredPos.x;
        anchoredPos.x = playerPosX;
        playerIndicator.anchoredPosition = anchoredPos;
        
        // Debug log để kiểm tra
        if (Time.frameCount % 60 == 0)
        {
            Vector2 actualPos = playerIndicator.anchoredPosition;
            Rect indicatorRect = playerIndicator.rect;
            Debug.Log($"[Player] Normalized: {playerPosNormalized:F3}, " +
                      $"Set X: {playerPosX:F1}, Actual X: {actualPos.x:F1}, " +
                      $"Rect: xMin={indicatorRect.xMin:F1}, xMax={indicatorRect.xMax:F1}, " +
                      $"Anchor: {indicatorAnchorMin.x:F2}, Pivot: {playerIndicator.pivot.x:F2}");
        }
    }
    
    private void UpdateTimer()
    {
        if (timerText == null || minigame == null)
            return;
        
        if (minigame.RemainingTime < float.MaxValue)
        {
            if (timerPanel != null && !timerPanel.activeSelf)
                timerPanel.SetActive(true);
            
            float remaining = minigame.RemainingTime;
            int seconds = Mathf.CeilToInt(remaining);
            timerText.text = $"{seconds}s";
            
            // Đổi màu khi sắp hết thời gian
            if (remaining < 3f)
                timerText.color = Color.red;
            else
                timerText.color = Color.white;
        }
        else
        {
            if (timerPanel != null && timerPanel.activeSelf)
                timerPanel.SetActive(false);
        }
    }
    
    private void UpdateVisualFeedback()
    {
        if (playerIndicatorImage == null)
            return;
        
        // Đổi màu player indicator dựa trên việc có trong sweet spot không
        if (minigame.IsInSweetSpot())
        {
            playerIndicatorImage.color = inSweetSpotColor;
        }
        else
        {
            playerIndicatorImage.color = outOfSweetSpotColor;
        }
    }
    
    public void ShowMinigame()
    {
        if (minigamePanel != null)
            minigamePanel.SetActive(true);
    }
    
    public void HideMinigame()
    {
        if (minigamePanel != null)
            minigamePanel.SetActive(false);
    }
}

