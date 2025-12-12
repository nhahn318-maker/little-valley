using UnityEngine;
using UnityEngine.Tilemaps;

[System.Serializable]
public class MapBoundsConfig
{
    [Tooltip("Tên của map bounds (để dễ nhận biết)")]
    public string name = "Map Bounds";
    
    [Tooltip("Collider2D viền map (ưu tiên cao nhất)")]
    public Collider2D worldCollider;
    
    [Tooltip("Tilemap Ground của map")]
    public Tilemap masterTilemap;
    
    [Tooltip("Root Transform chứa tất cả renderers của map")]
    public Transform boundsRoot;
    
    [Tooltip("Bounds thủ công (world-space) - chỉ dùng khi không có các nguồn khác")]
    public Bounds manualBounds;
}

[RequireComponent(typeof(Camera))]
public class CameraFollowPlayer2D : MonoBehaviour {
    [Header("Follow")]
    public Transform target;
    public Vector3 offset = new Vector3(0, 0, -10);

    [Header("Nguồn bounds (ưu tiên theo thứ tự) - Dùng khi không dùng Multiple Bounds")]
    public Collider2D worldCollider;   // VD: CompositeCollider2D viền map
    public Tilemap masterTilemap;      // VD: Ground
    public Transform boundsRoot;       // VD: Map1 (gom tất cả Renderer con)
    public Bounds manualBounds;        // Fallback: điền tay (world-space)

    [Header("Multiple Map Bounds (Tùy chọn)")]
    [Tooltip("True: Dùng danh sách bounds. False: Dùng bounds đơn lẻ ở trên")]
    public bool useMultipleBounds = false;
    
    [Tooltip("Danh sách các map bounds (tối đa 3 maps)")]
    public MapBoundsConfig[] mapBoundsConfigs = new MapBoundsConfig[3];
    
    [Tooltip("Chỉ số bounds hiện tại đang dùng (0, 1, hoặc 2)")]
    [Range(0, 2)]
    public int currentBoundsIndex = 0;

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
    }
    
    void Start()
    {
        // Tự động tìm bounds phù hợp dựa trên location hiện tại khi start game
        if (useMultipleBounds && mapBoundsConfigs != null && mapBoundsConfigs.Length > 0)
        {
            AutoFindBoundsFromLocation();
        }
        
        RebuildBounds();
    }
    
    /// <summary>
    /// Tự động tìm bounds phù hợp dựa trên location hiện tại (gọi khi start game)
    /// </summary>
    private void AutoFindBoundsFromLocation()
    {
        var locManager = FindObjectOfType<LocationManager>();
        if (locManager == null) return;
        
        string currentLocationId = locManager.currentId;
        if (string.IsNullOrEmpty(currentLocationId)) return;
        
        // Tìm bounds config phù hợp với location hiện tại
        for (int i = 0; i < mapBoundsConfigs.Length; i++)
        {
            var config = mapBoundsConfigs[i];
            if (config == null) continue;
            
            // Kiểm tra theo tên
            if (!string.IsNullOrEmpty(config.name) && 
                (config.name.Contains(currentLocationId) || currentLocationId.Contains(config.name)))
            {
                currentBoundsIndex = i;
                Debug.Log($"[CameraFollowPlayer2D] Tự động chọn bounds index {i} ('{config.name}') cho location '{currentLocationId}'");
                return;
            }
            
            // Kiểm tra theo boundsRoot
            var locationRoot = locManager.GetRoot(currentLocationId);
            if (locationRoot != null && config.boundsRoot != null && config.boundsRoot == locationRoot.transform)
            {
                currentBoundsIndex = i;
                Debug.Log($"[CameraFollowPlayer2D] Tự động chọn bounds index {i} ('{config.name}') cho location '{currentLocationId}'");
                return;
            }
        }
        
        // Nếu không tìm thấy, dùng index 0 (map ngoài) làm mặc định
        if (currentBoundsIndex < 0 || currentBoundsIndex >= mapBoundsConfigs.Length || mapBoundsConfigs[currentBoundsIndex] == null)
        {
            currentBoundsIndex = 0;
            Debug.Log($"[CameraFollowPlayer2D] Không tìm thấy bounds phù hợp, dùng index 0 làm mặc định");
        }
    }

    /// <summary>
    /// Gọi lại hàm này sau khi bạn đổi map, bật/tắt layer, CompressBounds, v.v.
    /// </summary>
    public void RebuildBounds()
    {
        hasBounds = false;

        // Nếu dùng multiple bounds, lấy từ config hiện tại
        if (useMultipleBounds && mapBoundsConfigs != null && mapBoundsConfigs.Length > 0)
        {
            if (currentBoundsIndex >= 0 && currentBoundsIndex < mapBoundsConfigs.Length)
            {
                var config = mapBoundsConfigs[currentBoundsIndex];
                if (config != null)
                {
                    if (RebuildBoundsFromConfig(config))
                        return;
                }
            }
        }

        // Fallback: Dùng bounds đơn lẻ (backward compatibility)
        RebuildBoundsSingle();
    }

    /// <summary>
    /// Rebuild bounds từ một config cụ thể
    /// </summary>
    private bool RebuildBoundsFromConfig(MapBoundsConfig config)
    {
        // 1) Ưu tiên collider vì ổn định theo biên di chuyển thực tế
        // Kiểm tra collider có active và enabled không (chỉ dùng bounds khi collider active)
        if (config.worldCollider != null)
        {
            // Chỉ dùng bounds nếu collider đang active trong hierarchy
            if (config.worldCollider.gameObject.activeInHierarchy && config.worldCollider.enabled)
            {
                worldBounds = config.worldCollider.bounds;
                hasBounds = true;
                Debug.Log($"[CameraFollowPlayer2D] Đã set bounds từ worldCollider '{config.worldCollider.name}': center={worldBounds.center}, size={worldBounds.size}");
                return true;
            }
            else
            {
                Debug.LogWarning($"[CameraFollowPlayer2D] worldCollider '{config.worldCollider.name}' không active hoặc disabled. activeInHierarchy={config.worldCollider.gameObject.activeInHierarchy}, enabled={config.worldCollider.enabled}");
            }
            // Nếu collider không active, bỏ qua và thử nguồn khác
        }

        // 2) Lấy đúng bounds theo 1 tilemap gốc (Ground) để khít lưới
        if (config.masterTilemap != null)
        {
            worldBounds = TilemapWorldBounds(config.masterTilemap);
            hasBounds = true;
            return true;
        }

        // 3) Gom tất cả Renderer con của boundsRoot (CHỈ renderer đang active + enabled)
        if (config.boundsRoot != null)
        {
            var renderers = config.boundsRoot.GetComponentsInChildren<Renderer>(true);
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
                return true;
            }
        }

        // 4) Thủ công
        if (config.manualBounds.size != Vector3.zero)
        {
            worldBounds = config.manualBounds;
            hasBounds = true;
            return true;
        }

        return false;
    }

    /// <summary>
    /// Rebuild bounds từ các field đơn lẻ (backward compatibility)
    /// </summary>
    private void RebuildBoundsSingle()
    {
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

            float oldX = pos.x;
            float oldY = pos.y;
            
            pos.x = tooNarrow ? worldBounds.center.x : Mathf.Clamp(pos.x, minX, maxX);
            pos.y = tooShort ? worldBounds.center.y : Mathf.Clamp(pos.y, minY, maxY);
            
            // Debug log nếu camera bị clamp hoặc bounds có vấn đề
            if (Mathf.Abs(oldX - pos.x) > 0.01f || Mathf.Abs(oldY - pos.y) > 0.01f || 
                (target != null && !worldBounds.Contains(new Vector3(target.position.x, target.position.y, 0))))
            {
                Debug.Log($"[CameraFollowPlayer2D] Bounds info: center={worldBounds.center}, size={worldBounds.size}, min={worldBounds.min}, max={worldBounds.max}");
                Debug.Log($"[CameraFollowPlayer2D] Clamp range: X=[{minX:F2}, {maxX:F2}], Y=[{minY:F2}, {maxY:F2}]");
                if (target != null)
                {
                    bool containsPlayer = worldBounds.Contains(new Vector3(target.position.x, target.position.y, 0));
                    Debug.Log($"[CameraFollowPlayer2D] Player position: {target.position}, Bounds contains player: {containsPlayer}");
                }
            }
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

    public void SnapToTarget()
    {
        if (!target) 
        {
            Debug.LogWarning("[CameraFollowPlayer2D] Target is null, cannot snap camera!");
            return;
        }
        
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
        Debug.Log($"[CameraFollowPlayer2D] Snapped camera to position: {pos}, Target position: {target.position}");
    }

    /// <summary>
    /// Force snap camera đến một vị trí cụ thể (dùng khi target chưa được set)
    /// </summary>
    public void SnapToPosition(Vector3 worldPosition)
    {
        // reset vận tốc mượt để không kéo lại vị trí cũ
        smoothVel = Vector3.zero;

        Vector3 pos = worldPosition + offset;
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
        Debug.Log($"[CameraFollowPlayer2D] Force snapped camera to position: {pos}");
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

    /// <summary>
    /// Chuyển sang map bounds theo index (0, 1, hoặc 2)
    /// </summary>
    public void SwitchToBounds(int index)
    {
        if (!useMultipleBounds)
        {
            Debug.LogWarning("[CameraFollowPlayer2D] useMultipleBounds = false, không thể chuyển bounds!");
            return;
        }

        if (mapBoundsConfigs == null || index < 0 || index >= mapBoundsConfigs.Length)
        {
            Debug.LogError($"[CameraFollowPlayer2D] Index {index} không hợp lệ! Chỉ số hợp lệ: 0-{mapBoundsConfigs?.Length - 1 ?? 0}");
            return;
        }

        if (mapBoundsConfigs[index] == null)
        {
            Debug.LogError($"[CameraFollowPlayer2D] MapBoundsConfig tại index {index} là null!");
            return;
        }

        currentBoundsIndex = index;
        RebuildBounds();
        
        // Debug bounds info
        if (hasBounds)
        {
            Debug.Log($"[CameraFollowPlayer2D] Đã chuyển sang map bounds: {mapBoundsConfigs[index].name} (index: {index})");
            Debug.Log($"[CameraFollowPlayer2D] Bounds: center={worldBounds.center}, size={worldBounds.size}, min={worldBounds.min}, max={worldBounds.max}");
            if (target != null)
            {
                bool containsPlayer = worldBounds.Contains(new Vector3(target.position.x, target.position.y, 0));
                Debug.Log($"[CameraFollowPlayer2D] Player position: {target.position}, Bounds contains player: {containsPlayer}");
            }
        }
        else
        {
            Debug.LogWarning($"[CameraFollowPlayer2D] Đã chuyển sang map bounds: {mapBoundsConfigs[index].name} (index: {index}) NHƯNG KHÔNG CÓ BOUNDS!");
        }
        
        SnapToTarget();
    }

    /// <summary>
    /// Chuyển sang map bounds theo tên
    /// </summary>
    public void SwitchToBoundsByName(string boundsName)
    {
        if (!useMultipleBounds || mapBoundsConfigs == null)
        {
            Debug.LogWarning("[CameraFollowPlayer2D] useMultipleBounds = false hoặc mapBoundsConfigs = null!");
            return;
        }

        for (int i = 0; i < mapBoundsConfigs.Length; i++)
        {
            if (mapBoundsConfigs[i] != null && mapBoundsConfigs[i].name == boundsName)
            {
                SwitchToBounds(i);
                return;
            }
        }

        Debug.LogError($"[CameraFollowPlayer2D] Không tìm thấy map bounds với tên '{boundsName}'!");
    }

    /// <summary>
    /// Set bounds sources cho một config cụ thể (dùng khi warp)
    /// </summary>
    public void SetBoundsSourcesForConfig(int index, Collider2D col, Tilemap tm, Transform root)
    {
        if (!useMultipleBounds || mapBoundsConfigs == null || index < 0 || index >= mapBoundsConfigs.Length)
        {
            Debug.LogWarning($"[CameraFollowPlayer2D] Không thể set bounds cho config index {index}. Dùng SetBoundsSources thay thế.");
            SetBoundsSources(col, tm, root);
            return;
        }

        if (mapBoundsConfigs[index] == null)
        {
            mapBoundsConfigs[index] = new MapBoundsConfig();
        }

        mapBoundsConfigs[index].worldCollider = col;
        mapBoundsConfigs[index].masterTilemap = tm;
        mapBoundsConfigs[index].boundsRoot = root;

        // Nếu đang dùng config này, rebuild ngay
        if (currentBoundsIndex == index)
        {
            RebuildBounds();
        }
    }

#if UNITY_EDITOR
    void OnValidate()
    {
        if (cam == null) cam = GetComponent<Camera>();
        
        // Đảm bảo currentBoundsIndex hợp lệ
        if (useMultipleBounds && mapBoundsConfigs != null)
        {
            if (currentBoundsIndex < 0) currentBoundsIndex = 0;
            if (currentBoundsIndex >= mapBoundsConfigs.Length) currentBoundsIndex = Mathf.Max(0, mapBoundsConfigs.Length - 1);
        }
    }
#endif

}
