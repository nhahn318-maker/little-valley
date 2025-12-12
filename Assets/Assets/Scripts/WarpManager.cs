using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class WarpManager : MonoBehaviour {
    public static WarpManager Instance { get; private set; }

    [Header("Refs")]
    public LocationManager loc;
    public Transform player;
    public CameraFollowPlayer2D cameraFollow;
    public CanvasGroup fade;

    [Header("FX & Guard")]
    public float fadeTime = 0.15f;
    public float reenterBlockTime = 1.0f;   // khóa cửa tạm thời sau warp (tăng lên để tránh warp nhiều lần)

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
        
        // Đảm bảo fade panel không block raycasts khi không fade
        if (fade != null)
        {
            fade.blocksRaycasts = false;
            fade.interactable = false;
        }
    }

    void CacheAnchors()
    {
        _anchors.Clear();
        var found = FindObjectsOfType<WarpSpawnAnchor>(true);
        int count = 0;
        foreach (var anchor in found)
        {
            if (anchor != null && anchor.gameObject.activeInHierarchy)
            {
                RegisterAnchor(anchor);
                count++;
                Debug.Log($"[WarpManager] Cached anchor: ID='{anchor.locationId}', GameObject='{anchor.name}', Position={anchor.transform.position}");
            }
            else
            {
                Debug.LogWarning($"[WarpManager] Bỏ qua anchor inactive: {anchor?.name ?? "null"}");
            }
        }
        Debug.Log($"[WarpManager] Tổng cộng cached {count} spawn anchors. Danh sách IDs: {string.Join(", ", System.Linq.Enumerable.Select(_anchors, kvp => $"'{kvp.Key}'"))}");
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
        if (IsBlocked()) 
        {
            Debug.LogWarning($"[WarpManager] Warp bị block! Đang trong quá trình warp khác.");
            return; // đang khóa: bỏ qua
        }
        
        // Block ngay lập tức để tránh warp nhiều lần
        BlockFor(reenterBlockTime);
        
        StartCoroutine(CoWarp(locationId, anchorId, fallbackPos, keepCurrentLocationActive, keepLocationOverride));
    }

    IEnumerator CoWarp(string locationId, string anchorId, Vector3 fallbackPos, bool keepCurrentLocationActive, string keepLocationOverride)
    {
        Debug.Log($"[WarpManager] Bắt đầu warp đến location: '{locationId}', anchor: '{anchorId}'");
        if (fade) yield return CoFade(1f);

        var rb = player.GetComponent<Rigidbody2D>();
        var pcl = player.GetComponent<Collider2D>();
        var movement = player.GetComponent<PlayerMovement>();
        
        // Disable player movement hoàn toàn trong quá trình warp
        bool wasRbKinematic = false;
        if (rb)
        {
            wasRbKinematic = rb.isKinematic;
            rb.isKinematic = true; // Tạm thời set kinematic để không bị physics di chuyển
            rb.velocity = Vector2.zero;
            rb.angularVelocity = 0f;
            rb.Sleep(); // Sleep rigidbody để không update physics
        }
        if (pcl) pcl.enabled = false;

        // 1) Bật map đích TRƯỚC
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
        
        // Cache lại anchors SAU KHI bật map (vì anchors có thể đã inactive trước đó)
        CacheAnchors();
        
        // Tìm anchor SAU KHI bật map và cache lại
        if (!string.IsNullOrEmpty(anchorId))
        {
            Debug.Log($"[WarpManager] Đang tìm anchor với ID: '{anchorId}'");
            Debug.Log($"[WarpManager] Danh sách anchors hiện có: {string.Join(", ", System.Linq.Enumerable.Select(_anchors, kvp => $"'{kvp.Key}'"))}");
            
            if (_anchors.TryGetValue(anchorId, out var anchor) && anchor != null)
            {
                Vector3 anchorPos = anchor.transform.position;
                Debug.Log($"[WarpManager] ✅ Tìm thấy spawn anchor '{anchorId}' tại vị trí: {anchorPos}");
                Debug.Log($"[WarpManager] Anchor GameObject: {anchor.name}, Active: {anchor.gameObject.activeSelf}, ActiveInHierarchy: {anchor.gameObject.activeInHierarchy}");
                fallbackPos = anchorPos;
            }
            else
            {
                Debug.LogWarning($"[WarpManager] ❌ Không tìm thấy spawn anchor '{anchorId}'! Sử dụng fallback position: {fallbackPos}");
                Debug.LogWarning($"[WarpManager] Có thể anchor chưa được register hoặc Location ID không khớp!");
            }
        }
        else
        {
            Debug.Log($"[WarpManager] Không có anchor ID, sử dụng fallback position: {fallbackPos}");
        }

        // 2) Đặt player (ưu tiên Rigidbody để sync physics)
        Debug.Log($"[WarpManager] Spawning player tại vị trí: {fallbackPos}");
        
        // Force set position nhiều lần để đảm bảo
        for (int i = 0; i < 3; i++)
        {
            if (rb)
            {
                rb.position = fallbackPos;
                rb.MovePosition(fallbackPos);
            }
            else
            {
                player.position = fallbackPos;
            }
            player.transform.position = fallbackPos; // Set cả transform để chắc chắn
            Physics2D.SyncTransforms();
            
            if (i < 2) yield return null; // Đợi giữa các lần set
        }
        
        // Kiểm tra lại position sau khi set
        Vector3 actualPos = rb ? (Vector3)rb.position : player.position;
        Debug.Log($"[WarpManager] Sau khi set position - Rigidbody: {(rb ? rb.position.ToString() : "N/A")}, Transform: {player.position}");
        
        if (Vector3.Distance(actualPos, fallbackPos) > 0.01f)
        {
            Debug.LogError($"[WarpManager] ❌ Player position KHÔNG ĐÚNG sau khi set! Mong đợi: {fallbackPos}, Thực tế: {actualPos}");
            // Force set lại position một lần nữa
            if (rb)
            {
                rb.position = fallbackPos;
                rb.MovePosition(fallbackPos);
            }
            player.position = fallbackPos;
            player.transform.position = fallbackPos;
            Physics2D.SyncTransforms();
        }
        else
        {
            Debug.Log($"[WarpManager] ✅ Player đã được đặt đúng vị trí: {actualPos}");
        }

        // 3) Cập nhật nguồn bounds (nhưng chưa snap camera - sẽ snap sau khi player ở đúng vị trí)
        if (cameraFollow)
        {
            var toRoot = loc.GetRoot(locationId);

            // Nếu dùng multiple bounds, tự động tìm và chuyển sang bounds phù hợp
            if (cameraFollow.useMultipleBounds && cameraFollow.mapBoundsConfigs != null)
            {
                int foundIndex = -1;
                
                // Tìm bounds config phù hợp dựa trên location root
                // Bước 1: Tìm exact match trước (ưu tiên cao nhất)
                for (int i = 0; i < cameraFollow.mapBoundsConfigs.Length; i++)
                {
                    var config = cameraFollow.mapBoundsConfigs[i];
                    if (config == null) continue;
                    
                    // Ưu tiên 1: Exact match theo tên (chính xác nhất)
                    if (!string.IsNullOrEmpty(config.name) && !string.IsNullOrEmpty(locationId))
                    {
                        // So sánh không phân biệt hoa thường và loại bỏ khoảng trắng
                        string configName = config.name.Trim().ToLower();
                        string locId = locationId.Trim().ToLower();
                        
                        // CHỈ dùng exact match cho tên để tránh match sai
                        if (configName == locId)
                        {
                            foundIndex = i;
                            Debug.Log($"[WarpManager] Tìm thấy bounds config index {i} theo exact match: '{config.name}' = '{locationId}'");
                            break;
                        }
                    }
                }
                
                // Bước 2: Nếu không có exact match, tìm theo các tiêu chí khác
                if (foundIndex < 0)
                {
                    for (int i = 0; i < cameraFollow.mapBoundsConfigs.Length; i++)
                    {
                        var config = cameraFollow.mapBoundsConfigs[i];
                        if (config == null) continue;
                    
                    // Ưu tiên 2: Partial match theo tên (contains) - dùng khi exact match không tìm thấy
                    if (!string.IsNullOrEmpty(config.name) && !string.IsNullOrEmpty(locationId))
                    {
                        string configName = config.name.Trim().ToLower();
                        string locId = locationId.Trim().ToLower();
                        
                        // Kiểm tra partial match (contains)
                        if (configName.Contains(locId) || locId.Contains(configName))
                        {
                            foundIndex = i;
                            Debug.Log($"[WarpManager] Tìm thấy bounds config index {i} theo partial match: '{config.name}' chứa '{locationId}' hoặc ngược lại");
                            break;
                        }
                    }
                    
                    // Ưu tiên 3: Kiểm tra xem boundsRoot có khớp không
                    if (config.boundsRoot != null && toRoot != null && config.boundsRoot == toRoot.transform)
                    {
                        foundIndex = i;
                        Debug.Log($"[WarpManager] Tìm thấy bounds config index {i} theo boundsRoot");
                        break;
                    }
                    
                    // Ưu tiên 4: Kiểm tra xem worldCollider có khớp không
                    if (config.worldCollider != null)
                    {
                        // Kiểm tra collider có trong toRoot không
                        if (toRoot != null)
                        {
                            var firstCol = toRoot.GetComponentInChildren<Collider2D>(true);
                            if (firstCol != null && firstCol == config.worldCollider)
                            {
                                foundIndex = i;
                                Debug.Log($"[WarpManager] Tìm thấy bounds config index {i} theo worldCollider trong toRoot");
                                break;
                            }
                            
                            // Tìm tất cả colliders trong toRoot và kiểm tra tên
                            var allCols = toRoot.GetComponentsInChildren<Collider2D>(true);
                            foreach (var childCol in allCols)
                            {
                                if (childCol == config.worldCollider)
                                {
                                    foundIndex = i;
                                    Debug.Log($"[WarpManager] Tìm thấy bounds config index {i} theo worldCollider '{config.worldCollider.name}' trong toRoot '{toRoot.name}'");
                                    break;
                                }
                            }
                            if (foundIndex >= 0) break;
                        }
                        // Hoặc kiểm tra collider có parent là toRoot không
                        if (toRoot != null && config.worldCollider.transform.IsChildOf(toRoot.transform))
                        {
                            foundIndex = i;
                            Debug.Log($"[WarpManager] Tìm thấy bounds config index {i} theo worldCollider là child của toRoot");
                            break;
                        }
                        // Hoặc kiểm tra collider có cùng parent với toRoot (cùng location)
                        if (toRoot != null && config.worldCollider.transform.parent == toRoot.transform)
                        {
                            foundIndex = i;
                            Debug.Log($"[WarpManager] Tìm thấy bounds config index {i} theo worldCollider cùng parent với toRoot");
                            break;
                        }
                        // Hoặc kiểm tra collider có tên chứa locationId (chỉ dùng nếu không có exact match)
                        if (!string.IsNullOrEmpty(locationId))
                        {
                            string colliderName = config.worldCollider.name.ToLower();
                            string locIdLower = locationId.ToLower();
                            
                            // Chỉ match nếu collider name chứa locationId HOẶC locationId chứa collider name (nhưng ưu tiên collider name chứa locationId)
                            if (colliderName.Contains(locIdLower))
                            {
                                foundIndex = i;
                                Debug.Log($"[WarpManager] Tìm thấy bounds config index {i} theo tên worldCollider: '{config.worldCollider.name}' chứa locationId '{locationId}'");
                                break;
                            }
                        }
                    }
                    }
                }
                
                if (foundIndex >= 0)
                {
                    cameraFollow.SwitchToBounds(foundIndex);
                    Debug.Log($"[WarpManager] Đã chuyển sang map bounds index {foundIndex} cho location '{locationId}'");
                }
                else
                {
                    Debug.LogWarning($"[WarpManager] Không tìm thấy bounds config phù hợp cho location '{locationId}'. Đang fallback về index 0 (map ngoài)...");
                    
                    // Fallback: Nếu không tìm thấy bounds config, chuyển về index 0 (map ngoài)
                    // Đảm bảo index 0 hợp lệ trước khi chuyển
                    if (cameraFollow.mapBoundsConfigs != null && cameraFollow.mapBoundsConfigs.Length > 0 && cameraFollow.mapBoundsConfigs[0] != null)
                    {
                        cameraFollow.SwitchToBounds(0);
                        Debug.Log($"[WarpManager] Đã fallback về map bounds index 0 cho location '{locationId}'");
                    }
                    else
                    {
                        // Nếu index 0 không hợp lệ, thử rebuild bounds từ toRoot (backward compatibility)
                        if (toRoot != null)
                        {
                            // Tìm collider trong toRoot để dùng làm bounds
                            var col = toRoot.GetComponentInChildren<Collider2D>(true);
                            if (col != null)
                            {
                                cameraFollow.SetBoundsSources(col, null, toRoot.transform);
                                cameraFollow.RebuildBounds();
                                Debug.Log($"[WarpManager] Đã rebuild bounds từ collider '{col.name}' trong toRoot '{toRoot.name}' cho location '{locationId}'");
                            }
                            else
                            {
                                // Nếu không có collider, dùng boundsRoot
                                cameraFollow.SetBoundsSources(null, null, toRoot.transform);
                                cameraFollow.RebuildBounds();
                                Debug.Log($"[WarpManager] Đã rebuild bounds từ boundsRoot '{toRoot.name}' cho location '{locationId}'");
                            }
                        }
                        else
                        {
                            Debug.LogWarning($"[WarpManager] toRoot là null và index 0 không hợp lệ, không thể rebuild bounds. Camera sẽ dùng bounds hiện tại.");
                            cameraFollow.RebuildBounds();
                        }
                    }
                }
            }
            else
            {
                // Dùng single bounds (backward compatibility)
                var col = toRoot ? toRoot.GetComponentInChildren<CompositeCollider2D>(true) as Collider2D : null;
                var tm = toRoot ? toRoot.GetComponentInChildren<Tilemap>(true) : null;

                // Chỉ cập nhật bounds sources, chưa snap camera
                cameraFollow.SetBoundsSources(col, tm, toRoot ? toRoot.transform : null);
                cameraFollow.RebuildBounds(); // Chỉ rebuild bounds, chưa snap
                
                Debug.Log($"[WarpManager] Đã cập nhật camera bounds cho location '{locationId}'");
            }
        }

        // Re-enable physics và movement SAU KHI đã set position đúng
        if (rb)
        {
            rb.WakeUp(); // Wake up rigidbody
            rb.isKinematic = wasRbKinematic; // Trả lại kinematic state
            rb.velocity = Vector2.zero;
            rb.angularVelocity = 0f;
            // Force set lại position một lần nữa trước khi enable physics
            rb.position = fallbackPos;
            rb.MovePosition(fallbackPos);
            Physics2D.SyncTransforms();
        }
        
        if (pcl) pcl.enabled = true;
        
        // Reset player movement state để đảm bảo không di chuyển
        if (movement)
        {
            movement.LockInput(2f); // Lock lâu hơn (2 giây) để đảm bảo player không bị di chuyển
            // Reset input và target position nếu có
            var movementType = movement.GetType();
            var inputField = movementType.GetField("input", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            var isMovingField = movementType.GetField("isMovingToMouse", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            var targetPosField = movementType.GetField("targetPosition", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            
            if (inputField != null) inputField.SetValue(movement, Vector2.zero);
            if (isMovingField != null) isMovingField.SetValue(movement, false);
            if (targetPosField != null) targetPosField.SetValue(movement, (Vector2)fallbackPos); // Set target position = spawn position (convert Vector3 to Vector2)
        }
        
        // Đảm bảo velocity = 0
        if (rb)
        {
            rb.velocity = Vector2.zero;
            rb.angularVelocity = 0f;
        }
        
        // Force set lại position một lần nữa sau khi enable physics
        yield return null;
        if (rb)
        {
            rb.position = fallbackPos;
            rb.MovePosition(fallbackPos);
        }
        else
        {
            player.position = fallbackPos;
        }
        Physics2D.SyncTransforms();

        // 4) Snap camera lần đầu sau khi player đã được đặt đúng vị trí
        if (cameraFollow)
        {
            Physics2D.SyncTransforms();
            yield return null; // Đợi 1 frame để đảm bảo player position đã được sync
            
            // Đảm bảo camera target được set đúng
            if (cameraFollow.target == null && player != null)
            {
                cameraFollow.target = player;
                Debug.Log($"[WarpManager] Đã set camera target = player");
            }
            
            Vector3 playerPos = rb ? (Vector3)rb.position : player.position;
            Debug.Log($"[WarpManager] Snapping camera - Player position: {playerPos}, Camera target: {(cameraFollow.target ? cameraFollow.target.position.ToString() : "null")}");
            
            bool prevSmooth = cameraFollow.useSmoothDamp;
            cameraFollow.useSmoothDamp = false;
            cameraFollow.RebuildBounds(); // Rebuild bounds một lần nữa để chắc chắn
            
            // Snap camera - dùng SnapToPosition nếu target null
            if (cameraFollow.target != null)
            {
                cameraFollow.SnapToTarget();
            }
            else
            {
                cameraFollow.SnapToPosition(playerPos);
            }
            
            cameraFollow.useSmoothDamp = prevSmooth;
            
            Vector3 cameraPos = cameraFollow.transform.position;
            Debug.Log($"[WarpManager] ✅ Đã snap camera lần đầu - Camera position: {cameraPos}, Player position: {playerPos}");
        }

        // 5) Khóa tái nhập cửa một nhịp để chặn loop (đã block ở đầu Warp(), nhưng block lại để đảm bảo)
        BlockFor(reenterBlockTime);

        if (fade) yield return CoFade(0f);
        
        // Force set lại position một lần nữa sau khi fade in (đảm bảo player ở đúng vị trí)
        yield return null;
        yield return null; // Đợi thêm 1 frame nữa
        
        // Reset lại movement state một lần nữa
        if (movement)
        {
            var movementType = movement.GetType();
            var inputField = movementType.GetField("input", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            var isMovingField = movementType.GetField("isMovingToMouse", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            var targetPosField = movementType.GetField("targetPosition", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            
            if (inputField != null) inputField.SetValue(movement, Vector2.zero);
            if (isMovingField != null) isMovingField.SetValue(movement, false);
            if (targetPosField != null) targetPosField.SetValue(movement, (Vector2)fallbackPos);
        }
        
        // Force set position lần cuối
        Vector3 finalPos = rb ? (Vector3)rb.position : player.position;
        if (Vector3.Distance(finalPos, fallbackPos) > 0.01f)
        {
            Debug.LogWarning($"[WarpManager] ⚠️ Player vẫn ở sai vị trí sau fade in! Mong đợi: {fallbackPos}, Thực tế: {finalPos}");
            // Force set lại position lần cuối
            if (rb)
            {
                rb.velocity = Vector2.zero;
                rb.angularVelocity = 0f;
                rb.position = fallbackPos;
                rb.MovePosition(fallbackPos);
            }
            else
            {
                player.position = fallbackPos;
            }
            player.transform.position = fallbackPos;
            Physics2D.SyncTransforms();
            Debug.Log($"[WarpManager] ✅ Đã force set lại player position lần cuối: {fallbackPos}");
        }
        
        // Đợi thêm 1 frame và kiểm tra lại lần cuối
        yield return null;
        Vector3 actualFinalPos = rb ? (Vector3)rb.position : player.position;
        if (Vector3.Distance(actualFinalPos, fallbackPos) > 0.01f)
        {
            Debug.LogError($"[WarpManager] ❌❌❌ Player VẪN ở sai vị trí sau tất cả! Mong đợi: {fallbackPos}, Thực tế: {actualFinalPos}");
            Debug.LogError($"[WarpManager] Có thể có script khác đang di chuyển player! Kiểm tra các script trên player GameObject.");
            // Force set lại một lần nữa
            if (rb)
            {
                rb.isKinematic = true;
                rb.position = fallbackPos;
                rb.MovePosition(fallbackPos);
                rb.isKinematic = wasRbKinematic;
            }
            player.position = fallbackPos;
            player.transform.position = fallbackPos;
            Physics2D.SyncTransforms();
        }
        
        // 6) Snap camera lần cuối SAU KHI fade in xong và player đã ở đúng vị trí cuối cùng
        if (cameraFollow)
        {
            // Đảm bảo player position đã được sync
            Physics2D.SyncTransforms();
            
            // Đợi thêm 1 frame để đảm bảo mọi thứ đã được update
            yield return null;
            
            // Đảm bảo camera target được set đúng
            if (cameraFollow.target == null && player != null)
            {
                cameraFollow.target = player;
                Debug.Log($"[WarpManager] Đã set camera target = player (lần cuối)");
            }
            
            Vector3 playerPos = rb ? (Vector3)rb.position : player.position;
            Debug.Log($"[WarpManager] Snapping camera lần cuối - Player position: {playerPos}, Camera target: {(cameraFollow.target ? cameraFollow.target.position.ToString() : "null")}");
            
            // Snap camera ngay lập tức (không mượt) để theo player
            bool prevSmooth = cameraFollow.useSmoothDamp;
            cameraFollow.useSmoothDamp = false;
            cameraFollow.RebuildBounds(); // Rebuild bounds một lần nữa để chắc chắn
            
            // Snap camera - dùng SnapToPosition nếu target null
            if (cameraFollow.target != null)
            {
                cameraFollow.SnapToTarget();
            }
            else
            {
                cameraFollow.SnapToPosition(playerPos);
            }
            
            cameraFollow.useSmoothDamp = prevSmooth; // Trả lại cấu hình
            
            Vector3 cameraPos = cameraFollow.transform.position;
            Debug.Log($"[WarpManager] ✅ Đã snap camera lần cuối - Camera position: {cameraPos}, Player position: {playerPos}");
        }
        
        // Debug sau khi warp hoàn tất
        actualFinalPos = rb ? (Vector3)rb.position : player.position;
        Debug.Log($"[WarpManager] Warp hoàn tất - Player ở vị trí: {actualFinalPos}, Location: {loc.currentId}");
    }

    IEnumerator CoFade(float to)
    {
        if (!fade) yield break;
        float from = fade.alpha, t = 0f;
        
        // Khi bắt đầu fade, bật blocksRaycasts để che UI
        if (to > 0.01f)
        {
            fade.blocksRaycasts = true;
            fade.interactable = true;
        }
        
        while (t < fadeTime)
        {
            t += Time.unscaledDeltaTime;
            fade.alpha = Mathf.Lerp(from, to, t / fadeTime);
            yield return null;
        }
        fade.alpha = to;
        
        // Khi fade xong (alpha = 0), tắt blocksRaycasts để không block clicks
        if (to < 0.01f)
        {
            fade.blocksRaycasts = false;
            fade.interactable = false;
        }
    }
}
