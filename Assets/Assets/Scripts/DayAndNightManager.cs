using System;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

public class DayAndNightManager : MonoBehaviour {
    [Header("UI")]
    [SerializeField] private Text textTimeInGame;

    [Header("Time Scale")]
    [Tooltip("1 giây thật = dayMultiplayer giây trong game. Ví dụ 500 nghĩa là 1s thật = ~8.3 phút game.")]
    [SerializeField] private float dayMultiplayer = 500f;

    [Header("Lighting")]
    [SerializeField] private Light2D light2D;
    [SerializeField] private Gradient gradient;

    /// <summary>
    /// GameTime tuyệt đối (giây) = UnixNow (giây) * dayMultiplayer.
    /// Dùng giá trị này để đo chênh lệch thời gian trong game, bền vững qua phiên chơi.
    /// </summary>
    public double GetGameSecondsAbsolute()
    {
        long unixNow = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        return unixNow * (double)dayMultiplayer;
    }

    /// <summary>
    /// Trả về số giây trong ngày game hiện tại (0..86399)
    /// </summary>
    public float GetGameSecondsOfDay()
    {
        // Lấy clock game tuyệt đối rồi modulo 1 ngày
        double gameAbs = GetGameSecondsAbsolute();
        double secInDay = gameAbs % 86400.0;
        if (secInDay < 0) secInDay += 86400.0;
        return (float)secInDay;
    }

    private void Update()
    {
        // Tính HH:mm trong 1 ngày game dựa trên đồng hồ game tuyệt đối
        float secondsOfDay = GetGameSecondsOfDay();

        int gameHours = Mathf.FloorToInt(secondsOfDay / 3600f);
        int gameMinutes = Mathf.FloorToInt((secondsOfDay % 3600f) / 60f);
        if (textTimeInGame != null)
            textTimeInGame.text = $"{gameHours:00}:{gameMinutes:00}";

        // Đổi màu ánh sáng theo tiến trình ngày (0..1)
        if (light2D != null && gradient != null)
            light2D.color = gradient.Evaluate(secondsOfDay / 86400f);

        // Gợi ý khung giờ:
        // 20h - 3h: tối   | 3h - 6h: rạng sáng
        // 6h  - 17h: ban ngày | 17h - 20h: hoàng hôn
    }

    public float DayMultiplayer => dayMultiplayer;
}
