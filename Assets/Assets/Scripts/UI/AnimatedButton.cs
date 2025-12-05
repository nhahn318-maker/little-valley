using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using UnityEngine.EventSystems;

/// <summary>
/// Button có animation khi click, sau đó trigger action
/// </summary>
public class AnimatedButton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
{
    [Header("Button Reference")]
    [SerializeField] private Button button;
    
    [Header("Animation Settings")]
    [SerializeField] private AnimationType animationType = AnimationType.Scale;
    [SerializeField] private float animationDuration = 0.2f;
    [SerializeField] private float clickScale = 0.9f; // Scale khi click
    [SerializeField] private float hoverScale = 1.1f; // Scale khi hover
    
    [Header("Action")]
    [SerializeField] private UnityEvent onButtonClicked; // Action khi click
    [SerializeField] private bool waitForAnimation = true; // Đợi animation xong mới trigger action
    
    [Header("Sound")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip clickSound;
    
    private Vector3 originalScale;
    private bool isAnimating = false;
    
    public enum AnimationType
    {
        Scale,      // Scale down khi click
        Bounce,     // Bounce effect
        Shake,      // Shake effect
        Pulse       // Pulse effect
    }
    
    private void Awake()
    {
        if (button == null)
            button = GetComponent<Button>();
        
        originalScale = transform.localScale;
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
        
        PlayHoverAnimation();
    }
    
    public void OnPointerExit(PointerEventData eventData)
    {
        if (button != null && !button.interactable)
            return;
        
        PlayExitAnimation();
    }
    
    private IEnumerator PlayClickAnimation()
    {
        isAnimating = true;
        
        // Play sound
        PlayClickSound();
        
        // Disable button tạm thời để tránh double click
        if (button != null)
            button.interactable = false;
        
        // Animation click
        switch (animationType)
        {
            case AnimationType.Scale:
                yield return StartCoroutine(ScaleAnimation(clickScale));
                break;
            case AnimationType.Bounce:
                yield return StartCoroutine(BounceAnimation());
                break;
            case AnimationType.Shake:
                yield return StartCoroutine(ShakeAnimation());
                break;
            case AnimationType.Pulse:
                yield return StartCoroutine(PulseAnimation());
                break;
        }
        
        // Trigger action
        if (waitForAnimation)
        {
            onButtonClicked?.Invoke();
        }
        
        // Reset về scale ban đầu
        yield return StartCoroutine(ScaleAnimation(1f));
        
        // Re-enable button
        if (button != null)
            button.interactable = true;
        
        isAnimating = false;
    }
    
    private IEnumerator ScaleAnimation(float targetScale)
    {
        Vector3 target = originalScale * targetScale;
        float elapsed = 0f;
        
        while (elapsed < animationDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / animationDuration;
            transform.localScale = Vector3.Lerp(transform.localScale, target, t);
            yield return null;
        }
        
        transform.localScale = target;
    }
    
    private IEnumerator BounceAnimation()
    {
        // Scale down
        yield return StartCoroutine(ScaleAnimation(clickScale));
        
        // Bounce back với overshoot
        float overshoot = 1.1f;
        yield return StartCoroutine(ScaleAnimation(overshoot));
        
        // Về lại bình thường
        yield return StartCoroutine(ScaleAnimation(1f));
    }
    
    private IEnumerator ShakeAnimation()
    {
        Vector3 originalPos = transform.localPosition;
        float shakeAmount = 5f;
        int shakeCount = 5;
        
        for (int i = 0; i < shakeCount; i++)
        {
            Vector3 shake = originalPos + Random.insideUnitSphere * shakeAmount;
            shake.z = originalPos.z; // Giữ Z
            transform.localPosition = shake;
            yield return new WaitForSeconds(animationDuration / shakeCount);
        }
        
        transform.localPosition = originalPos;
    }
    
    private IEnumerator PulseAnimation()
    {
        // Scale up
        yield return StartCoroutine(ScaleAnimation(hoverScale));
        
        // Scale down
        yield return StartCoroutine(ScaleAnimation(clickScale));
        
        // Về lại bình thường
        yield return StartCoroutine(ScaleAnimation(1f));
    }
    
    private void PlayHoverAnimation()
    {
        if (isAnimating)
            return;
        
        StopAllCoroutines();
        StartCoroutine(ScaleAnimation(hoverScale));
    }
    
    private void PlayExitAnimation()
    {
        if (isAnimating)
            return;
        
        StopAllCoroutines();
        StartCoroutine(ScaleAnimation(1f));
    }
    
    private void PlayClickSound()
    {
        if (audioSource != null && clickSound != null)
        {
            audioSource.PlayOneShot(clickSound);
        }
    }
    
    // Public method để trigger từ code (nếu cần)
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
}

