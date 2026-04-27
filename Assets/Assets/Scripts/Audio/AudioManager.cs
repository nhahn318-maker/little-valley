using UnityEngine;

/// <summary>
/// Quản lý âm thanh xuyên suốt game - Background music và Sound Effects
/// Singleton pattern với DontDestroyOnLoad để music không bị dừng khi chuyển scene
/// </summary>
public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }
    
    [Header("Background Music")]
    [Tooltip("AudioSource cho background music")]
    [SerializeField] private AudioSource musicSource;
    
    [Tooltip("Background music clip (sẽ loop tự động)")]
    [SerializeField] private AudioClip backgroundMusic;
    
    [Tooltip("Volume của background music (0-1)")]
    [Range(0f, 1f)]
    [SerializeField] private float musicVolume = 0.7f;
    
    [Header("Sound Effects")]
    [Tooltip("AudioSource cho sound effects")]
    [SerializeField] private AudioSource sfxSource;
    
    [Tooltip("Volume của sound effects (0-1)")]
    [Range(0f, 1f)]
    [SerializeField] private float sfxVolume = 1f;
    
    [Header("Settings")]
    [Tooltip("Tự động play music khi start")]
    [SerializeField] private bool playOnStart = true;
    
    [Tooltip("Fade in khi bắt đầu play music")]
    [SerializeField] private bool fadeInOnStart = true;
    
    [Tooltip("Thời gian fade in (giây)")]
    [SerializeField] private float fadeInDuration = 2f;
    
    private bool isMusicMuted = false;
    private bool isSfxMuted = false;
    private float savedMusicVolume = 0.7f;
    private float savedSfxVolume = 1f;
    
    private void Awake()
    {
        // Singleton pattern - chỉ giữ 1 instance
        if (Instance != null && Instance != this)
        {
            Debug.LogWarning("[AudioManager] Đã có instance khác, destroy duplicate");
            Destroy(gameObject);
            return;
        }
        
        Instance = this;
        DontDestroyOnLoad(gameObject); // Quan trọng: Giữ AudioManager khi chuyển scene
        
        // Tạo AudioSource nếu chưa có
        if (musicSource == null)
        {
            GameObject musicObj = new GameObject("MusicSource");
            musicObj.transform.SetParent(transform);
            musicSource = musicObj.AddComponent<AudioSource>();
            musicSource.loop = true; // Loop music
            musicSource.playOnAwake = false;
        }
        
        if (sfxSource == null)
        {
            GameObject sfxObj = new GameObject("SFXSource");
            sfxObj.transform.SetParent(transform);
            sfxSource = sfxObj.AddComponent<AudioSource>();
            sfxSource.playOnAwake = false;
        }
        
        // Load settings từ PlayerPrefs
        LoadAudioSettings();
    }
    
    private void Start()
    {
        // Apply settings đã load
        ApplyAudioSettings();
        
        // Tự động play music nếu được bật
        if (playOnStart && backgroundMusic != null)
        {
            PlayBackgroundMusic(fadeInOnStart);
        }
    }
    
    /// <summary>
    /// Phát background music
    /// </summary>
    public void PlayBackgroundMusic(bool fadeIn = false)
    {
        if (backgroundMusic == null)
        {
            Debug.LogWarning("[AudioManager] Background music chưa được gán!");
            return;
        }
        
        if (musicSource.clip == backgroundMusic && musicSource.isPlaying)
        {
            Debug.Log("[AudioManager] Music đang phát, không cần play lại");
            return;
        }
        
        musicSource.clip = backgroundMusic;
        musicSource.volume = isMusicMuted ? 0f : musicVolume;
        
        if (fadeIn)
        {
            StartCoroutine(FadeInMusic());
        }
        else
        {
            musicSource.Play();
        }
        
        Debug.Log("[AudioManager] Đã bắt đầu phát background music");
    }
    
    /// <summary>
    /// Dừng background music
    /// </summary>
    public void StopBackgroundMusic(bool fadeOut = false)
    {
        if (fadeOut)
        {
            StartCoroutine(FadeOutMusic());
        }
        else
        {
            musicSource.Stop();
        }
    }
    
    /// <summary>
    /// Phát sound effect một lần
    /// </summary>
    public void PlaySFX(AudioClip clip, float volumeMultiplier = 1f)
    {
        if (clip == null)
        {
            Debug.LogWarning("[AudioManager] AudioClip is null!");
            return;
        }
        
        if (sfxSource == null)
        {
            Debug.LogError("[AudioManager] sfxSource is null! Không thể phát sound.");
            return;
        }
        
        if (isSfxMuted)
        {
            Debug.Log("[AudioManager] SFX đang bị mute, không phát sound");
            return;
        }
        
        float finalVolume = sfxVolume * volumeMultiplier;
        Debug.Log($"[AudioManager] Phát SFX: {clip.name}, volume: {finalVolume}");
        sfxSource.PlayOneShot(clip, finalVolume);
    }
    
    /// <summary>
    /// Phát sound effect với tên (tìm trong dictionary - cần setup trước)
    /// </summary>
    public void PlaySFX(string soundName, float volumeMultiplier = 1f)
    {
        // TODO: Có thể thêm dictionary để map tên -> AudioClip
        Debug.LogWarning($"[AudioManager] PlaySFX by name chưa được implement: {soundName}");
    }
    
    /// <summary>
    /// Set volume của background music
    /// </summary>
    public void SetMusicVolume(float volume)
    {
        musicVolume = Mathf.Clamp01(volume);
        if (!isMusicMuted)
        {
            musicSource.volume = musicVolume;
        }
        SaveAudioSettings();
    }
    
    /// <summary>
    /// Set volume của sound effects
    /// </summary>
    public void SetSFXVolume(float volume)
    {
        sfxVolume = Mathf.Clamp01(volume);
        SaveAudioSettings();
    }
    
    /// <summary>
    /// Toggle mute/unmute background music
    /// </summary>
    public void ToggleMusicMute()
    {
        isMusicMuted = !isMusicMuted;
        
        if (isMusicMuted)
        {
            savedMusicVolume = musicSource.volume;
            musicSource.volume = 0f;
        }
        else
        {
            musicSource.volume = savedMusicVolume;
        }
        
        SaveAudioSettings();
    }
    
    /// <summary>
    /// Toggle mute/unmute sound effects
    /// </summary>
    public void ToggleSFXMute()
    {
        isSfxMuted = !isSfxMuted;
        SaveAudioSettings();
    }
    
    /// <summary>
    /// Fade in music
    /// </summary>
    private System.Collections.IEnumerator FadeInMusic()
    {
        musicSource.volume = 0f;
        musicSource.Play();
        
        float elapsed = 0f;
        float targetVolume = isMusicMuted ? 0f : musicVolume;
        
        while (elapsed < fadeInDuration)
        {
            elapsed += Time.deltaTime;
            musicSource.volume = Mathf.Lerp(0f, targetVolume, elapsed / fadeInDuration);
            yield return null;
        }
        
        musicSource.volume = targetVolume;
    }
    
    /// <summary>
    /// Fade out music
    /// </summary>
    private System.Collections.IEnumerator FadeOutMusic()
    {
        float startVolume = musicSource.volume;
        float elapsed = 0f;
        
        while (elapsed < fadeInDuration)
        {
            elapsed += Time.deltaTime;
            musicSource.volume = Mathf.Lerp(startVolume, 0f, elapsed / fadeInDuration);
            yield return null;
        }
        
        musicSource.volume = 0f;
        musicSource.Stop();
    }
    
    /// <summary>
    /// Load audio settings từ PlayerPrefs
    /// </summary>
    private void LoadAudioSettings()
    {
        musicVolume = PlayerPrefs.GetFloat("MusicVolume", 0.7f);
        sfxVolume = PlayerPrefs.GetFloat("SFXVolume", 1f);
        isMusicMuted = PlayerPrefs.GetInt("MusicMuted", 0) == 1;
        isSfxMuted = PlayerPrefs.GetInt("SFXMuted", 0) == 1;
    }
    
    /// <summary>
    /// Save audio settings vào PlayerPrefs
    /// </summary>
    private void SaveAudioSettings()
    {
        PlayerPrefs.SetFloat("MusicVolume", musicVolume);
        PlayerPrefs.SetFloat("SFXVolume", sfxVolume);
        PlayerPrefs.SetInt("MusicMuted", isMusicMuted ? 1 : 0);
        PlayerPrefs.SetInt("SFXMuted", isSfxMuted ? 1 : 0);
        PlayerPrefs.Save();
    }
    
    /// <summary>
    /// Apply audio settings đã load
    /// </summary>
    private void ApplyAudioSettings()
    {
        if (musicSource != null)
        {
            musicSource.volume = isMusicMuted ? 0f : musicVolume;
        }
    }
    
    /// <summary>
    /// Thay đổi background music (dùng khi chuyển scene khác nhau)
    /// </summary>
    public void ChangeBackgroundMusic(AudioClip newMusic, bool fadeTransition = true)
    {
        if (newMusic == null || newMusic == backgroundMusic)
            return;
        
        if (fadeTransition && musicSource.isPlaying)
        {
            StartCoroutine(TransitionMusic(newMusic));
        }
        else
        {
            backgroundMusic = newMusic;
            PlayBackgroundMusic(fadeInOnStart);
        }
    }
    
    /// <summary>
    /// Transition giữa 2 bài nhạc với fade
    /// </summary>
    private System.Collections.IEnumerator TransitionMusic(AudioClip newMusic)
    {
        // Fade out nhạc cũ
        float startVolume = musicSource.volume;
        float elapsed = 0f;
        
        while (elapsed < fadeInDuration / 2f)
        {
            elapsed += Time.deltaTime;
            musicSource.volume = Mathf.Lerp(startVolume, 0f, elapsed / (fadeInDuration / 2f));
            yield return null;
        }
        
        // Đổi nhạc
        backgroundMusic = newMusic;
        musicSource.clip = newMusic;
        
        // Fade in nhạc mới
        musicSource.Play();
        elapsed = 0f;
        float targetVolume = isMusicMuted ? 0f : musicVolume;
        
        while (elapsed < fadeInDuration / 2f)
        {
            elapsed += Time.deltaTime;
            musicSource.volume = Mathf.Lerp(0f, targetVolume, elapsed / (fadeInDuration / 2f));
            yield return null;
        }
        
        musicSource.volume = targetVolume;
    }
    
    // Public getters
    public float GetMusicVolume() => musicVolume;
    public float GetSFXVolume() => sfxVolume;
    public bool IsMusicMuted() => isMusicMuted;
    public bool IsSFXMuted() => isSfxMuted;
    public bool IsMusicPlaying() => musicSource != null && musicSource.isPlaying;
}

