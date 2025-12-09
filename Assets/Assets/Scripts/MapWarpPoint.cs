using UnityEngine;

/// <summary>
/// Script đặt ở vị trí warp để chuyển giữa các maps trong cùng scene
/// Sử dụng LocationManager và WarpManager hiện có
/// </summary>
[RequireComponent(typeof(Collider2D))]
public class MapWarpPoint : MonoBehaviour
{
    [Header("Warp Settings")]
    [Tooltip("ID của location đích trong LocationManager")]
    public string targetLocationId;
    
    [Tooltip("ID của WarpSpawnAnchor trong location đích (để spawn player ở đúng vị trí)")]
    public string targetSpawnAnchorId;
    
    [Tooltip("Vị trí spawn fallback nếu không tìm thấy spawn anchor")]
    public Vector3 fallbackSpawnPosition = Vector3.zero;
    
    [Header("Interaction Settings")]
    [Tooltip("True: Cần nhấn phím để warp. False: Tự động warp khi vào trigger")]
    public bool pressToUse = false;
    
    [Tooltip("Phím để warp (nếu pressToUse = true)")]
    public KeyCode warpKey = KeyCode.E;
    
    [Header("Visual Feedback")]
    [Tooltip("Hiển thị UI prompt khi player vào trigger (chỉ cần khi pressToUse = true)")]
    public bool showPrompt = false;
    
    [Tooltip("Text hiển thị trên prompt")]
    public string promptText = "Nhấn E để di chuyển";
    
    [Tooltip("GameObject chứa UI prompt (sẽ được active/inactive)")]
    public GameObject promptUI;
    
    [Header("Advanced")]
    [Tooltip("Giữ location hiện tại active khi warp (dùng cho các phòng bên trong)")]
    public bool keepCurrentLocationActive = false;
    
    [Tooltip("Luôn giữ thêm location này active")]
    public string keepLocationIdOverride;
    
    private WarpManager warpManager;
    private Collider2D triggerCollider;
    private bool playerInTrigger = false;
    private bool isWarping = false;
    
    void Awake()
    {
        triggerCollider = GetComponent<Collider2D>();
        triggerCollider.isTrigger = true;
        
        warpManager = WarpManager.Instance;
        if (warpManager == null)
        {
            warpManager = FindFirstObjectByType<WarpManager>();
        }
        
        if (warpManager == null)
        {
            Debug.LogError($"[MapWarpPoint] Không tìm thấy WarpManager trong scene! Vui lòng thêm WarpManager vào scene.");
        }
        
        if (promptUI != null)
        {
            promptUI.SetActive(false);
        }
    }
    
    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        if (isWarping) return;
        if (warpManager != null && warpManager.IsBlocked()) return; // Kiểm tra WarpManager đang block
        
        playerInTrigger = true;
        
        // Hiển thị prompt chỉ khi cần nhấn phím
        if (pressToUse && showPrompt && promptUI != null)
        {
            promptUI.SetActive(true);
        }
        
        // Nếu không cần nhấn phím, tự động warp ngay
        if (!pressToUse)
        {
            StartWarp();
        }
    }
    
    void OnTriggerStay2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        if (isWarping) return;
        if (warpManager != null && warpManager.IsBlocked()) return; // Kiểm tra WarpManager đang block
        
        // Kiểm tra input nếu cần nhấn phím (chỉ khi nhấn xuống, không phải giữ)
        if (pressToUse && Input.GetKeyDown(warpKey))
        {
            StartWarp();
        }
    }
    
    void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        
        playerInTrigger = false;
        
        // Ẩn prompt
        if (promptUI != null)
        {
            promptUI.SetActive(false);
        }
    }
    
    void StartWarp()
    {
        if (isWarping) return;
        if (string.IsNullOrEmpty(targetLocationId))
        {
            Debug.LogError($"[MapWarpPoint] targetLocationId chưa được set!");
            return;
        }
        
        if (warpManager == null)
        {
            Debug.LogError($"[MapWarpPoint] WarpManager không tồn tại!");
            return;
        }
        
        // Kiểm tra LocationManager có location đích không
        if (warpManager.loc != null)
        {
            var targetLocation = warpManager.loc.GetRoot(targetLocationId);
            if (targetLocation == null)
            {
                Debug.LogError($"[MapWarpPoint] Không tìm thấy location '{targetLocationId}' trong LocationManager! " +
                    $"Vui lòng kiểm tra:\n" +
                    $"1. LocationManager có trong scene không?\n" +
                    $"2. Location '{targetLocationId}' đã được add vào LocationManager.locations chưa?\n" +
                    $"3. Location ID có đúng chính xác không? (phân biệt hoa thường)");
                return;
            }
            Debug.Log($"[MapWarpPoint] Warping từ '{warpManager.loc.currentId}' đến '{targetLocationId}'");
        }
        else
        {
            Debug.LogError($"[MapWarpPoint] LocationManager chưa được assign trong WarpManager!");
            return;
        }
        
        if (warpManager.IsBlocked())
        {
            return; // Đang trong quá trình warp khác
        }
        
        isWarping = true;
        
        // Ẩn prompt
        if (promptUI != null)
        {
            promptUI.SetActive(false);
        }
        
        // Tắt collider để tránh trigger lại
        if (triggerCollider != null)
        {
            triggerCollider.enabled = false;
        }
        
        // Gọi warp
        Vector3 fallbackPos = fallbackSpawnPosition;
        if (fallbackPos == Vector3.zero)
        {
            fallbackPos = transform.position; // Dùng vị trí của warp point nếu không có fallback
        }
        
        Debug.Log($"[MapWarpPoint] Gọi warp với:\n" +
            $"- Target Location: {targetLocationId}\n" +
            $"- Target Spawn Anchor Id: {targetSpawnAnchorId}\n" +
            $"- Fallback Position: {fallbackPos}\n" +
            $"- Player hiện tại ở: {(warpManager.player ? warpManager.player.position.ToString() : "null")}");
        
        // Block ngay lập tức để tránh warp nhiều lần
        if (warpManager != null)
        {
            warpManager.Warp(
                targetLocationId,
                targetSpawnAnchorId,
                fallbackPos,
                keepCurrentLocationActive,
                keepLocationIdOverride
            );
        }
        
        // Re-enable collider sau một khoảng thời gian dài hơn để đảm bảo warp hoàn tất
        // Đợi ít nhất 1 giây để đảm bảo warp process hoàn tất (fade + warp + fade)
        Invoke(nameof(ReenableCollider), 1.5f);
    }
    
    void ReenableCollider()
    {
        // Chỉ bật lại collider nếu WarpManager không còn block
        if (warpManager != null && warpManager.IsBlocked())
        {
            // Nếu vẫn còn block, đợi thêm một chút
            Invoke(nameof(ReenableCollider), 0.5f);
            return;
        }
        
        isWarping = false;
        playerInTrigger = false;
        
        if (triggerCollider != null)
        {
            triggerCollider.enabled = true;
        }
        
        Debug.Log($"[MapWarpPoint] Đã bật lại collider cho warp point '{gameObject.name}'");
    }
    
    void OnValidate()
    {
        // Đảm bảo collider là trigger
        if (triggerCollider == null)
        {
            triggerCollider = GetComponent<Collider2D>();
        }
        if (triggerCollider != null)
        {
            triggerCollider.isTrigger = true;
        }
    }
    
    void OnDrawGizmos()
    {
        // Vẽ gizmo để dễ thấy trong Scene view
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireCube(transform.position, Vector3.one);
        
        // Vẽ mũi tên chỉ hướng warp
        if (!string.IsNullOrEmpty(targetLocationId))
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawRay(transform.position, Vector3.up * 0.5f);
        }
    }
}

