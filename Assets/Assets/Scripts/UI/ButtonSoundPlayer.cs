using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Component tự động phát sound khi click button
/// Sử dụng AudioManager để phát sound effect
/// </summary>
public class ButtonSoundPlayer : MonoBehaviour
{
    [Header("Sound Settings")]
    [Tooltip("AudioClip để phát khi click (nếu null sẽ dùng default click sound)")]
    [SerializeField] private AudioClip clickSound;
    
    [Tooltip("Volume multiplier cho sound (0-1)")]
    [Range(0f, 1f)]
    [SerializeField] private float volumeMultiplier = 1f;
    
    [Tooltip("Tự động tìm Button component nếu chưa gán")]
    [SerializeField] private bool autoFindButton = true;
    
    [Tooltip("Fallback: Dùng AudioSource riêng nếu AudioManager không có")]
    [SerializeField] private AudioSource fallbackAudioSource;
    
    private Button button;
    
    private void Awake()
    {
        // Tự động tìm Button component
        if (autoFindButton)
        {
            button = GetComponent<Button>();
        }
        
        // Nếu có button, thêm listener
        if (button != null)
        {
            button.onClick.AddListener(PlayClickSound);
        }
        else
        {
            Debug.LogWarning($"[ButtonSoundPlayer] Không tìm thấy Button component trên {gameObject.name}");
        }
    }
    
    private void OnDestroy()
    {
        // Remove listener để tránh memory leak
        if (button != null)
        {
            button.onClick.RemoveListener(PlayClickSound);
        }
    }
    
    /// <summary>
    /// Phát click sound
    /// </summary>
    public void PlayClickSound()
    {
        Debug.Log("[ButtonSoundPlayer] PlayClickSound called");
        
        AudioClip clipToPlay = null;
        
        // Xác định clip nào sẽ phát
        if (clickSound != null)
        {
            clipToPlay = clickSound;
            Debug.Log($"[ButtonSoundPlayer] Sử dụng custom click sound: {clickSound.name}");
        }
        else
        {
            // Tạo default click sound
            Debug.Log("[ButtonSoundPlayer] Tạo default click sound...");
            clipToPlay = CreateDefaultClickSound();
            if (clipToPlay == null)
            {
                Debug.LogError("[ButtonSoundPlayer] Không thể tạo default click sound!");
                return;
            }
        }
        
        // Thử phát qua AudioManager trước
        if (AudioManager.Instance != null)
        {
            // Kiểm tra SFX có bị mute không
            if (AudioManager.Instance.IsSFXMuted())
            {
                Debug.LogWarning("[ButtonSoundPlayer] SFX đang bị mute!");
                // Thử dùng fallback AudioSource
                PlayWithFallback(clipToPlay);
                return;
            }
            
            Debug.Log($"[ButtonSoundPlayer] Phát sound qua AudioManager: {clipToPlay.name}");
            AudioManager.Instance.PlaySFX(clipToPlay, volumeMultiplier);
        }
        else
        {
            Debug.LogWarning("[ButtonSoundPlayer] AudioManager.Instance is null! Dùng fallback AudioSource");
            PlayWithFallback(clipToPlay);
        }
    }
    
    /// <summary>
    /// Phát sound bằng fallback AudioSource nếu AudioManager không có
    /// </summary>
    private void PlayWithFallback(AudioClip clip)
    {
        // Tìm hoặc tạo fallback AudioSource
        if (fallbackAudioSource == null)
        {
            fallbackAudioSource = GetComponent<AudioSource>();
            if (fallbackAudioSource == null)
            {
                fallbackAudioSource = gameObject.AddComponent<AudioSource>();
                fallbackAudioSource.playOnAwake = false;
            }
        }
        
        if (fallbackAudioSource != null && clip != null)
        {
            fallbackAudioSource.PlayOneShot(clip, volumeMultiplier);
            Debug.Log($"[ButtonSoundPlayer] Đã phát sound qua fallback AudioSource: {clip.name}");
        }
        else
        {
            Debug.LogError("[ButtonSoundPlayer] Không thể phát sound: fallbackAudioSource hoặc clip null!");
        }
    }
    
    /// <summary>
    /// Tạo default click sound đơn giản (beep sound)
    /// </summary>
    private AudioClip CreateDefaultClickSound()
    {
        try
        {
            // Tạo một beep sound đơn giản: 800Hz (cao hơn, dễ nghe hơn) trong 0.15 giây
            int sampleRate = 44100;
            float duration = 0.15f;
            int samples = Mathf.RoundToInt(sampleRate * duration);
            float[] data = new float[samples];
            
            float frequency = 800f; // Tần số cao hơn, dễ nghe hơn 440Hz
            for (int i = 0; i < samples; i++)
            {
                // Tạo sine wave với fade in/out để mềm mại hơn
                float t = (float)i / sampleRate;
                float fadeIn = Mathf.Clamp01(t / 0.02f); // Fade in 20ms
                float fadeOut = Mathf.Clamp01((duration - t) / 0.02f); // Fade out 20ms
                float fade = fadeIn * fadeOut;
                
                // Tăng volume lên 0.5 để dễ nghe hơn
                data[i] = Mathf.Sin(2f * Mathf.PI * frequency * t) * fade * 0.5f;
            }
            
            AudioClip clip = AudioClip.Create("DefaultClick", samples, 1, sampleRate, false);
            clip.SetData(data, 0);
            
            Debug.Log($"[ButtonSoundPlayer] Đã tạo default click sound: {samples} samples, {duration}s, {frequency}Hz");
            return clip;
        }
        catch (System.Exception e)
        {
            Debug.LogError($"[ButtonSoundPlayer] Lỗi khi tạo default click sound: {e.Message}");
            return null;
        }
    }
    
    /// <summary>
    /// Set click sound từ code (nếu cần)
    /// </summary>
    public void SetClickSound(AudioClip clip)
    {
        clickSound = clip;
    }
}

