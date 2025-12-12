using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Dialog thông báo cho player - hiển thị message với animation fade in/out
/// </summary>
public class NotificationDialog : MonoBehaviour
{
    [Header("UI References")]
    [Tooltip("Panel chứa dialog (background + content)")]
    public GameObject dialogPanel;
    
    [Tooltip("Text hiển thị message")]
    public TextMeshProUGUI messageText;
    
    [Tooltip("Button đóng dialog (optional - nếu null sẽ tự động đóng)")]
    public Button closeButton;
    
    [Tooltip("Icon hiển thị (optional - warning, error, info, success)")]
    public Image iconImage;
    
    [Header("Settings")]
    [Tooltip("Thời gian tự động đóng dialog (0 = không tự đóng, cần click button)")]
    public float autoCloseTime = 3f;
    
    [Tooltip("Tốc độ fade in/out")]
    public float fadeSpeed = 5f;
    
    [Tooltip("Có tự động đóng khi click vào background không")]
    public bool closeOnBackgroundClick = true;
    
    [Header("Icon Sprites (Optional)")]
    [Tooltip("Icon cho warning message")]
    public Sprite warningIcon;
    
    [Tooltip("Icon cho error message")]
    public Sprite errorIcon;
    
    [Tooltip("Icon cho info message")]
    public Sprite infoIcon;
    
    [Tooltip("Icon cho success message")]
    public Sprite successIcon;
    
    private CanvasGroup canvasGroup;
    private bool isShowing = false;
    private Coroutine autoCloseCoroutine;
    
    public static NotificationDialog Instance { get; private set; }
    
    void Awake()
    {
        // Singleton pattern
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        
        // Tự động tìm canvas group nếu chưa có
        if (canvasGroup == null)
            canvasGroup = GetComponent<CanvasGroup>();
        
        if (canvasGroup == null && dialogPanel != null)
            canvasGroup = dialogPanel.GetComponent<CanvasGroup>();
        
        // Tạo canvas group nếu chưa có
        if (canvasGroup == null)
        {
            if (dialogPanel != null)
                canvasGroup = dialogPanel.AddComponent<CanvasGroup>();
            else
                canvasGroup = gameObject.AddComponent<CanvasGroup>();
        }
        
        // Setup close button
        if (closeButton != null)
        {
            closeButton.onClick.RemoveAllListeners();
            closeButton.onClick.AddListener(CloseDialog);
        }
        
        // Setup background click (nếu có)
        if (closeOnBackgroundClick && dialogPanel != null)
        {
            // Thêm button component vào panel để detect click
            Button bgButton = dialogPanel.GetComponent<Button>();
            if (bgButton == null)
                bgButton = dialogPanel.AddComponent<Button>();
            
            bgButton.transition = Selectable.Transition.None;
            bgButton.onClick.RemoveAllListeners();
            bgButton.onClick.AddListener(CloseDialog);
        }
        
        // Ẩn dialog ban đầu
        if (dialogPanel != null)
            dialogPanel.SetActive(false);
        
        canvasGroup.alpha = 0f;
        canvasGroup.interactable = false;
        canvasGroup.blocksRaycasts = false;
    }
    
    /// <summary>
    /// Hiển thị dialog với message
    /// </summary>
    public void ShowMessage(string message, NotificationType type = NotificationType.Info, float customAutoCloseTime = -1f)
    {
        if (isShowing)
        {
            // Nếu đang hiển thị, đóng dialog cũ trước
            StopAllCoroutines();
            StartCoroutine(ShowMessageCoroutine(message, type, customAutoCloseTime));
        }
        else
        {
            StartCoroutine(ShowMessageCoroutine(message, type, customAutoCloseTime));
        }
    }
    
    private IEnumerator ShowMessageCoroutine(string message, NotificationType type, float customAutoCloseTime)
    {
        isShowing = true;
        
        // Set message text
        if (messageText != null)
            messageText.text = message;
        
        // Set icon theo type
        if (iconImage != null)
        {
            Sprite iconSprite = null;
            switch (type)
            {
                case NotificationType.Warning:
                    iconSprite = warningIcon;
                    break;
                case NotificationType.Error:
                    iconSprite = errorIcon;
                    break;
                case NotificationType.Success:
                    iconSprite = successIcon;
                    break;
                case NotificationType.Info:
                default:
                    iconSprite = infoIcon;
                    break;
            }
            
            if (iconSprite != null)
            {
                iconImage.sprite = iconSprite;
                iconImage.gameObject.SetActive(true);
            }
            else
            {
                iconImage.gameObject.SetActive(false);
            }
        }
        
        // Hiển thị dialog panel
        if (dialogPanel != null)
            dialogPanel.SetActive(true);
        
        // Fade in
        canvasGroup.interactable = true;
        canvasGroup.blocksRaycasts = true;
        
        float targetAlpha = 1f;
        while (canvasGroup.alpha < targetAlpha - 0.01f)
        {
            canvasGroup.alpha = Mathf.Lerp(canvasGroup.alpha, targetAlpha, fadeSpeed * Time.deltaTime);
            yield return null;
        }
        canvasGroup.alpha = targetAlpha;
        
        // Auto close nếu có
        float autoClose = customAutoCloseTime >= 0 ? customAutoCloseTime : autoCloseTime;
        if (autoClose > 0)
        {
            autoCloseCoroutine = StartCoroutine(AutoCloseCoroutine(autoClose));
        }
    }
    
    private IEnumerator AutoCloseCoroutine(float delay)
    {
        yield return new WaitForSeconds(delay);
        CloseDialog();
    }
    
    /// <summary>
    /// Đóng dialog
    /// </summary>
    public void CloseDialog()
    {
        if (!isShowing) return;
        
        if (autoCloseCoroutine != null)
        {
            StopCoroutine(autoCloseCoroutine);
            autoCloseCoroutine = null;
        }
        
        StartCoroutine(CloseDialogCoroutine());
    }
    
    private IEnumerator CloseDialogCoroutine()
    {
        // Fade out
        float targetAlpha = 0f;
        while (canvasGroup.alpha > targetAlpha + 0.01f)
        {
            canvasGroup.alpha = Mathf.Lerp(canvasGroup.alpha, targetAlpha, fadeSpeed * Time.deltaTime);
            yield return null;
        }
        canvasGroup.alpha = targetAlpha;
        
        canvasGroup.interactable = false;
        canvasGroup.blocksRaycasts = false;
        
        // Ẩn dialog panel
        if (dialogPanel != null)
            dialogPanel.SetActive(false);
        
        isShowing = false;
    }
    
    /// <summary>
    /// Hiển thị thông báo lỗi (không thể trồng crop vào mùa này)
    /// </summary>
    public static void ShowCropSeasonError(string cropName, string currentSeason, string[] availableSeasons)
    {
        if (Instance == null)
        {
            Debug.LogWarning($"[NotificationDialog] Không thể trồng {cropName} vào mùa {currentSeason}.");
            return;
        }
        
        string availableSeasonsText = string.Join(", ", availableSeasons);
        string message = $"Không thể trồng {cropName} vào mùa {currentSeason}.\nHãy đợi đến mùa: {availableSeasonsText}";
        
        Instance.ShowMessage(message, NotificationType.Warning, 4f);
    }
    
    /// <summary>
    /// Hiển thị thông báo không đủ item
    /// </summary>
    public static void ShowInsufficientItemError(string itemName, int required, int current)
    {
        if (Instance == null)
        {
            Debug.LogWarning($"[NotificationDialog] Không đủ {itemName}. Cần: {required}, Hiện có: {current}");
            return;
        }
        
        string message = $"Không đủ {itemName}!\nCần: {required}\nHiện có: {current}";
        Instance.ShowMessage(message, NotificationType.Error, 3f);
    }
    
    /// <summary>
    /// Hiển thị thông báo thành công
    /// </summary>
    public static void ShowSuccess(string message, float duration = 2f)
    {
        if (Instance == null)
        {
            Debug.Log($"[NotificationDialog] {message}");
            return;
        }
        
        Instance.ShowMessage(message, NotificationType.Success, duration);
    }
    
    /// <summary>
    /// Hiển thị thông báo thông tin
    /// </summary>
    public static void ShowInfo(string message, float duration = 3f)
    {
        if (Instance == null)
        {
            Debug.Log($"[NotificationDialog] {message}");
            return;
        }
        
        Instance.ShowMessage(message, NotificationType.Info, duration);
    }
}

/// <summary>
/// Loại thông báo
/// </summary>
public enum NotificationType
{
    Info,       // Thông tin thông thường
    Warning,    // Cảnh báo
    Error,      // Lỗi
    Success     // Thành công
}

