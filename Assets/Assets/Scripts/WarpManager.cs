using System.Collections;
using UnityEngine;
using UnityEngine.Tilemaps;

public class WarpManager : MonoBehaviour {
    [Header("Refs")]
    public LocationManager loc;
    public Transform player;
    public CameraFollowClamp2D cameraFollow;
    public CanvasGroup fade;

    [Header("FX & Guard")]
    public float fadeTime = 0.15f;
    public float reenterBlockTime = 0.35f;   // khóa cửa tạm thời sau warp

    private float _unblockAt = 0f;

    public bool IsBlocked() => Time.unscaledTime < _unblockAt;
    private void BlockFor(float seconds) => _unblockAt = Time.unscaledTime + seconds;

    public void Warp(string toLocationId, Vector3 targetPos)
    {
        if (IsBlocked()) return; // đang khóa: bỏ qua
        StartCoroutine(CoWarp(toLocationId, targetPos));
    }

    IEnumerator CoWarp(string toId, Vector3 pos)
    {
        if (fade) yield return CoFade(1f);

        var rb = player.GetComponent<Rigidbody2D>();
        var pcl = player.GetComponent<Collider2D>();
        if (rb) rb.velocity = Vector2.zero;
        if (pcl) pcl.enabled = false;

        // 1) Bật map đích
        loc.SetActive(toId);

        // 2) Đặt player (ưu tiên Rigidbody để sync physics)
        if (rb) rb.position = pos; else player.position = pos;
        Physics2D.SyncTransforms();

        // 3) Cập nhật nguồn bounds & snap camera ngay
        if (cameraFollow)
        {
            var toRoot = loc.GetRoot(toId);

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
