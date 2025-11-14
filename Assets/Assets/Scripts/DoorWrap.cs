using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Collider2D))]
public class DoorWarp : MonoBehaviour {
    [Header("Warp")]
    [Tooltip("ID location trong LocationManager sẽ được bật khi warp")]
    public string targetLocationId;   // ví dụ: "HomeMap", "CoopInside"
    [Tooltip("ID anchor được WarpManager dùng để tìm vị trí spawn. Trống = dùng spawnPoint/fallback")]
    public string anchorId;
    public Transform spawnPoint;
    public bool pressToUse = false;   // false = chạm là vào
    public KeyCode key = KeyCode.W;
    [Range(0f, 1f)] public float preWarpDelay = 0.2f; // thời gian mở cửa trước khi warp
    [Tooltip("Bật location mới nhưng giữ nguyên location hiện tại (dùng cho các phòng bên trong)")]
    public bool keepCurrentLocationActive = false;
    [Tooltip("Luôn giữ thêm location này (ví dụ HomeMap) bất kể đang đứng ở đâu.")]
    public string keepLocationIdOverride;

    [Header("Visual (một sprite mở)")]
    public GameObject doorOpen;       // chỉ cần 1, mặc định Inactive
    public bool autoCloseOnExit = true;

    private WarpManager wm;
    private bool _pending;            // đang chờ delay để warp
    private Collider2D _col;

    void Awake()
    {
        wm = FindFirstObjectByType<WarpManager>();
        _col = GetComponent<Collider2D>();
        _col.isTrigger = true;
        if (doorOpen) doorOpen.SetActive(false);
    }

    void OnEnable()
    {
        _pending = false;
        if (doorOpen) doorOpen.SetActive(false);
        if (_col) _col.enabled = true;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        // Hiện cửa mở ngay khi tới gần
        if (doorOpen) doorOpen.SetActive(true);

        if (wm == null || wm.IsBlocked()) return;
        if (!pressToUse) StartWarp();
    }

    void OnTriggerStay2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        if (wm == null || wm.IsBlocked()) return;

        if (pressToUse && Input.GetKeyDown(key))
            StartWarp();
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        if (autoCloseOnExit && !_pending && doorOpen) doorOpen.SetActive(false);
    }

    void StartWarp()
    {
        if (_pending || wm == null) return;
        _pending = true;

        // Tạm tắt collider cửa để không nhận thêm trigger trong lúc chờ
        if (_col) _col.enabled = false;

        StartCoroutine(CoWarpAfterDelay());
    }

    IEnumerator CoWarpAfterDelay()
    {
        // Chờ unscaled để không bị ảnh hưởng bởi fade/timescale
        float end = Time.unscaledTime + preWarpDelay;
        while (Time.unscaledTime < end) yield return null;

        // Gọi warp
        Vector3 fallbackPos = spawnPoint ? spawnPoint.position : transform.position;
        wm.Warp(targetLocationId,
            string.IsNullOrEmpty(anchorId) ? targetLocationId : anchorId,
            fallbackPos,
            keepCurrentLocationActive,
            keepLocationIdOverride);

        // Tắt lại hình "mở" ngay sau khi gọi warp
        if (doorOpen) doorOpen.SetActive(false);

        // Mở collider sau 0.35s (khớp guard mặc định trong WarpManager)
        yield return new WaitForSecondsRealtime(0.35f);
        if (_col) _col.enabled = true;
        _pending = false;
    }
}
