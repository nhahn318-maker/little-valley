using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Dialog thông báo đơn giản - chỉ hiển thị text trong một panel
/// </summary>
public class NotificationDialog : MonoBehaviour
{
    [Header("UI References")]
    [Tooltip("Panel chứa dialog (Image background)")]
    public GameObject dialogPanel;
    
    [Tooltip("Text hiển thị message")]
    public TextMeshProUGUI messageText;
    
    [Tooltip("Button đóng dialog (optional - nếu có thì không auto close)")]
    public Button closeButton;
    
    [Header("Settings")]
    [Tooltip("Thời gian tự động đóng dialog (giây). Nếu có closeButton thì không dùng auto close")]
    public float autoCloseTime = 3f;
    
    [Tooltip("Tốc độ fade in/out")]
    public float fadeSpeed = 5f;
    
    private CanvasGroup canvasGroup;
    private bool isShowing = false;
    private Coroutine autoCloseCoroutine;
    
    public static NotificationDialog Instance { get; private set; }
    
    // Event khi dialog đóng
    public System.Action OnDialogClosed;
    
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
        if (canvasGroup == null && dialogPanel != null)
            canvasGroup = dialogPanel.GetComponent<CanvasGroup>();
        
        // Tạo canvas group nếu chưa có
        if (canvasGroup == null && dialogPanel != null)
        {
            canvasGroup = dialogPanel.AddComponent<CanvasGroup>();
        }
        
        // Setup close button nếu có
        if (closeButton != null)
        {
            closeButton.onClick.AddListener(CloseDialog);
            // Ẩn button ban đầu
            closeButton.gameObject.SetActive(false);
        }
        
        // Ẩn dialog ban đầu
        if (dialogPanel != null)
            dialogPanel.SetActive(false);
        
        if (canvasGroup != null)
        {
            canvasGroup.alpha = 0f;
            canvasGroup.interactable = false;
            canvasGroup.blocksRaycasts = false;
        }
    }
    
    /// <summary>
    /// Hiển thị dialog với message
    /// </summary>
    public void ShowMessage(string message, float customAutoCloseTime = -1f)
    {
        if (isShowing)
        {
            // Nếu đang hiển thị, đóng dialog cũ trước
            StopAllCoroutines();
        }
        
        StartCoroutine(ShowMessageCoroutine(message, customAutoCloseTime));
    }
    
    private IEnumerator ShowMessageCoroutine(string message, float customAutoCloseTime)
    {
        isShowing = true;
        
        // Set message text
        if (messageText != null)
            messageText.text = message;
        
        // Hiển thị dialog panel
        if (dialogPanel != null)
            dialogPanel.SetActive(true);
        
        // Fade in
        if (canvasGroup != null)
        {
            canvasGroup.interactable = true;
            canvasGroup.blocksRaycasts = true;
            
            float targetAlpha = 1f;
            while (canvasGroup.alpha < targetAlpha - 0.01f)
            {
                canvasGroup.alpha = Mathf.Lerp(canvasGroup.alpha, targetAlpha, fadeSpeed * Time.deltaTime);
                yield return null;
            }
            canvasGroup.alpha = targetAlpha;
        }
        
        // Hiển thị close button nếu có (không auto close)
        if (closeButton != null)
        {
            closeButton.gameObject.SetActive(true);
        }
        else
        {
            // Auto close nếu không có button
            float autoClose = customAutoCloseTime >= 0 ? customAutoCloseTime : autoCloseTime;
            if (autoClose > 0)
            {
                autoCloseCoroutine = StartCoroutine(AutoCloseCoroutine(autoClose));
            }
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
        if (canvasGroup != null)
        {
            float targetAlpha = 0f;
            while (canvasGroup.alpha > targetAlpha + 0.01f)
            {
                canvasGroup.alpha = Mathf.Lerp(canvasGroup.alpha, targetAlpha, fadeSpeed * Time.deltaTime);
                yield return null;
            }
            canvasGroup.alpha = targetAlpha;
            
            canvasGroup.interactable = false;
            canvasGroup.blocksRaycasts = false;
        }
        
        // Ẩn dialog panel
        if (dialogPanel != null)
            dialogPanel.SetActive(false);
        
        // Ẩn close button
        if (closeButton != null)
            closeButton.gameObject.SetActive(false);
        
        isShowing = false;
        
        // Bắn event khi đóng
        OnDialogClosed?.Invoke();
    }
    
    /// <summary>
    /// Hiển thị dialog với message và button đóng (không auto close)
    /// </summary>
    public void ShowMessageWithButton(string message)
    {
        ShowMessage(message, 0f); // 0 = không auto close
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
        
        Instance.ShowMessage(message, 4f);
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
        Instance.ShowMessage(message, 3f);
    }
}

