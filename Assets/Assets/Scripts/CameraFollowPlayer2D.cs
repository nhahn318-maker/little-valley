using UnityEngine;
using UnityEngine.Tilemaps;

[RequireComponent(typeof(Camera))]
public class CameraFollowClamp2D : MonoBehaviour {
    [Header("Follow")]
    public Transform target;
    public Vector3 offset = new Vector3(0, 0, -10);

    [Header("Nguồn bounds (ưu tiên theo thứ tự)")]
    public Collider2D worldCollider;   // VD: CompositeCollider2D viền map
    public Tilemap masterTilemap;      // VD: Ground
    public Transform boundsRoot;       // VD: Map1 (gom tất cả Renderer con)
    public Bounds manualBounds;        // Fallback: điền tay (world-space)

    [Header("Clamp tuning (dương = chừa mép, âm = ép sát)")]
    public Vector2 clampPadding = Vector2.zero; // X: ngang, Y: dọc

    [Header("Mượt chuyển động (tuỳ chọn)")]
    public bool useSmoothDamp = true;
    [Range(0.01f, 1.0f)] public float smoothTime = 0.15f;
    public float maxSpeed = Mathf.Infinity;

    private Camera cam;
    private Bounds worldBounds;
    private bool hasBounds;
    private Vector3 smoothVel;

    void Awake()
    {
        cam = GetComponent<Camera>();
        RebuildBounds();
    }

    /// <summary>
    /// Gọi lại hàm này sau khi bạn đổi map, bật/tắt layer, CompressBounds, v.v.
    /// </summary>
    public void RebuildBounds()
    {
        hasBounds = false;

        // 1) Ưu tiên collider vì ổn định theo biên di chuyển thực tế
        if (worldCollider != null)
        {
            worldBounds = worldCollider.bounds;
            hasBounds = true;
            return;
        }

        // 2) Lấy đúng bounds theo 1 tilemap gốc (Ground) để khít lưới
        if (masterTilemap != null)
        {
            worldBounds = TilemapWorldBounds(masterTilemap);
            hasBounds = true;
            return;
        }

        // 3) Gom tất cả Renderer con của Map1 (CHỈ renderer đang active + enabled)
        if (boundsRoot != null)
        {
            var renderers = boundsRoot.GetComponentsInChildren<Renderer>(true);
            bool inited = false;
            Bounds b = new Bounds();

            foreach (var r in renderers)
            {
                // BỎ QUA renderer thuộc object đang tắt hoặc renderer bị disable
                if (!r.gameObject.activeInHierarchy || !r.enabled) continue;

                if (!inited) { b = r.bounds; inited = true; }
                else b.Encapsulate(r.bounds);
            }

            if (inited)
            {
                worldBounds = b;
                hasBounds = true;
                return;
            }
        }


        // 4) Thủ công
        if (manualBounds.size != Vector3.zero)
        {
            worldBounds = manualBounds;
            hasBounds = true;
        }
    }

    void LateUpdate()
    {
        if (!target) return;

        // Vị trí mong muốn
        Vector3 desired = target.position + offset;
        desired.z = offset.z;

        // Làm mượt tuỳ chọn
        Vector3 pos = useSmoothDamp
            ? Vector3.SmoothDamp(transform.position, desired, ref smoothVel, smoothTime, maxSpeed)
            : desired;

        // Clamp nếu có bounds và camera ortho
        if (hasBounds && cam.orthographic)
        {
            float halfH = cam.orthographicSize;
            float halfW = halfH * cam.aspect;

            // Bù mép (âm = ép sát thêm; dương = chừa mép)
            float padX = clampPadding.x;
            float padY = clampPadding.y;

            // Map nhỏ hơn khung nhìn? → cố định giữa theo trục đó
            bool tooNarrow = worldBounds.size.x <= (halfW * 2f + Mathf.Abs(padX) * 2f);
            bool tooShort = worldBounds.size.y <= (halfH * 2f + Mathf.Abs(padY) * 2f);

            float minX = worldBounds.min.x + halfW + padX;
            float maxX = worldBounds.max.x - halfW - padX;
            float minY = worldBounds.min.y + halfH + padY;
            float maxY = worldBounds.max.y - halfH - padY;

            pos.x = tooNarrow ? worldBounds.center.x : Mathf.Clamp(pos.x, minX, maxX);
            pos.y = tooShort ? worldBounds.center.y : Mathf.Clamp(pos.y, minY, maxY);
        }

        transform.position = pos;
    }

    // --- Helpers ---
    private static Bounds TilemapWorldBounds(Tilemap tm)
    {
        Bounds lb = tm.localBounds; // local-space
        Vector3 worldCenter = tm.transform.TransformPoint(lb.center);
        Vector3 worldSize = Vector3.Scale(lb.size, tm.transform.lossyScale);
        return new Bounds(worldCenter, worldSize);
    }

#if UNITY_EDITOR
    void OnValidate()
    {
        if (cam == null) cam = GetComponent<Camera>();
    }
#endif

    public void SnapToTarget()
    {
        if (!target) return;
        // reset vận tốc mượt để không kéo lại vị trí cũ
        smoothVel = Vector3.zero;

        Vector3 pos = target.position + offset;
        pos.z = offset.z;

        // áp clamp bằng bounds mới (nếu có)
        if (hasBounds && cam.orthographic)
        {
            float halfH = cam.orthographicSize;
            float halfW = halfH * cam.aspect;
            float padX = clampPadding.x, padY = clampPadding.y;

            bool tooNarrow = worldBounds.size.x <= (halfW * 2f + Mathf.Abs(padX) * 2f);
            bool tooShort = worldBounds.size.y <= (halfH * 2f + Mathf.Abs(padY) * 2f);

            float minX = worldBounds.min.x + halfW + padX;
            float maxX = worldBounds.max.x - halfW - padX;
            float minY = worldBounds.min.y + halfH + padY;
            float maxY = worldBounds.max.y - halfH - padY;

            pos.x = tooNarrow ? worldBounds.center.x : Mathf.Clamp(pos.x, minX, maxX);
            pos.y = tooShort ? worldBounds.center.y : Mathf.Clamp(pos.y, minY, maxY);
        }

        transform.position = pos;
    }

    /// <summary>Gọi khi bạn đổi location/map để lấy bounds mới rồi “snap”.</summary>
    public void RebuildAndSnap()
    {
        RebuildBounds();
        SnapToTarget();
    }

    public void SetBoundsSources(Collider2D col, Tilemap tm, Transform root)
{
    worldCollider = col;
    masterTilemap = tm;
    boundsRoot   = root;
}

}
