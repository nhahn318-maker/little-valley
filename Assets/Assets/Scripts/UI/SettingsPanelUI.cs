using UnityEngine;
using UnityEngine.UI;

public class SettingsPanelUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameObject panelRoot;
    [SerializeField] private Button settingsButton;
    [SerializeField] private Button closeButton;
    [SerializeField] private Button saveButton;
    [SerializeField] private ManualSaveButton manualSaveHandler;
    
    [Header("Music Controls")]
    [SerializeField] private Button musicOnButton;
    [SerializeField] private Button musicOffButton;
    
    [Header("Sound Effects")]
    [Tooltip("Sound khi click button (tùy chọn)")]
    [SerializeField] private AudioClip buttonClickSound;
    
    [Tooltip("Fallback: Dùng AudioSource riêng nếu AudioManager không có")]
    [SerializeField] private AudioSource fallbackAudioSource;
    
    // Public properties để CursorHoverManager có thể truy cập
    public GameObject PanelRoot => panelRoot;
    public Button SettingsButton => settingsButton;

    [Header("Behavior")]
    [SerializeField] private bool hidePanelOnStart = true;
    
    private RectTransform settingsButtonRect;

    private void Awake()
    {
        if (panelRoot == null)
            Debug.LogWarning("[SettingsPanelUI] Panel root chưa được gán.");

        if (hidePanelOnStart && panelRoot != null)
            panelRoot.SetActive(false);

        if (settingsButton != null)
        {
            settingsButton.onClick.AddListener(TogglePanel);
            settingsButtonRect = settingsButton.GetComponent<RectTransform>();
        }
        else
            Debug.LogWarning("[SettingsPanelUI] Chưa gán button Settings.");

        if (closeButton != null)
            closeButton.onClick.AddListener(ClosePanel);

        if (saveButton != null)
            saveButton.onClick.AddListener(HandleSaveClicked);
        else
            Debug.LogWarning("[SettingsPanelUI] Chưa gán button Save.");

        if (manualSaveHandler == null)
            manualSaveHandler = GetComponentInChildren<ManualSaveButton>(true);
        
        // Setup music buttons
        SetupMusicButtons();
    }
    
    /// <summary>
    /// Setup music on/off buttons
    /// </summary>
    private void SetupMusicButtons()
    {
        if (musicOnButton != null)
        {
            musicOnButton.onClick.AddListener(OnMusicOnClicked);
        }
        
        if (musicOffButton != null)
        {
            musicOffButton.onClick.AddListener(OnMusicOffClicked);
        }
        
        // Sync với trạng thái hiện tại của AudioManager
        UpdateMusicButtonsState();
    }
    
    /// <summary>
    /// Cập nhật trạng thái của music buttons dựa trên AudioManager
    /// </summary>
    private void UpdateMusicButtonsState()
    {
        bool isMusicMuted = false;
        if (AudioManager.Instance != null)
        {
            isMusicMuted = AudioManager.Instance.IsMusicMuted();
        }
        
        // Nếu music đang tắt (muted), hiển thị musicOff, ẩn musicOn
        // Nếu music đang bật, hiển thị musicOn, ẩn musicOff
        if (musicOnButton != null)
        {
            musicOnButton.gameObject.SetActive(!isMusicMuted);
        }
        
        if (musicOffButton != null)
        {
            musicOffButton.gameObject.SetActive(isMusicMuted);
        }
    }
    
    /// <summary>
    /// Xử lý khi click vào musicOn button (tắt nhạc)
    /// </summary>
    private void OnMusicOnClicked()
    {
        // Phát click sound
        PlayButtonClickSound();
        
        // Tắt nhạc
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.ToggleMusicMute(); // Toggle sẽ mute nhạc
            // Hoặc có thể dùng: AudioManager.Instance.StopBackgroundMusic();
        }
        
        // Đổi button: inactive musicOn, active musicOff
        if (musicOnButton != null)
        {
            musicOnButton.gameObject.SetActive(false);
        }
        
        if (musicOffButton != null)
        {
            musicOffButton.gameObject.SetActive(true);
        }
        
        Debug.Log("[SettingsPanelUI] Đã tắt nhạc nền");
    }
    
    /// <summary>
    /// Xử lý khi click vào musicOff button (bật nhạc)
    /// </summary>
    private void OnMusicOffClicked()
    {
        // Phát click sound
        PlayButtonClickSound();
        
        // Bật nhạc
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.ToggleMusicMute(); // Toggle sẽ unmute nhạc
            // Đảm bảo nhạc đang phát
            if (!AudioManager.Instance.IsMusicPlaying())
            {
                AudioManager.Instance.PlayBackgroundMusic();
            }
        }
        
        // Đổi button: inactive musicOff, active musicOn
        if (musicOffButton != null)
        {
            musicOffButton.gameObject.SetActive(false);
        }
        
        if (musicOnButton != null)
        {
            musicOnButton.gameObject.SetActive(true);
        }
        
        Debug.Log("[SettingsPanelUI] Đã bật nhạc nền");
    }
    
    /// <summary>
    /// Phát click sound cho button
    /// </summary>
    private void PlayButtonClickSound()
    {
        Debug.Log("[SettingsPanelUI] PlayButtonClickSound called");
        
        AudioClip clipToPlay = null;
        
        // Xác định clip nào sẽ phát
        if (buttonClickSound != null)
        {
            clipToPlay = buttonClickSound;
            Debug.Log($"[SettingsPanelUI] Sử dụng custom click sound: {buttonClickSound.name}");
        }
        else
        {
            // Tạo default click sound
            Debug.Log("[SettingsPanelUI] Tạo default click sound...");
            clipToPlay = CreateDefaultClickSound();
            if (clipToPlay == null)
            {
                Debug.LogError("[SettingsPanelUI] Không thể tạo default click sound!");
                return;
            }
        }
        
        // Thử phát qua AudioManager trước
        if (AudioManager.Instance != null)
        {
            // Kiểm tra SFX có bị mute không
            if (AudioManager.Instance.IsSFXMuted())
            {
                Debug.LogWarning("[SettingsPanelUI] SFX đang bị mute!");
                // Thử dùng fallback AudioSource
                PlayWithFallback(clipToPlay);
                return;
            }
            
            Debug.Log($"[SettingsPanelUI] Phát sound qua AudioManager: {clipToPlay.name}");
            AudioManager.Instance.PlaySFX(clipToPlay);
        }
        else
        {
            Debug.LogWarning("[SettingsPanelUI] AudioManager.Instance is null! Dùng fallback AudioSource");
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
            fallbackAudioSource.PlayOneShot(clip);
            Debug.Log($"[SettingsPanelUI] Đã phát sound qua fallback AudioSource: {clip.name}");
        }
        else
        {
            Debug.LogError("[SettingsPanelUI] Không thể phát sound: fallbackAudioSource hoặc clip null!");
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
            
            Debug.Log($"[SettingsPanelUI] Đã tạo default click sound: {samples} samples, {duration}s, {frequency}Hz");
            return clip;
        }
        catch (System.Exception e)
        {
            Debug.LogError($"[SettingsPanelUI] Lỗi khi tạo default click sound: {e.Message}");
            return null;
        }
    }

    private void OnDestroy()
    {
        if (settingsButton != null)
            settingsButton.onClick.RemoveListener(TogglePanel);
        if (closeButton != null)
            closeButton.onClick.RemoveListener(ClosePanel);
        if (saveButton != null)
            saveButton.onClick.RemoveListener(HandleSaveClicked);
        if (musicOnButton != null)
            musicOnButton.onClick.RemoveListener(OnMusicOnClicked);
        if (musicOffButton != null)
            musicOffButton.onClick.RemoveListener(OnMusicOffClicked);
    }

    private void TogglePanel()
    {
        if (panelRoot == null) return;
        bool isOpening = !panelRoot.activeSelf;
        panelRoot.SetActive(isOpening);
        
        // Khi mở panel, sync lại trạng thái music buttons
        if (isOpening)
        {
            UpdateMusicButtonsState();
        }
    }

    private void ClosePanel()
    {
        if (panelRoot == null) return;
        panelRoot.SetActive(false);
    }

    private void HandleSaveClicked()
    {
        if (manualSaveHandler != null)
        {
            manualSaveHandler.TriggerSave();
        }
        else
        {
            Debug.LogWarning("[SettingsPanelUI] Không có ManualSaveButton để gọi save.");
        }
    }
}

