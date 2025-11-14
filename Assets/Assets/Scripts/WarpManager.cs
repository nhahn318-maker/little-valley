using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class WarpManager : MonoBehaviour {
    public static WarpManager Instance { get; private set; }

    [Header("Refs")]
    public LocationManager loc;
    public Transform player;
    public CameraFollowClamp2D cameraFollow;
    public CanvasGroup fade;

    [Header("FX & Guard")]
    public float fadeTime = 0.15f;
    public float reenterBlockTime = 0.35f;   // khóa cửa tạm thời sau warp

    private float _unblockAt = 0f;
    private readonly Dictionary<string, WarpSpawnAnchor> _anchors = new();

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        CacheAnchors();
    }

    void CacheAnchors()
    {
        _anchors.Clear();
        var found = FindObjectsOfType<WarpSpawnAnchor>(true);
        foreach (var anchor in found)
            RegisterAnchor(anchor);
    }

    public void RegisterAnchor(WarpSpawnAnchor anchor)
    {
        if (anchor == null || string.IsNullOrEmpty(anchor.locationId)) return;
        _anchors[anchor.locationId] = anchor;
    }

    public void UnregisterAnchor(WarpSpawnAnchor anchor)
    {
        if (anchor == null || string.IsNullOrEmpty(anchor.locationId)) return;
        if (_anchors.TryGetValue(anchor.locationId, out var current) && current == anchor)
            _anchors.Remove(anchor.locationId);
    }

    public bool IsBlocked() => Time.unscaledTime < _unblockAt;
    private void BlockFor(float seconds) => _unblockAt = Time.unscaledTime + seconds;

    public void Warp(string locationId, string anchorId, Vector3 fallbackPos, bool keepCurrentLocationActive = false, string keepLocationOverride = null)
    {
        if (IsBlocked()) return; // đang khóa: bỏ qua
        StartCoroutine(CoWarp(locationId, anchorId, fallbackPos, keepCurrentLocationActive, keepLocationOverride));
    }

    IEnumerator CoWarp(string locationId, string anchorId, Vector3 fallbackPos, bool keepCurrentLocationActive, string keepLocationOverride)
    {
        if (fade) yield return CoFade(1f);

        if (!string.IsNullOrEmpty(anchorId) && _anchors.TryGetValue(anchorId, out var anchor) && anchor != null)
            fallbackPos = anchor.transform.position;

        var rb = player.GetComponent<Rigidbody2D>();
        var pcl = player.GetComponent<Collider2D>();
        var movement = player.GetComponent<PlayerMovement>();
        if (rb) rb.velocity = Vector2.zero;
        if (pcl) pcl.enabled = false;

        // 1) Bật map đích
        string previousId = loc.currentId;
        List<string> extra = null;
        if (keepCurrentLocationActive && !string.IsNullOrEmpty(previousId))
        {
            extra ??= new List<string>();
            extra.Add(previousId);
        }
        if (!string.IsNullOrEmpty(keepLocationOverride))
        {
            extra ??= new List<string>();
            if (!extra.Contains(keepLocationOverride))
                extra.Add(keepLocationOverride);
        }
        loc.SetActive(locationId, extra?.ToArray());

        // 2) Đặt player (ưu tiên Rigidbody để sync physics)
        if (rb) rb.position = fallbackPos; else player.position = fallbackPos;
        Physics2D.SyncTransforms();

        // 3) Cập nhật nguồn bounds & snap camera ngay
        if (cameraFollow)
        {
            var toRoot = loc.GetRoot(locationId);

            // Ưu tiên collider viền map; nếu không có thì lấy Tilemap Ground (điều chỉnh theo project của bạn)
            var col = toRoot ? toRoot.GetComponentInChildren<CompositeCollider2D>(true) as Collider2D : null;
            var tm = toRoot ? toRoot.GetComponentInChildren<Tilemap>(true) : null;

            bool prevSmooth = cameraFollow.useSmoothDamp;
            cameraFollow.useSmoothDamp = false;                // tắt mượt đúng frame snap
            cameraFollow.SetBoundsSources(col, tm, toRoot ? toRoot.transform : null);
            cameraFollow.RebuildAndSnap();                     // lấy bounds mới + clamp + đặt đúng
            cameraFollow.useSmoothDamp = prevSmooth;           // trả lại cấu hình
        }

        if (pcl) pcl.enabled = true;
        if (movement) movement.LockInput(0.2f);

        // 4) Khóa tái nhập cửa một nhịp để chặn loop
        BlockFor(reenterBlockTime);

        if (fade) yield return CoFade(0f);
    }

    IEnumerator CoFade(float to)
    {
        if (!fade) yield break;
        float from = fade.alpha, t = 0f;
        while (t < fadeTime)
        {
            t += Time.unscaledDeltaTime;
            fade.alpha = Mathf.Lerp(from, to, t / fadeTime);
            yield return null;
        }
        fade.alpha = to;
    }
}
