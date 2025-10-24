using System;
using UnityEngine;

public class WeatherManager : MonoBehaviour {
    public static WeatherManager Instance { get; private set; }

    // Tham chiếu đồng hồ game để tính ngày/giờ mưa
    [SerializeField] private DayAndNightManager dayNight;

    // Hệ hạt mưa để bật/tắt theo thời tiết
    [SerializeField] private ParticleSystem rainParticles;

    // Tham chiếu TileMapManager để khi mưa bắt đầu có thể “tưới toàn bản đồ”
    [SerializeField] private TileMapManager tileMapManager;

    [SerializeField] private bool useTwoDayCycle = true;
    [Range(0, 100)][SerializeField] private int rainChancePercent = 35;
    [Range(0, 24)] public float startHour = 13f;
    [Range(0, 24)] public float endHour = 19f;
    public float maxEmission = 250f;
    public float emissionLerpSpeed = 3f;
    [SerializeField] private int worldSeed = 123456;

    private bool _isRainingNow;
    private float _targetEmission;
    private float _currentEmission;
    private int _cachedDayIndex = int.MinValue;
    private bool _shouldRainToday;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;

        // Tự tìm tham chiếu nếu chưa kéo vào Inspector
        if (dayNight == null) dayNight = FindObjectOfType<DayAndNightManager>();
        if (rainParticles == null) rainParticles = GetComponentInChildren<ParticleSystem>();
        if (tileMapManager == null) tileMapManager = FindObjectOfType<TileMapManager>();
    }

    private void Start()
    {
        // Khởi động ở trạng thái tạnh mưa
        ApplyEmission(0f, true);
        // Xác định “hôm nay có mưa không” theo chu kỳ/xác suất
        EvaluateTodayOnce();
    }

    private void Update()
    {
        if (dayNight == null || rainParticles == null) return;

        // Khi sang ngày mới thì đánh giá lại hôm nay có mưa không
        int dayIndex = GetCurrentGameDayIndex();
        if (dayIndex != _cachedDayIndex) EvaluateTodayOnce();

        // Chỉ cho mưa trong khung giờ quy định
        float h = GetCurrentHour();
        bool withinWindow = IsWithinWindow(h, startHour, endHour);
        bool shouldRainNow = _shouldRainToday && withinWindow;

        // Khi trạng thái chuyển từ tạnh → mưa: tăng emission và “tưới toàn bản đồ” một lần
        if (shouldRainNow != _isRainingNow)
        {
            _isRainingNow = shouldRainNow;
            if (_isRainingNow)
            {
                float vary = 0.75f + 0.25f * Mathf.PerlinNoise(dayIndex * 0.31f, h * 0.07f);
                _targetEmission = maxEmission * vary;

                // Gọi watering toàn map (Soil → WetSoil, Planted → watered = true)
                if (tileMapManager != null) tileMapManager.WetAllByRain();
            }
            else
            {
                _targetEmission = 0f;
            }
        }

        // Chuyển mượt cường độ mưa
        _currentEmission = Mathf.Lerp(_currentEmission, _targetEmission, Time.deltaTime * emissionLerpSpeed);
        ApplyEmission(_currentEmission, false);
    }

    private void EvaluateTodayOnce()
    {
        _cachedDayIndex = GetCurrentGameDayIndex();

        // Chế độ “2 ngày mưa 1 lần”: dùng index ngày chẵn/lẻ
        if (useTwoDayCycle)
        {
            _shouldRainToday = (_cachedDayIndex % 2 == 0);
        }
        else
        {
            // Chế độ xác suất: dùng seed cố định để kết quả ổn định giữa các lần chạy
            var rng = new System.Random(worldSeed ^ _cachedDayIndex);
            _shouldRainToday = rng.Next(0, 100) < rainChancePercent;
        }
    }

    private int GetCurrentGameDayIndex()
    {
        double abs = dayNight.GetGameSecondsAbsolute();
        return Mathf.FloorToInt((float)(abs / 86400.0));
    }

    private float GetCurrentHour()
    {
        float secOfDay = dayNight.GetGameSecondsOfDay();
        return secOfDay / 3600f;
    }

    private static bool IsWithinWindow(float hour, float start, float end)
    {
        if (Mathf.Approximately(start, end)) return false;
        if (start < end) return hour >= start && hour < end;
        return hour >= start || hour < end; // khung giờ qua nửa đêm
    }

    private void ApplyEmission(float value, bool instant)
    {
        var emission = rainParticles.emission;
        var rate = emission.rateOverTime;
        rate.constant = value;
        emission.rateOverTime = rate;

        if (instant)
        {
            if (value > 0f && !rainParticles.isPlaying) rainParticles.Play(true);
            if (value <= 0f && rainParticles.isPlaying)
                rainParticles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        }
        else
        {
            if (value > 0f && !rainParticles.isPlaying) rainParticles.Play();
            if (value <= 0.01f && rainParticles.isPlaying)
                rainParticles.Stop(true, ParticleSystemStopBehavior.StopEmitting);
        }
    }

    public bool IsRaining() => _isRainingNow;
    public bool WillRainToday() => _shouldRainToday;
    public int TodayIndex() => _cachedDayIndex;
}
