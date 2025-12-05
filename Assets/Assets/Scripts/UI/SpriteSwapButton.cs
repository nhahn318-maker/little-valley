using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using UnityEngine.EventSystems;

/// <summary>
/// Button có 2 sprite, khi click sẽ chuyển sang sprite thứ 2
/// </summary>
public class SpriteSwapButton : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler
{
    [Header("Button Reference")]
    [SerializeField] private Button button;
    [SerializeField] private Image buttonImage;
    
    [Header("Sprites")]
    [SerializeField] private Sprite normalSprite;      // Sprite bình thường
    [SerializeField] private Sprite clickedSprite;       // Sprite khi click
    
    [Header("Animation Settings")]
    [SerializeField] private float swapDuration = 0.2f;  // Thời gian chuyển sprite
    [SerializeField] private bool useFadeAnimation = false; // Có dùng fade animation không
    [SerializeField] private bool autoRevert = true;    // Tự động về sprite 1 sau khi click
    [SerializeField] private float revertDelay = 0.3f;   // Delay trước khi revert
    
    [Header("Action")]
    [SerializeField] private UnityEvent onButtonClicked; // Action khi click
    [SerializeField] private bool waitForAnimation = false; // Đợi animation xong mới trigger action
    
    [Header("Sound")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip clickSound;
    
    [Header("Hover Effect (Optional)")]
    [SerializeField] private bool enableHoverEffect = true;
    [SerializeField] private Color hoverColor = new Color(1f, 1f, 1f, 1f);
    [SerializeField] private Color normalColor = new Color(1f, 1f, 1f, 1f);
    
    private bool isAnimating = false;
    private bool isClicked = false;
    
    private void Awake()
    {
        if (button == null)
            button = GetComponent<Button>();
        
        if (buttonImage == null)
            buttonImage = GetComponent<Image>();
        
        // Lưu normal color nếu chưa set
        if (buttonImage != null && normalColor == Color.white)
            normalColor = buttonImage.color;
        
        // Set sprite ban đầu
        if (buttonImage != null && normalSprite != null)
            buttonImage.sprite = normalSprite;
    }
    
    public void OnPointerClick(PointerEventData eventData)
    {
        if (button != null && !button.interactable)
            return;
        
        if (isAnimating)
            return;
        
        StartCoroutine(PlayClickAnimation());
    }
    
    public void OnPointerEnter(PointerEventData eventData)
    {
        if (button != null && !button.interactable)
            return;
        
        if (enableHoverEffect && buttonImage != null && !isClicked)
        {
            buttonImage.color = hoverColor;
        }
    }
    
    public void OnPointerExit(PointerEventData eventData)
    {
        if (button != null && !button.interactable)
            return;
        
        if (enableHoverEffect && buttonImage != null && !isClicked)
        {
            buttonImage.color = normalColor;
        }
    }
    
    private IEnumerator PlayClickAnimation()
    {
        isAnimating = true;
        isClicked = true;
        
        // Play sound
        PlayClickSound();
        
        // Disable button tạm thời
        if (button != null)
            button.interactable = false;
        
        // Chuyển sang sprite 2
        if (buttonImage != null && clickedSprite != null)
        {
            if (useFadeAnimation)
            {
                yield return StartCoroutine(SwapSprite(clickedSprite));
            }
            else
            {
                // Swap ngay lập tức, không fade
                SwapSpriteInstant(clickedSprite);
            }
        }
        
        // Trigger action
        if (waitForAnimation)
        {
            onButtonClicked?.Invoke();
        }
        else
        {
            // Trigger ngay lập tức
            onButtonClicked?.Invoke();
        }
        
        // Tự động về sprite 1 nếu cần
        if (autoRevert)
        {
            yield return new WaitForSeconds(revertDelay);
            
            if (buttonImage != null && normalSprite != null)
            {
                if (useFadeAnimation)
                {
                    yield return StartCoroutine(SwapSprite(normalSprite));
                }
                else
                {
                    // Swap ngay lập tức, không fade
                    SwapSpriteInstant(normalSprite);
                }
            }
            
            isClicked = false;
        }
        
        // Re-enable button
        if (button != null)
            button.interactable = true;
        
        isAnimating = false;
    }
    
    private IEnumerator SwapSprite(Sprite targetSprite)
    {
        if (buttonImage == null || targetSprite == null)
            yield break;
        
        // Fade out (optional - có thể bỏ qua nếu muốn swap ngay)
        float elapsed = 0f;
        Color startColor = buttonImage.color;
        Color targetColor = new Color(startColor.r, startColor.g, startColor.b, 0f);
        
        // Fade out
        while (elapsed < swapDuration / 2f)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / (swapDuration / 2f);
            buttonImage.color = Color.Lerp(startColor, targetColor, t);
            yield return null;
        }
        
        // Swap sprite
        buttonImage.sprite = targetSprite;
        
        // Fade in
        elapsed = 0f;
        startColor = targetColor;
        targetColor = normalColor;
        
        while (elapsed < swapDuration / 2f)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / (swapDuration / 2f);
            buttonImage.color = Color.Lerp(startColor, targetColor, t);
            yield return null;
        }
        
        buttonImage.color = targetColor;
    }
    
    // Method để swap sprite ngay lập tức (không fade)
    private void SwapSpriteInstant(Sprite targetSprite)
    {
        if (buttonImage != null && targetSprite != null)
        {
            buttonImage.sprite = targetSprite;
            // Đảm bảo màu không bị thay đổi (full opacity)
            buttonImage.color = normalColor;
        }
    }
    
    private void PlayClickSound()
    {
        if (audioSource != null && clickSound != null)
        {
            audioSource.PlayOneShot(clickSound);
        }
    }
    
    // Public method để trigger từ code
    public void TriggerClick()
    {
        if (!isAnimating)
        {
            StartCoroutine(PlayClickAnimation());
        }
    }
    
    // Method để set action từ code
    public void SetOnClickAction(UnityAction action)
    {
        onButtonClicked.RemoveAllListeners();
        onButtonClicked.AddListener(action);
    }
    
    // Method để set sprites từ code
    public void SetSprites(Sprite normal, Sprite clicked)
    {
        normalSprite = normal;
        clickedSprite = clicked;
        
        if (buttonImage != null && !isClicked && normalSprite != null)
        {
            buttonImage.sprite = normalSprite;
        }
    }
    
    // Method để reset về sprite 1
    public void ResetToNormal()
    {
        if (buttonImage != null && normalSprite != null)
        {
            buttonImage.sprite = normalSprite;
            buttonImage.color = normalColor;
            isClicked = false;
        }
    }
}

