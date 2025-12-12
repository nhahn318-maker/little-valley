using UnityEngine;
using UnityEngine.EventSystems;

[RequireComponent(typeof(Collider2D))]
public class MailboxInteractor : MonoBehaviour
{
    [Header("Interaction Mode")]
    [Tooltip("True: Dùng trigger (nhấn E khi vào range). False: Click vào mailbox")]
    public bool useTriggerMode = true;
    
    [Header("Interaction Settings")]
    [Tooltip("Phím để tương tác (chỉ dùng khi useTriggerMode = true)")]
    public KeyCode interactKey = KeyCode.E;
    
    [Tooltip("Khoảng cách tối đa để tương tác")]
    public float interactDistance = 2f;
    
    [Header("Visual Feedback")]
    [Tooltip("GameObject hiển thị hint (ví dụ: Text 'Nhấn E để mở hộp thư')")]
    public GameObject interactHint;
    
    [Tooltip("GameObject chứa Quest UI")]
    public GameObject questUIPanel;
    
    [Header("Refs")]
    public Player player;
    public DailyQuestManager questManager;
    public Camera targetCamera;
    
    private bool playerInRange = false;
    private Collider2D mailboxCollider;
    private float lastClickTime = 0f;
    private const float CLICK_COOLDOWN = 0.2f; // Tránh double-click trong 0.2 giây
    
    void Awake()
    {
        mailboxCollider = GetComponent<Collider2D>();
        
        if (mailboxCollider == null)
        {
            Debug.LogError("[MailboxInteractor] Không tìm thấy Collider2D! Vui lòng thêm Box Collider 2D.");
            return;
        }
        
        // Chỉ set trigger nếu dùng trigger mode
        if (useTriggerMode)
        {
            mailboxCollider.isTrigger = true;
            Debug.Log("[MailboxInteractor] Đang dùng Trigger Mode");
        }
        else
        {
            mailboxCollider.isTrigger = false; // Không dùng trigger khi click mode
            Debug.Log("[MailboxInteractor] Đang dùng Click Mode");
        }
        
        if (targetCamera == null)
            targetCamera = Camera.main;
        
        if (player == null)
            player = FindObjectOfType<Player>();
        
        if (questManager == null)
            questManager = FindObjectOfType<DailyQuestManager>();
        
        if (interactHint != null)
            interactHint.SetActive(false);
        
        if (questUIPanel != null)
            questUIPanel.SetActive(false);
        
        Debug.Log($"[MailboxInteractor] Setup hoàn tất. UseTriggerMode: {useTriggerMode}, Collider: {mailboxCollider.name}");
    }
    
    void OnTriggerEnter2D(Collider2D other)
    {
        if (!useTriggerMode) return; // Chỉ dùng khi trigger mode
        if (!other.CompareTag("Player")) return;
        
        playerInRange = true;
        
        if (interactHint != null)
            interactHint.SetActive(true);
    }
    
    void OnTriggerExit2D(Collider2D other)
    {
        if (!useTriggerMode) return; // Chỉ dùng khi trigger mode
        if (!other.CompareTag("Player")) return;
        
        playerInRange = false;
        
        if (interactHint != null)
            interactHint.SetActive(false);
        
        if (questUIPanel != null)
            questUIPanel.SetActive(false);
    }
    
    void OnMouseEnter()
    {
        // Hiển thị hint khi hover (chỉ khi click mode)
        if (!useTriggerMode && interactHint != null)
        {
            // Kiểm tra khoảng cách trước khi hiển thị hint
            if (player != null)
            {
                float distance = Vector2.Distance(player.transform.position, transform.position);
                if (distance <= interactDistance)
                {
                    interactHint.SetActive(true);
                }
            }
            else
            {
                interactHint.SetActive(true);
            }
        }
    }
    
    void OnMouseExit()
    {
        // Ẩn hint khi không hover (chỉ khi click mode)
        if (!useTriggerMode && interactHint != null)
        {
            interactHint.SetActive(false);
        }
    }
    
    void OnMouseDown()
    {
        // Chỉ xử lý khi dùng click mode
        if (useTriggerMode)
        {
            Debug.Log("[MailboxInteractor] OnMouseDown được gọi nhưng đang dùng Trigger Mode, bỏ qua");
            return;
        }
        
        // Kiểm tra cooldown để tránh double-click
        if (Time.time - lastClickTime < CLICK_COOLDOWN)
        {
            Debug.Log("[MailboxInteractor] Click quá nhanh, bỏ qua");
            return;
        }
        
        Debug.Log("[MailboxInteractor] OnMouseDown được gọi!");
        
        // Kiểm tra khoảng cách trước
        if (player != null)
        {
            float distance = Vector2.Distance(player.transform.position, transform.position);
            Debug.Log($"[MailboxInteractor] Khoảng cách đến player: {distance:F2}");
            if (distance > interactDistance)
            {
                Debug.Log($"[MailboxInteractor] Quá xa! Khoảng cách: {distance:F2}, Cần: <= {interactDistance}");
                return;
            }
        }
        
        // Kiểm tra click vào UI - nhưng chỉ bỏ qua nếu không phải click vào mailbox
        // Dùng raycast để kiểm tra xem có click vào mailbox không
        if (targetCamera == null)
            targetCamera = Camera.main;
        
        if (targetCamera != null && EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
        {
            // Kiểm tra xem có phải click vào mailbox không bằng raycast
            Ray ray = targetCamera.ScreenPointToRay(Input.mousePosition);
            RaycastHit2D hit = Physics2D.GetRayIntersection(ray, Mathf.Infinity);
            
            if (hit.collider != null && hit.collider == mailboxCollider)
            {
                // Click vào mailbox, cho phép mở
                Debug.Log("[MailboxInteractor] Click vào mailbox (qua UI check)");
            }
            else
            {
                // Click vào UI khác, bỏ qua
                Debug.Log("[MailboxInteractor] Click vào UI khác, bỏ qua");
                return;
            }
        }
        
        lastClickTime = Time.time;
        Debug.Log("[MailboxInteractor] OnMouseDown - Mở mailbox");
        OpenMailbox();
    }
    
    void Update()
    {
        if (useTriggerMode)
        {
            // Mode 1: Trigger mode (nhấn E khi vào range)
            if (!playerInRange) return;
            
            // Kiểm tra khoảng cách
            if (player != null)
            {
                float distance = Vector2.Distance(transform.position, player.transform.position);
                if (distance > interactDistance)
                {
                    playerInRange = false;
                    if (interactHint != null)
                        interactHint.SetActive(false);
                    return;
                }
            }
            
            // Kiểm tra input
            if (Input.GetKeyDown(interactKey))
            {
                OpenMailbox();
            }
        }
        else
        {
            // Mode 2: Click mode - KHÔNG dùng Update() nữa vì đã có OnMouseDown()
            // OnMouseDown() sẽ xử lý click, không cần raycast trong Update()
            // Chỉ dùng TryClickMailboxWithRaycast() như fallback nếu OnMouseDown không hoạt động
        }
    }
    
    void TryClickMailboxWithRaycast()
    {
        if (targetCamera == null)
            targetCamera = Camera.main;
        
        if (targetCamera == null)
        {
            Debug.LogWarning("[MailboxInteractor] Camera không tồn tại!");
            return;
        }
        
        // Raycast từ camera TRƯỚC để kiểm tra có click vào mailbox không
        Ray ray = targetCamera.ScreenPointToRay(Input.mousePosition);
        RaycastHit2D hit = Physics2D.GetRayIntersection(ray, Mathf.Infinity);
        
        if (hit.collider == null)
        {
            Debug.Log("[MailboxInteractor] Raycast không trúng collider nào");
            return;
        }
        
        Debug.Log($"[MailboxInteractor] Raycast trúng: {hit.collider.name}");
        
        // Kiểm tra có phải mailbox collider không
        if (hit.collider != mailboxCollider)
        {
            Debug.Log($"[MailboxInteractor] Không phải mailbox collider. Hit: {hit.collider.name}, Mailbox: {mailboxCollider?.name ?? "null"}");
            return;
        }
        
        // Nếu click vào mailbox, kiểm tra UI - chỉ bỏ qua nếu click vào UI KHÁC mailbox
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
        {
            // Kiểm tra xem có phải click vào UI element của mailbox không
            // Nếu raycast trúng mailbox collider, cho phép mở dù có UI
            Debug.Log("[MailboxInteractor] Click vào mailbox (có thể có UI overlay), cho phép mở");
        }
        
        // Kiểm tra khoảng cách
        if (player != null)
        {
            float distance = Vector2.Distance(player.transform.position, transform.position);
            Debug.Log($"[MailboxInteractor] Khoảng cách đến player: {distance:F2}");
            if (distance > interactDistance)
            {
                Debug.Log($"[MailboxInteractor] Quá xa! Khoảng cách: {distance:F2}, Cần: <= {interactDistance}");
                return;
            }
        }
        
        Debug.Log("[MailboxInteractor] Raycast click - Mở mailbox");
        OpenMailbox();
    }
    
    void OpenMailbox()
    {
        Debug.Log("[MailboxInteractor] OpenMailbox() được gọi");
        
        if (questManager == null)
        {
            Debug.LogError("[MailboxInteractor] DailyQuestManager không tồn tại!");
            return;
        }
        
        // Mở Quest UI
        if (questUIPanel != null)
        {
            bool wasActive = questUIPanel.activeSelf;
            bool wasActiveInHierarchy = questUIPanel.activeInHierarchy;
            Debug.Log($"[MailboxInteractor] QuestUIPanel trước khi mở - activeSelf: {wasActive}, activeInHierarchy: {wasActiveInHierarchy}");
            
            // Nếu đang mở thì đóng, nếu đang đóng thì mở
            if (wasActive)
            {
                // Đóng panel
                questUIPanel.SetActive(false);
                Debug.Log("[MailboxInteractor] Đã đóng QuestUIPanel");
            }
            else
            {
                // Mở panel - đảm bảo tất cả parents đều active
                Transform parent = questUIPanel.transform.parent;
                while (parent != null)
                {
                    if (!parent.gameObject.activeSelf)
                    {
                        parent.gameObject.SetActive(true);
                        Debug.Log($"[MailboxInteractor] Đã bật parent: {parent.name}");
                    }
                    parent = parent.parent;
                }
                
                // Kiểm tra Canvas
                Canvas canvas = questUIPanel.GetComponentInParent<Canvas>();
                if (canvas != null && !canvas.gameObject.activeSelf)
                {
                    canvas.gameObject.SetActive(true);
                    Debug.Log($"[MailboxInteractor] Đã bật Canvas: {canvas.name}");
                }
                
                // Mở panel
                questUIPanel.SetActive(true);
                
                // Cập nhật quest progress
                questManager.UpdateAllQuestProgress();
                
                // Refresh QuestUI
                QuestUI questUI = questUIPanel.GetComponent<QuestUI>();
                if (questUI == null)
                    questUI = questUIPanel.GetComponentInChildren<QuestUI>();
                
                if (questUI != null)
                {
                    // Gọi RefreshUI bằng cách enable lại component hoặc gọi trực tiếp
                    questUI.RefreshUI();
                    Debug.Log("[MailboxInteractor] Đã refresh QuestUI");
                }
                
                Debug.Log($"[MailboxInteractor] Đã mở QuestUIPanel - activeSelf: {questUIPanel.activeSelf}, activeInHierarchy: {questUIPanel.activeInHierarchy}");
            }
        }
        else
        {
            Debug.LogError("[MailboxInteractor] QuestUIPanel không được assign!");
        }
        
        Debug.Log("[MailboxInteractor] Mở hộp thư hoàn tất");
    }
    
    void OnDrawGizmosSelected()
    {
        // Vẽ gizmo để dễ thấy phạm vi tương tác
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, interactDistance);
    }
}

