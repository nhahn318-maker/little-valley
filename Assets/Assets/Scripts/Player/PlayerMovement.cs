using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.Tilemaps;

public class PlayerMovement : MonoBehaviour {
    [SerializeField] private float speed = 0.5f;
    [SerializeField, Tooltip("Tốc độ nhân thêm khi di chuyển theo chuột ( < 1 để chậm hơn )")]
    private float mouseMoveSpeedMultiplier = 0.6f;
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private Animator anim;
    [Header("Tree Chop Settings")]
    [SerializeField] private Tilemap forestTreeTilemap;
    [SerializeField] private float treeInteractDistance = 1.8f;
    [SerializeField] private string axeBlendTrigger = "Axe";
    [SerializeField] private string axeBlendXParam = "AxeX";
    [SerializeField] private string axeBlendYParam = "AxeY";
    [SerializeField] private Toolbar_UI toolbar;
    [SerializeField] private TreeManager treeManager;

    [Header("Rock Mine Settings")]
    [SerializeField] private Tilemap rockTilemap;
    [SerializeField] private float rockInteractDistance = 1.8f;
    [SerializeField] private string pickaxeBlendXParam = "PickaxeX";
    [SerializeField] private string pickaxeBlendYParam = "PickaxeY";
    [SerializeField] private RockManager rockManager;

    [Header("Sickle Settings")]
    [SerializeField] private string sickleBlendXParam = "SickleX";
    [SerializeField] private string sickleBlendYParam = "SickleY";
    [SerializeField] private string sickleBlendTrigger = "Sickle";
    [SerializeField] private string sickleBlendStateName = "SickleBlend";

    [Header("Fishing Settings")]
    [SerializeField] private Tilemap waterTilemap;
    [SerializeField] private float fishingInteractDistance = 1.8f;
    [SerializeField] private string fishingBlendXParam = "FishingX";
    [SerializeField] private string fishingBlendYParam = "FishingY";
    [SerializeField] private string fishingBlendStateName = "FishingBlend";
    [SerializeField] private string fishingWaitingStateName = "WaitingFish";
    [SerializeField, Tooltip("Tên tilemap water để tự động tìm (nếu waterTilemap chưa được gán). Ví dụ: 'Water', 'Water_Tilemap'")]
    private string waterTilemapName = "Water";
    [SerializeField, Tooltip("Chỉ cho phép câu cá khi đang ở state Idle này (tên state trong Animator)")]
    private string fishingAllowedStateName = "Idle";
    [Header("Fishing Bite Settings")]
    [SerializeField, Tooltip("Thời gian cá cắn câu ngẫu nhiên (giây) - min")]
    private float minBiteDelay = 2f;
    [SerializeField, Tooltip("Thời gian cá cắn câu ngẫu nhiên (giây) - max")]
    private float maxBiteDelay = 5f;
    [SerializeField, Tooltip("Tên trigger trong Animator để chuyển từ WaitingFish sang Hooked")]
    private string fishingHookedTrigger = "FishingHooked";
    [SerializeField, Tooltip("Icon chấm than hiển thị trên đầu player khi cá cắn câu (kéo GameObject vào đây)")]
    private GameObject fishingBiteIcon;
    [SerializeField, Tooltip("Offset vị trí icon so với đầu player (Y offset)")]
    private float fishingIconYOffset = 1.5f;
    [SerializeField, Tooltip("Fishing Minigame component (kéo FishingMinigame GameObject vào đây)")]
    private FishingMinigame fishingMinigame;
    [SerializeField, Tooltip("Fish Manager component để random cá (kéo FishManager GameObject vào đây)")]
    private FishManager fishManager;
    [SerializeField, Tooltip("Player component để truy cập inventory (kéo Player GameObject vào đây)")]
    private Player player;
    [SerializeField, Tooltip("Tên state FishingHooked trong Animator (để detect khi vào state này)")]
    private string fishingHookedStateName = "FishingHooked";
    [SerializeField, Tooltip("Tên trigger trong Animator để chuyển sang CapturedFish (khi bắt thành công)")]
    private string fishingCapturedFishTrigger = "FishingCapturedFish";
    [SerializeField, Tooltip("Tên state PlayerCapturedFish trong Animator")]
    private string fishingCapturedFishStateName = "PlayerCapturedFish";
    [SerializeField, Tooltip("Tên trigger trong Animator để chuyển sang CapturedNoFish (khi thất bại)")]
    private string fishingCapturedNoFishTrigger = "FishingCapturedNoFish";
    [SerializeField, Tooltip("Tên state PlayerCapturedNoFish trong Animator")]
    private string fishingCapturedNoFishStateName = "PlayerCapturedNoFish";

    [Header("UI Panels")]
    [SerializeField] private GameObject inventoryBackground;
    [SerializeField] private GameObject shopPanel;
    [SerializeField] private GameObject shopCropPanel;
    [SerializeField] private GameObject shopBuildingPanel;
    [SerializeField] private GameObject shopAnimalPanel;
    [SerializeField] private GameObject chestPanel;
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private RectTransform toolbarUIRoot;

    private Vector2 input;
    private Vector2 lastMoveDirection;
    private bool facingLeft = true;

    // Mouse movement
    private Vector2 targetPosition;
    private bool isMovingToMouse = false;

    public Vector2 LastMoveDirection => lastMoveDirection;
    private float inputLockedUntil = 0f;
    private bool keyboardInputThisFrame = false;
    private Coroutine fishingBiteRoutine;
    private bool isWaitingForBiteClick = false; // Đang chờ click để hook
    private float savedFishingX = 0f; // Lưu hướng khi vào FishingHooked
    private float savedFishingY = 0f; // Lưu hướng khi vào FishingHooked

    void Update()
    {
        if (Time.unscaledTime < inputLockedUntil)
        {
            input = Vector2.zero;
            rb.velocity = Vector2.zero;
            HandleAnimation();
            return;
        }

        if (IsUIPanelOpen())
        {
            // Khi UI đang mở thì chặn toàn bộ input
            input = Vector2.zero;
            rb.velocity = Vector2.zero;
            HandleAnimation(); // vẫn update anim (nếu cần idle)
            return;
        }

        HandleMouseInput();
        HandleKeyboardInput();
        HandleOverridePriority();
        HandleMovementInput();
        HandleFlip();
        HandleAnimation();
        UpdateFishingBiteIcon();
    }

    private void OnValidate()
    {
        mouseMoveSpeedMultiplier = Mathf.Clamp(mouseMoveSpeedMultiplier, 0.05f, 1f);
    }

    public Vector2 Position => rb != null ? rb.position : (Vector2)transform.position;

    public void MoveToWorldPosition(Vector2 worldPosition)
    {
        targetPosition = worldPosition;
        isMovingToMouse = true;
    }

    private void FixedUpdate()
    {
        float appliedSpeed = speed;
        if (isMovingToMouse)
            appliedSpeed *= mouseMoveSpeedMultiplier;
        rb.velocity = input * appliedSpeed;
    }

    private bool IsUIPanelOpen()
    {
        // Tự động tìm settings panel nếu chưa gán (lazy initialization)
        if (settingsPanel == null)
        {
            SettingsPanelUI settingsPanelUI = FindObjectOfType<SettingsPanelUI>();
            if (settingsPanelUI != null && settingsPanelUI.PanelRoot != null)
            {
                settingsPanel = settingsPanelUI.PanelRoot;
            }
        }
        
        return (inventoryBackground != null && inventoryBackground.activeSelf) ||
               (shopPanel != null && shopPanel.activeSelf) ||
               (shopCropPanel != null && shopCropPanel.activeSelf) ||
               (shopBuildingPanel != null && shopBuildingPanel.activeSelf) ||
               (shopAnimalPanel != null && shopAnimalPanel.activeSelf) ||
               (chestPanel != null && chestPanel.activeSelf) ||
               (settingsPanel != null && settingsPanel.activeSelf);
    }

    private void HandleMouseInput()
    {
        // Right click để câu cá
        if (Input.GetMouseButtonDown(1))
        {
            Debug.Log("[PlayerMovement] Right click detected");
            if (IsPointerOverToolbar())
            {
                Debug.Log("[PlayerMovement] Right click bị chặn vì đang ở Toolbar.");
                return;
            }

            if (TryTriggerFishing(Input.mousePosition))
            {
                CancelMouseMovement();
                return;
            }
            else
            {
                Debug.Log("[PlayerMovement] TryTriggerFishing returned false");
            }
        }

        // Left click cho các hành động khác
        if (Input.GetMouseButtonDown(0))
        {
            Debug.Log("[PlayerMovement] Left click detected");
            
            // Kiểm tra xem click có vào wizard panel không (chỉ các element tương tác)
            if (IsPointerOverWizardPanel())
            {
                Debug.Log("[PlayerMovement] Click vào wizard panel, không di chuyển player");
                return;
            }
            
            if (IsPointerOverToolbar())
            {
                // Kiểm tra xem có phải click vào UI element (Slot_UI, Button) không
                if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
                {
                    // Raycast để kiểm tra xem click có trúng UI element không
                    PointerEventData pointerData = new PointerEventData(EventSystem.current)
                    {
                        position = Input.mousePosition
                    };
                    List<RaycastResult> results = new List<RaycastResult>();
                    EventSystem.current.RaycastAll(pointerData, results);
                    
                    Debug.Log($"[PlayerMovement] Raycast results count: {results.Count}");
                    
                    // Nếu click vào Slot_UI hoặc Button, cho phép UI xử lý
                    bool clickedOnUIElement = false;
                    foreach (var result in results)
                    {
                        var slotUI = result.gameObject.GetComponent<Slot_UI>();
                        var button = result.gameObject.GetComponent<Button>();
                        var slotUIParent = result.gameObject.GetComponentInParent<Slot_UI>();
                        var buttonParent = result.gameObject.GetComponentInParent<Button>();
                        
                        Debug.Log($"[PlayerMovement] Raycast hit: {result.gameObject.name}, Slot_UI: {slotUI != null}, Button: {button != null}, Slot_UI Parent: {slotUIParent != null}, Button Parent: {buttonParent != null}");
                        
                        if (slotUI != null || button != null || slotUIParent != null || buttonParent != null)
                        {
                            clickedOnUIElement = true;
                            Debug.Log($"[PlayerMovement] ✅ Click vào UI element: {result.gameObject.name}, cho phép UI xử lý");
                            break;
                        }
                    }
                    
                    if (clickedOnUIElement)
                    {
                        // Cho phép UI xử lý click, không chặn
                        Debug.Log("[PlayerMovement] Cho phép UI xử lý click, không chặn di chuyển player");
                        return;
                    }
                }
                
                Debug.Log("[PlayerMovement] ❌ Click bị chặn vì đang ở Toolbar (không phải UI element).");
                CancelMouseMovement();
                return;
            }

            // Kiểm tra click để hook cá khi đang chờ bite
            if (isWaitingForBiteClick)
            {
                HandleFishingBiteClick();
                CancelMouseMovement();
                return;
            }

            // Nếu cầm Fishing Rod, ưu tiên fishing
            if (IsFishingRodSelected() && TryTriggerFishing(Input.mousePosition))
            {
                CancelMouseMovement();
                return;
            }

            if (TryTriggerTreeChop(Input.mousePosition))
            {
                CancelMouseMovement();
                return;
            }

            if (TryTriggerRockMine(Input.mousePosition))
            {
                CancelMouseMovement();
                return;
            }

            var cam = Camera.main;
            var screenPos = Input.mousePosition;
            if (cam != null)
                screenPos.z = Mathf.Abs(transform.position.z - cam.transform.position.z);
            else
                screenPos.z = 10f;

            Vector3 mouseWorld = cam != null ? cam.ScreenToWorldPoint(screenPos) : screenPos;
            targetPosition = new Vector2(mouseWorld.x, mouseWorld.y);
            isMovingToMouse = true;
        }
    }

    private bool TryTriggerTreeChop(Vector3 mouseScreenPosition)
    {
        // Kiểm tra player có đang cầm Axe không
        if (!IsAxeSelected())
        {
            return false;
        }
        
        if (forestTreeTilemap == null || anim == null)
        {
            if (forestTreeTilemap == null)
                Debug.LogWarning("[PlayerMovement] TryTriggerTreeChop failed: forestTreeTilemap chưa được gán.");
            if (anim == null)
                Debug.LogWarning("[PlayerMovement] TryTriggerTreeChop failed: animator null.");
            return false;
        }

        var cam = Camera.main;
        if (cam == null)
        {
            Debug.LogWarning("[PlayerMovement] TryTriggerTreeChop failed: Camera.main null.");
            return false;
        }

        var worldPos = cam.ScreenToWorldPoint(mouseScreenPosition);
        worldPos.z = 0f;

        Vector3Int cell = forestTreeTilemap.WorldToCell(worldPos);
        var tileAtCell = forestTreeTilemap.GetTile(cell);
        
        // Nếu cell click không có tile, tìm trong vùng lân cận (cây có thể lớn hơn 1 cell)
        if (tileAtCell == null)
        {
            Vector3Int[] searchArea = new Vector3Int[] {
                cell + Vector3Int.up,
                cell + Vector3Int.down,
                cell + Vector3Int.left,
                cell + Vector3Int.right,
                cell + new Vector3Int(1, 1, 0),
                cell + new Vector3Int(-1, 1, 0),
                cell + new Vector3Int(1, -1, 0),
                cell + new Vector3Int(-1, -1, 0),
                cell + new Vector3Int(0, 2, 0),  // cây cao
                cell + new Vector3Int(0, -2, 0)
            };
            
            foreach (var neighbor in searchArea)
            {
                var neighborTile = forestTreeTilemap.GetTile(neighbor);
                if (neighborTile != null)
                {
                    cell = neighbor;
                    tileAtCell = neighborTile;
                    Debug.Log($"[PlayerMovement] Tìm thấy tile ở cell lân cận {neighbor}: {neighborTile.name}");
                    break;
                }
            }
        }
        
        if (tileAtCell == null)
        {
            Debug.Log($"[PlayerMovement] TryTriggerTreeChop: không tìm thấy cây quanh cell {cell}");
            return false;
        }

        Vector3 cellCenter = forestTreeTilemap.GetCellCenterWorld(cell);
        Vector2 cellCenter2D = new Vector2(cellCenter.x, cellCenter.y);
        float distance = Vector2.Distance(Position, cellCenter2D);
        if (distance > treeInteractDistance)
        {
            Debug.Log($"[PlayerMovement] TryTriggerTreeChop: quá xa ({distance:F2} > {treeInteractDistance})");
            return false;
        }

        Debug.Log($"[PlayerMovement] Tree chop triggered at cell {cell} (world {cellCenter2D}). LastMoveDir={lastMoveDirection}");
        PlayAxeAnimation(lastMoveDirection);
        
        // Gọi TreeManager để xử lý
        if (treeManager != null)
        {
            treeManager.HandleTreeChop(cell, tileAtCell);
        }
        else
        {
            Debug.LogWarning("[PlayerMovement] TreeManager chưa được gán!");
        }
        
        return true;
    }

    private void CancelMouseMovement()
    {
        isMovingToMouse = false;
        input = Vector2.zero;
        if (rb != null) rb.velocity = Vector2.zero;
        targetPosition = rb != null ? rb.position : targetPosition;
    }

    private static readonly List<RaycastResult> toolbarRaycastResults = new List<RaycastResult>();

    private bool IsPointerOverToolbar()
    {
        if (toolbarUIRoot != null && toolbarUIRoot.gameObject.activeInHierarchy)
        {
            var cam = GetCanvasCamera(toolbarUIRoot);
            bool insideRect = RectTransformUtility.RectangleContainsScreenPoint(toolbarUIRoot, Input.mousePosition, cam);
            if (insideRect)
            {
                Debug.Log("[PlayerMovement] Pointer nằm trong Toolbar Rect.");
                return true;
            }
        }

        if (EventSystem.current == null)
            return false;

        toolbarRaycastResults.Clear();
        var pointerData = new PointerEventData(EventSystem.current) { position = Input.mousePosition };
        EventSystem.current.RaycastAll(pointerData, toolbarRaycastResults);
        for (int i = 0; i < toolbarRaycastResults.Count; i++)
        {
            if (toolbarRaycastResults[i].gameObject.GetComponentInParent<Toolbar_UI>() != null)
            {
                Debug.Log("[PlayerMovement] Pointer raycast trúng Toolbar element: " + toolbarRaycastResults[i].gameObject.name);
                return true;
            }
        }
        return false;
    }
    
    /// <summary>
    /// Kiểm tra xem click có vào wizard panel (hoặc các element tương tác của nó) không
    /// </summary>
    private bool IsPointerOverWizardPanel()
    {
        if (EventSystem.current == null)
            return false;
        
        // Tìm UsernameWizard component
        UsernameWizard wizard = FindObjectOfType<UsernameWizard>();
        if (wizard == null)
            return false;
        
        // Kiểm tra xem wizard panel có đang active không
        // Tìm GameObject có tên "WizardPanel"
        GameObject wizardPanel = GameObject.Find("WizardPanel");
        if (wizardPanel == null || !wizardPanel.activeInHierarchy)
            return false;
        
        // Raycast để kiểm tra xem click có vào wizard panel hoặc các element con của nó không
        PointerEventData pointerData = new PointerEventData(EventSystem.current)
        {
            position = Input.mousePosition
        };
        List<RaycastResult> results = new List<RaycastResult>();
        EventSystem.current.RaycastAll(pointerData, results);
        
        foreach (var result in results)
        {
            // Kiểm tra xem có phải là wizard panel hoặc element con của nó không
            if (result.gameObject.transform.IsChildOf(wizardPanel.transform) || 
                result.gameObject == wizardPanel)
            {
                // Kiểm tra xem có phải là element tương tác không (InputField, Button)
                if (result.gameObject.GetComponent<InputField>() != null ||
                    result.gameObject.GetComponent<Button>() != null ||
                    result.gameObject.GetComponentInParent<InputField>() != null ||
                    result.gameObject.GetComponentInParent<Button>() != null)
                {
                    Debug.Log($"[PlayerMovement] Click vào element tương tác của wizard panel: {result.gameObject.name}");
                    return true;
                }
            }
        }
        
        return false;
    }

    private Camera GetCanvasCamera(RectTransform rect)
    {
        var canvas = rect.GetComponentInParent<Canvas>();
        if (canvas != null)
        {
            if (canvas.renderMode == RenderMode.ScreenSpaceOverlay)
                return null;
            if (canvas.worldCamera != null)
                return canvas.worldCamera;
        }
        return Camera.main;
    }

    private void HandleKeyboardInput()
    {
        float moveX = Input.GetAxisRaw("Horizontal");
        float moveY = Input.GetAxisRaw("Vertical");

        if (Mathf.Abs(moveX) > 0.01f || Mathf.Abs(moveY) > 0.01f)
        {
            keyboardInputThisFrame = true;
            CancelMouseMovement();
            input.x = moveX;
            input.y = moveY;
            input.Normalize();
            if (input != Vector2.zero)
                lastMoveDirection = input;
        }
    }

    private void HandleOverridePriority()
    {
        if (isMovingToMouse && (Input.GetAxisRaw("Horizontal") != 0 || Input.GetAxisRaw("Vertical") != 0))
        {
            isMovingToMouse = false;
        }
    }

    private void HandleMovementInput()
    {
        if (isMovingToMouse)
        {
            input = (targetPosition - rb.position).normalized;

            if (Vector2.Distance(rb.position, targetPosition) <= 0.05f)
            {
                lastMoveDirection = input;
                input = Vector2.zero;
                isMovingToMouse = false;
            }
        }
        else if (!keyboardInputThisFrame)
        {
            input = Vector2.zero;
        }

        keyboardInputThisFrame = false;
        
        // Hủy fishing bite nếu player di chuyển
        if (input.magnitude > 0.1f && isWaitingForBiteClick)
        {
            HideFishingBiteIcon();
            if (fishingBiteRoutine != null)
            {
                StopCoroutine(fishingBiteRoutine);
                fishingBiteRoutine = null;
            }
            Debug.Log("[PlayerMovement] Hủy fishing bite vì player di chuyển");
        }
    }

    private void HandleFlip()
    {
        if (input.x > 0 && !facingLeft || input.x < 0 && facingLeft)
        {
            Vector3 scale = transform.localScale;
            scale.x *= -1;
            transform.localScale = scale;
            facingLeft = !facingLeft;
        }
    }

    private void HandleAnimation()
    {
        anim.SetFloat("MoveX", input.x);
        anim.SetFloat("MoveY", input.y);
        anim.SetFloat("MoveMagnitude", input.magnitude);
        anim.SetFloat("LastMoveX", lastMoveDirection.x);
        anim.SetFloat("LastMoveY", lastMoveDirection.y);
        
        // Ẩn icon nếu không còn ở state WaitingFish
        if (isWaitingForBiteClick && anim != null && anim.runtimeAnimatorController != null)
        {
            var stateInfo = anim.GetCurrentAnimatorStateInfo(0);
            bool isWaiting = !string.IsNullOrEmpty(fishingWaitingStateName) && stateInfo.IsName(fishingWaitingStateName);
            if (!isWaiting)
            {
                HideFishingBiteIcon();
                if (fishingBiteRoutine != null)
                {
                    StopCoroutine(fishingBiteRoutine);
                    fishingBiteRoutine = null;
                }
            }
        }
        
        // Force set lại FishingX và FishingY khi đang ở state PlayerCapturedNoFish (đặc biệt cho Side direction)
        if (anim != null && !string.IsNullOrEmpty(fishingCapturedNoFishStateName))
        {
            var stateInfo = anim.GetCurrentAnimatorStateInfo(0);
            bool isInCapturedNoFish = stateInfo.IsName(fishingCapturedNoFishStateName);
            
            if (isInCapturedNoFish)
            {
                // Nếu đã lưu giá trị Side (1, 0), force set lại mỗi frame khi đang ở state này
                if (Mathf.Approximately(savedFishingX, 1f) && Mathf.Approximately(savedFishingY, 0f))
                {
                    anim.SetFloat(fishingBlendXParam, 1f);
                    anim.SetFloat(fishingBlendYParam, 0f);
                }
            }
        }
    }

    private void PlayAxeAnimation(Vector2 direction)
    {
        if (anim == null)
            return;

        if (direction == Vector2.zero)
            direction = Vector2.down;
        else if (Mathf.Abs(direction.x) >= Mathf.Abs(direction.y))
            direction = new Vector2(Mathf.Sign(direction.x), 0f);
        else
            direction = new Vector2(0f, Mathf.Sign(direction.y));

        Debug.Log($"[PlayerMovement] PlayAxeAnimation dir={direction}");

        // Nếu chặt ngang, flip player theo hướng và luôn dùng AxeX = 1
        float axeX = direction.x;
        float axeY = direction.y;
        
        if (Mathf.Abs(direction.x) > Mathf.Abs(direction.y))
        {
            // Flip player theo hướng chặt
            FaceDirectionInstant(direction.x);
            // Luôn dùng AxeX = 1 vì đã flip player rồi
            axeX = 1f;
            axeY = 0f;
        }

        if (!string.IsNullOrEmpty(axeBlendXParam))
            anim.SetFloat(axeBlendXParam, axeX);
        if (!string.IsNullOrEmpty(axeBlendYParam))
            anim.SetFloat(axeBlendYParam, axeY);

        // Play trực tiếp state để animation chạy ngay từ đầu
        anim.Play("AxeBlend", 0, 0f);
        Debug.Log($"[PlayerMovement] Play AxeBlend (AxeX={axeX}, AxeY={axeY})");
    }

    private void FaceDirectionInstant(float horizontalDir)
    {
        // Đảo logic: hướng phải (>0) thì facingLeft=false, hướng trái (<0) thì facingLeft=true
        if (horizontalDir > 0f && !facingLeft || horizontalDir < 0f && facingLeft)
        {
            Vector3 scale = transform.localScale;
            scale.x *= -1;
            transform.localScale = scale;
            facingLeft = !facingLeft;
        }
    }

    public void LockInput(float duration)
    {
        inputLockedUntil = Mathf.Max(inputLockedUntil, Time.unscaledTime + duration);
        input = Vector2.zero;
        rb.velocity = Vector2.zero;
        isMovingToMouse = false;
    }

    private bool IsAxeSelected()
    {
        if (toolbar == null) return false;
        string itemName = toolbar.GetSelectedItemName();
        if (string.IsNullOrEmpty(itemName)) return false;
        
        // Kiểm tra tên item có phải "Axe" không
        return itemName.Equals("Axe", System.StringComparison.OrdinalIgnoreCase);
    }

    private bool IsPickaxeSelected()
    {
        if (toolbar == null) return false;
        string itemName = toolbar.GetSelectedItemName();
        if (string.IsNullOrEmpty(itemName)) return false;
        
        // Kiểm tra tên item có phải "Pickaxe" không
        return itemName.Equals("Pickaxe", System.StringComparison.OrdinalIgnoreCase);
    }

    public bool IsSickleSelected()
    {
        if (toolbar == null) return false;
        string itemName = toolbar.GetSelectedItemName();
        if (string.IsNullOrEmpty(itemName)) return false;
        
        // Kiểm tra tên item có phải "Sickle" không
        return itemName.Equals("Sickle", System.StringComparison.OrdinalIgnoreCase);
    }

    private bool IsFishingRodSelected()
    {
        if (toolbar == null)
        {
            Debug.Log("[PlayerMovement] IsFishingRodSelected: toolbar is null");
            return false;
        }
        string itemName = toolbar.GetSelectedItemName();
        if (string.IsNullOrEmpty(itemName))
        {
            Debug.Log("[PlayerMovement] IsFishingRodSelected: no item selected");
            return false;
        }

        // Chấp nhận cả "FishingRod" và "Fishing_Rod"
        bool isFishingRod = itemName.Equals("Fishing_Rod", System.StringComparison.OrdinalIgnoreCase) ||
                           itemName.Equals("FishingRod", System.StringComparison.OrdinalIgnoreCase);
        Debug.Log($"[PlayerMovement] IsFishingRodSelected: itemName='{itemName}', result={isFishingRod}");
        return isFishingRod;
    }

    #region Fishing

    private bool TryTriggerFishing(Vector3 mouseScreenPosition)
    {
        Debug.Log("[PlayerMovement] TryTriggerFishing called");
        
        // Hủy fishing bite nếu đang chờ
        if (isWaitingForBiteClick)
        {
            HideFishingBiteIcon();
            if (fishingBiteRoutine != null)
            {
                StopCoroutine(fishingBiteRoutine);
                fishingBiteRoutine = null;
            }
        }
        
        // Kiểm tra player có đang cầm Fishing Rod không
        if (!IsFishingRodSelected())
        {
            Debug.Log("[PlayerMovement] TryTriggerFishing: Không cầm Fishing Rod");
            return false;
        }

        // Tự động tìm water tilemap nếu chưa được gán
        if (waterTilemap == null)
        {
            Debug.Log("[PlayerMovement] waterTilemap chưa được gán, đang tìm tự động...");
            
            // Tìm theo tên
            if (!string.IsNullOrEmpty(waterTilemapName))
            {
                GameObject waterObj = GameObject.Find(waterTilemapName);
                if (waterObj != null)
                {
                    waterTilemap = waterObj.GetComponent<Tilemap>();
                    if (waterTilemap != null)
                    {
                        Debug.Log($"[PlayerMovement] Tìm thấy water tilemap theo tên: {waterTilemapName}");
                    }
                }
            }
            
            // Nếu vẫn chưa tìm thấy, tìm tất cả tilemap và chọn cái có tên chứa "water"
            if (waterTilemap == null)
            {
                Tilemap[] allTilemaps = FindObjectsOfType<Tilemap>();
                foreach (var tm in allTilemaps)
                {
                    if (tm != null && tm.name.ToLower().Contains("water"))
                    {
                        waterTilemap = tm;
                        Debug.Log($"[PlayerMovement] Tìm thấy water tilemap: {tm.name}");
                        break;
                    }
                }
            }
            
            if (waterTilemap == null)
            {
                Debug.LogWarning("[PlayerMovement] TryTriggerFishing failed: Không tìm thấy water tilemap. Hãy gán vào Inspector hoặc đặt tên tilemap chứa 'water'.");
                return false;
            }
        }

            if (anim == null)
        {
            Debug.LogWarning("[PlayerMovement] TryTriggerFishing failed: animator null.");
            return false;
        }

        // Chỉ cho phép câu cá khi đang ở state Idle (hoặc state được cấu hình)
        if (!string.IsNullOrEmpty(fishingAllowedStateName))
        {
            var stateInfo = anim.GetCurrentAnimatorStateInfo(0);
            if (!stateInfo.IsName(fishingAllowedStateName))
            {
                Debug.Log($"[PlayerMovement] TryTriggerFishing: chỉ cho phép khi đang ở state '{fishingAllowedStateName}', hiện tại không phải Idle.");
                return false;
            }
        }

        var cam = Camera.main;
        if (cam == null)
        {
            Debug.LogWarning("[PlayerMovement] TryTriggerFishing failed: Camera.main null.");
            return false;
        }

        var worldPos = cam.ScreenToWorldPoint(mouseScreenPosition);
        worldPos.z = 0f;

        Vector3Int cell = waterTilemap.WorldToCell(worldPos);
        var tileAtCell = waterTilemap.GetTile(cell);

        // Nếu cell click không có tile, tìm trong vùng lân cận
        if (tileAtCell == null)
        {
            Vector3Int[] searchArea = new Vector3Int[] {
                cell + Vector3Int.up,
                cell + Vector3Int.down,
                cell + Vector3Int.left,
                cell + Vector3Int.right,
                cell + new Vector3Int(1, 1, 0),
                cell + new Vector3Int(-1, 1, 0),
                cell + new Vector3Int(1, -1, 0),
                cell + new Vector3Int(-1, -1, 0)
            };

            foreach (var neighbor in searchArea)
            {
                var neighborTile = waterTilemap.GetTile(neighbor);
                if (neighborTile != null)
                {
                    cell = neighbor;
                    tileAtCell = neighborTile;
                    Debug.Log($"[PlayerMovement] Tìm thấy water tile ở cell lân cận {neighbor}: {neighborTile.name}");
                    break;
                }
            }
        }

        if (tileAtCell == null)
        {
            Debug.Log($"[PlayerMovement] TryTriggerFishing: không tìm thấy nước quanh cell {cell}. World pos: {worldPos}");
            return false;
        }

        Debug.Log($"[PlayerMovement] Tìm thấy water tile: {tileAtCell.name} tại cell {cell}");

        Vector3 cellCenter = waterTilemap.GetCellCenterWorld(cell);
        Vector2 cellCenter2D = new Vector2(cellCenter.x, cellCenter.y);
        float distance = Vector2.Distance(Position, cellCenter2D);
        Debug.Log($"[PlayerMovement] Khoảng cách đến water: {distance:F2}, limit: {fishingInteractDistance}");
        
        if (distance > fishingInteractDistance)
        {
            Debug.Log($"[PlayerMovement] TryTriggerFishing: quá xa ({distance:F2} > {fishingInteractDistance})");
            return false;
        }

        // Tính hướng từ player đến vị trí click (không di chuyển player)
        Vector2 directionFromPlayer = (cellCenter2D - Position).normalized;
        if (directionFromPlayer == Vector2.zero)
        {
            directionFromPlayer = lastMoveDirection;
        }

        Debug.Log($"[PlayerMovement] Fishing triggered at cell {cell} (world {cellCenter2D}). Direction={directionFromPlayer}, Player pos: {Position}");

        // Play fishing animation với hướng từ player đến click
        PlayFishingAnimation(directionFromPlayer);
        
        // Bắt đầu coroutine chờ cá cắn câu (hiện icon sau 2-5s)
        if (fishingBiteRoutine != null)
        {
            StopCoroutine(fishingBiteRoutine);
        }
        fishingBiteRoutine = StartCoroutine(WaitForFishBite());
        
        return true;
    }

    private void PlayFishingAnimation(Vector2 direction)
    {
        if (anim == null)
            return;

        if (direction == Vector2.zero)
            direction = Vector2.down;
        else if (Mathf.Abs(direction.x) >= Mathf.Abs(direction.y))
            direction = new Vector2(Mathf.Sign(direction.x), 0f);
        else
            direction = new Vector2(0f, Mathf.Sign(direction.y));

        Debug.Log($"[PlayerMovement] PlayFishingAnimation dir={direction}");

        float fishingX = direction.x;
        float fishingY = direction.y;

        // Xử lý cho 3 hướng: Up, Down, Side (Left/Right dùng chung)
        if (Mathf.Abs(direction.x) > Mathf.Abs(direction.y))
        {
            // Hướng ngang (Left hoặc Right) -> dùng Side animation
            FaceDirectionInstant(direction.x);
            fishingX = 1f; // Side animation (dùng cho cả left và right, mirror sẽ xử lý)
            fishingY = 0f;
        }
        else if (direction.y > 0)
        {
            // Hướng lên -> Up animation
            fishingX = 0f;
            fishingY = 1f;
        }
        else
        {
            // Hướng xuống -> Down animation
            fishingX = 0f;
            fishingY = -1f;
        }

        if (!string.IsNullOrEmpty(fishingBlendXParam))
            anim.SetFloat(fishingBlendXParam, fishingX);
        if (!string.IsNullOrEmpty(fishingBlendYParam))
            anim.SetFloat(fishingBlendYParam, fishingY);

        // Play casting animation (FishingBlend)
        if (!string.IsNullOrEmpty(fishingBlendStateName))
        {
            // Kiểm tra xem state có tồn tại không
            bool stateExists = false;
            if (anim != null && anim.runtimeAnimatorController != null)
            {
                foreach (var state in anim.runtimeAnimatorController.animationClips)
                {
                    // Không thể check state name trực tiếp, nhưng có thể thử play
                }
            }
            
            try
            {
                anim.Play(fishingBlendStateName, 0, 0f);
                Debug.Log($"[PlayerMovement] ✅ Đã play {fishingBlendStateName} (FishingX={fishingX}, FishingY={fishingY})");
            }
            catch (System.Exception e)
            {
                Debug.LogError($"[PlayerMovement] ❌ Không tìm thấy animation state '{fishingBlendStateName}'. Hãy tạo state này trong Animator. Lỗi: {e.Message}");
            }
        }
        else
        {
            Debug.LogWarning("[PlayerMovement] fishingBlendStateName chưa được set!");
        }
    }

    private IEnumerator WaitForFishBite()
    {
        // Delay ngẫu nhiên từ minBiteDelay đến maxBiteDelay
        float delay = Random.Range(minBiteDelay, maxBiteDelay);
        Debug.Log($"[PlayerMovement] Fishing: chờ cá cắn câu trong {delay:F2}s");
        yield return new WaitForSeconds(delay);

        // Kiểm tra vẫn đang ở state WaitingFish
        if (anim == null)
            yield break;

        var stateInfo = anim.GetCurrentAnimatorStateInfo(0);
        bool isWaiting = !string.IsNullOrEmpty(fishingWaitingStateName) && stateInfo.IsName(fishingWaitingStateName);
        if (!isWaiting)
        {
            Debug.Log("[PlayerMovement] Fish bite bị hủy vì không còn ở state WaitingFish");
            yield break;
        }

        // Hiện icon chấm than trên đầu player
        ShowFishingBiteIcon();
        isWaitingForBiteClick = true;
        Debug.Log("[PlayerMovement] Fish bite! Hiện icon, chờ click để hook");

        fishingBiteRoutine = null;
    }

    private void ShowFishingBiteIcon()
    {
        if (fishingBiteIcon != null)
        {
            fishingBiteIcon.SetActive(true);
            UpdateFishingBiteIcon();
        }
    }

    private void HideFishingBiteIcon()
    {
        if (fishingBiteIcon != null)
        {
            fishingBiteIcon.SetActive(false);
        }
        isWaitingForBiteClick = false;
    }

    private void UpdateFishingBiteIcon()
    {
        if (fishingBiteIcon != null && fishingBiteIcon.activeSelf)
        {
            // Đặt icon trên đầu player
            Vector3 iconPos = transform.position;
            iconPos.y += fishingIconYOffset;
            fishingBiteIcon.transform.position = iconPos;
        }
    }

    private void HandleFishingBiteClick()
    {
        if (!isWaitingForBiteClick)
            return;

        Debug.Log("[PlayerMovement] Click để hook cá!");

        // Ẩn icon
        HideFishingBiteIcon();

        // Kiểm tra vẫn đang ở state WaitingFish
        if (anim == null)
            return;

        var stateInfo = anim.GetCurrentAnimatorStateInfo(0);
        bool isWaiting = !string.IsNullOrEmpty(fishingWaitingStateName) && stateInfo.IsName(fishingWaitingStateName);
        
        // Debug: Log state hiện tại và MoveMagnitude
        Debug.Log($"[PlayerMovement] State hiện tại: '{stateInfo.fullPathHash}' (IsName WaitingFish: {isWaiting})");
        float moveMag = anim.GetFloat("MoveMagnitude");
        Debug.Log($"[PlayerMovement] MoveMagnitude: {moveMag}, Input: {input}");
        
        if (!isWaiting)
        {
            Debug.Log($"[PlayerMovement] Không thể hook vì không còn ở state WaitingFish. State hiện tại: {stateInfo.fullPathHash}");
            return;
        }

        // Đảm bảo input = 0 để tránh transition MoveMagnitude chặn transition FishingHooked
        input = Vector2.zero;
        if (rb != null) rb.velocity = Vector2.zero;
        anim.SetFloat("MoveMagnitude", 0f);
        Debug.Log("[PlayerMovement] Đã reset input và MoveMagnitude về 0 để đảm bảo transition FishingHooked không bị chặn");

        // Kiểm tra và log giá trị FishingX và FishingY hiện tại (để đảm bảo blendtree nhận đúng hướng)
        float currentFishingX = anim.GetFloat(fishingBlendXParam);
        float currentFishingY = anim.GetFloat(fishingBlendYParam);
        Debug.Log($"[PlayerMovement] 🎣 Giá trị FishingX={currentFishingX}, FishingY={currentFishingY} (TRƯỚC KHI TRIGGER)");
        
        // Verify các giá trị hợp lệ (phải là một trong: Up(0,1), Down(0,-1), Side(1,0))
        bool isValidDirection = (currentFishingX == 0f && currentFishingY == 1f) ||  // Up
                                (currentFishingX == 0f && currentFishingY == -1f) || // Down
                                (currentFishingX == 1f && currentFishingY == 0f);     // Side
        
        // Nếu giá trị không hợp lệ, có thể bị reset - cần tìm lại từ lastMoveDirection
        if (!isValidDirection)
        {
            Debug.LogWarning($"[PlayerMovement] ⚠️ FishingX/FishingY có giá trị không hợp lệ: ({currentFishingX}, {currentFishingY}). " +
                           $"Đang tính toán lại từ lastMoveDirection...");
            
            // Tính toán lại từ lastMoveDirection
            Vector2 direction = lastMoveDirection;
            if (direction == Vector2.zero)
                direction = Vector2.down;
            else if (Mathf.Abs(direction.x) >= Mathf.Abs(direction.y))
                direction = new Vector2(Mathf.Sign(direction.x), 0f);
            else
                direction = new Vector2(0f, Mathf.Sign(direction.y));
            
            if (Mathf.Abs(direction.x) > Mathf.Abs(direction.y))
            {
                currentFishingX = 1f;
                currentFishingY = 0f;
            }
            else if (direction.y > 0)
            {
                currentFishingX = 0f;
                currentFishingY = 1f;
            }
            else
            {
                currentFishingX = 0f;
                currentFishingY = -1f;
            }
            Debug.Log($"[PlayerMovement] 🔄 Đã tính toán lại: FishingX={currentFishingX}, FishingY={currentFishingY}");
        }
        
        string directionName = currentFishingY == 1f ? "Up" : (currentFishingY == -1f ? "Down" : "Side");
        Debug.Log($"[PlayerMovement] ✅ Hướng sẽ dùng: {directionName} (FishingX={currentFishingX}, FishingY={currentFishingY})");
        
        // FORCE SET lại FishingX và FishingY ngay trước khi trigger để đảm bảo giá trị đúng
        // (có thể bị reset bởi transition hoặc code khác)
        anim.SetFloat(fishingBlendXParam, currentFishingX);
        anim.SetFloat(fishingBlendYParam, currentFishingY);
        Debug.Log($"[PlayerMovement] 🔧 Đã FORCE SET FishingX={currentFishingX}, FishingY={currentFishingY} trước khi trigger");

        // Trigger FishingHooked animation
        if (string.IsNullOrEmpty(fishingHookedTrigger))
        {
            Debug.LogWarning("[PlayerMovement] ⚠️ fishingHookedTrigger chưa được set trong Inspector.");
            return;
        }

        // Debug: Liệt kê tất cả parameters để tìm trigger
        if (anim != null && anim.runtimeAnimatorController != null)
        {
            Debug.Log($"[PlayerMovement] 🔍 Đang tìm trigger '{fishingHookedTrigger}'. Danh sách TẤT CẢ parameters:");
            bool foundTrigger = false;
            string allTriggerNames = "";
            foreach (var param in anim.parameters)
            {
                bool isMatch = param.name.Equals(fishingHookedTrigger, System.StringComparison.Ordinal);
                string matchMark = isMatch ? " ✅ MATCH!" : "";
                Debug.Log($"  - Parameter: '{param.name}' (Type: {param.type}){matchMark}");
                if (param.type == UnityEngine.AnimatorControllerParameterType.Trigger)
                {
                    if (allTriggerNames.Length > 0) allTriggerNames += ", ";
                    allTriggerNames += $"'{param.name}'";
                    if (isMatch)
                    {
                        foundTrigger = true;
                    }
                }
            }
            
            if (!foundTrigger)
            {
                Debug.LogError($"[PlayerMovement] ❌ KHÔNG TÌM THẤY trigger '{fishingHookedTrigger}' trong Animator!");
                Debug.LogError($"[PlayerMovement] Các trigger có sẵn: {allTriggerNames}");
                Debug.LogError($"[PlayerMovement] ⚠️ Hãy:\n" +
                             $"1. Mở Animator Controller của Player\n" +
                             $"2. Tab Parameters → Click '+' → Chọn 'Trigger'\n" +
                             $"3. Đặt tên CHÍNH XÁC: '{fishingHookedTrigger}' (không có khoảng trắng, đúng chữ hoa/thường)\n" +
                             $"4. Save Animator Controller (Ctrl+S)\n" +
                             $"5. Kiểm tra lại tên trong Inspector của PlayerMovement");
                return;
            }
        }

        // Reset trigger trước (nếu đang active) rồi mới set lại để đảm bảo trigger được nhận diện
        anim.ResetTrigger(fishingHookedTrigger);
        
        // Set trigger (đã verify tồn tại)
        anim.SetTrigger(fishingHookedTrigger);
        Debug.Log($"[PlayerMovement] ✅ Đã set trigger '{fishingHookedTrigger}' để chuyển sang Hooked state");
        
        // Set lại FishingX và FishingY ngay sau khi trigger (để đảm bảo không bị reset bởi transition)
        // Lưu giá trị vào biến để dùng trong coroutine
        float savedFishingX = currentFishingX;
        float savedFishingY = currentFishingY;
        
        // Debug: Kiểm tra state sau khi set trigger (sau 1 frame)
        StartCoroutine(CheckStateAfterTrigger(savedFishingX, savedFishingY));
    }
    
    private IEnumerator CheckStateAfterTrigger(float expectedFishingX, float expectedFishingY)
    {
        yield return null; // Đợi 1 frame để Animator xử lý transition
        
        if (anim != null)
        {
            // Set lại FishingX và FishingY ngay sau transition để đảm bảo không bị reset
            anim.SetFloat(fishingBlendXParam, expectedFishingX);
            anim.SetFloat(fishingBlendYParam, expectedFishingY);
            Debug.Log($"[PlayerMovement] 🔧 Đã FORCE SET lại FishingX={expectedFishingX}, FishingY={expectedFishingY} sau transition");
            
            var stateInfo = anim.GetCurrentAnimatorStateInfo(0);
            Debug.Log($"[PlayerMovement] 🔍 State sau khi set trigger: '{stateInfo.fullPathHash}' (normalizedTime: {stateInfo.normalizedTime})");
            
            // Kiểm tra giá trị FishingX và FishingY sau transition (để đảm bảo blendtree nhận đúng)
            float fishingXAfter = anim.GetFloat(fishingBlendXParam);
            float fishingYAfter = anim.GetFloat(fishingBlendYParam);
            Debug.Log($"[PlayerMovement] 🎣 Giá trị FishingX/FishingY sau khi force set: ({fishingXAfter}, {fishingYAfter})");
            
            // Verify giá trị có đúng không
            if (Mathf.Approximately(fishingXAfter, expectedFishingX) && Mathf.Approximately(fishingYAfter, expectedFishingY))
            {
                string dirName = expectedFishingY == 1f ? "Up" : (expectedFishingY == -1f ? "Down" : "Side");
                Debug.Log($"[PlayerMovement] ✅ Parameters đúng: {dirName} (FishingX={fishingXAfter}, FishingY={fishingYAfter})");
            }
            else
            {
                Debug.LogError($"[PlayerMovement] ❌ Parameters KHÔNG ĐÚNG! Mong đợi: ({expectedFishingX}, {expectedFishingY}), " +
                             $"Nhận được: ({fishingXAfter}, {fishingYAfter})");
            }
            
            // Kiểm tra xem có phải FishingHooked state không
            bool isHooked = !string.IsNullOrEmpty(fishingHookedStateName) && stateInfo.IsName(fishingHookedStateName);
            if (isHooked)
            {
                // Lưu giá trị FishingX và FishingY để dùng lại khi success/fail
                savedFishingX = expectedFishingX;
                savedFishingY = expectedFishingY;
                Debug.Log($"[PlayerMovement] 🎣 Đã vào FishingHooked state! Đã lưu hướng: FishingX={savedFishingX}, FishingY={savedFishingY}");
                StartFishingMinigame();
            }
            
            // Tạm thời log thông tin state để debug
            Debug.Log($"[PlayerMovement] State info - Length: {stateInfo.length}s, Speed: {stateInfo.speed}, IsLooping: {stateInfo.loop}");
            
            // Set lại một lần nữa sau 0.1s để đảm bảo (nếu có code nào đó reset)
            yield return new WaitForSeconds(0.1f);
            anim.SetFloat(fishingBlendXParam, expectedFishingX);
            anim.SetFloat(fishingBlendYParam, expectedFishingY);
            
            var stateInfoAfter = anim.GetCurrentAnimatorStateInfo(0);
            if (stateInfo.fullPathHash != stateInfoAfter.fullPathHash)
            {
                Debug.Log($"[PlayerMovement] ⚠️ State đã thay đổi sau 0.1s. Có thể transition không thành công hoặc đã chuyển sang state khác.");
            }
            else
            {
                Debug.Log($"[PlayerMovement] ✅ State ổn định, đang ở state: '{stateInfoAfter.fullPathHash}'");
            }
        }
    }
    
    private void StartFishingMinigame()
    {
        if (fishingMinigame == null)
        {
            Debug.LogWarning("[PlayerMovement] ⚠️ FishingMinigame chưa được gán! Hãy kéo FishingMinigame GameObject vào Inspector.");
            return;
        }
        
        // Kết nối events nếu chưa kết nối
        fishingMinigame.OnMinigameSuccess.RemoveListener(OnFishingMinigameSuccess);
        fishingMinigame.OnMinigameFail.RemoveListener(OnFishingMinigameFail);
        fishingMinigame.OnMinigameSuccess.AddListener(OnFishingMinigameSuccess);
        fishingMinigame.OnMinigameFail.AddListener(OnFishingMinigameFail);
        
        fishingMinigame.StartMinigame();
        Debug.Log("[PlayerMovement] 🎮 Fishing minigame started!");
    }
    
    private void OnFishingMinigameSuccess()
    {
        Debug.Log("[PlayerMovement] ✅ Fishing minigame success! Fish caught!");
        
        // Random cá và thêm vào inventory
        if (fishManager != null)
        {
            ItemData caughtFish = fishManager.GetRandomFishItemData();
            if (caughtFish != null)
            {
                // Tìm Player component nếu chưa được gán
                if (player == null)
                {
                    player = GetComponent<Player>();
                    if (player == null)
                    {
                        player = FindObjectOfType<Player>();
                    }
                }
                
                // Thêm cá vào inventory
                if (player != null && player.inventory != null)
                {
                    player.inventory.AddByData(caughtFish);
                    Debug.Log($"[PlayerMovement] ✅ Đã thêm cá '{caughtFish.itemName}' vào inventory!");
                }
                else
                {
                    Debug.LogWarning("[PlayerMovement] ⚠️ Không tìm thấy Player hoặc inventory để thêm cá!");
                }
            }
        }
        else
        {
            Debug.LogWarning("[PlayerMovement] ⚠️ FishManager chưa được gán! Không thể thêm cá vào inventory.");
        }
        
        // Trigger CapturedFish animation
        if (anim != null)
        {
            // Dùng giá trị đã lưu khi vào FishingHooked (đảm bảo đúng hướng)
            float currentFishingX = savedFishingX;
            float currentFishingY = savedFishingY;
            
            // Nếu giá trị đã lưu không hợp lệ, thử lấy từ animator hiện tại
            if (!((Mathf.Approximately(currentFishingX, 0f) && Mathf.Approximately(currentFishingY, 1f)) ||  // Up
                  (Mathf.Approximately(currentFishingX, 0f) && Mathf.Approximately(currentFishingY, -1f)) || // Down
                  (Mathf.Approximately(currentFishingX, 1f) && Mathf.Approximately(currentFishingY, 0f))))   // Side
            {
                // Thử lấy từ animator
                currentFishingX = anim.GetFloat(fishingBlendXParam);
                currentFishingY = anim.GetFloat(fishingBlendYParam);
                
                // Nếu vẫn không hợp lệ, tính lại từ lastMoveDirection
                if (!((Mathf.Approximately(currentFishingX, 0f) && Mathf.Approximately(currentFishingY, 1f)) ||
                      (Mathf.Approximately(currentFishingX, 0f) && Mathf.Approximately(currentFishingY, -1f)) ||
                      (Mathf.Approximately(currentFishingX, 1f) && Mathf.Approximately(currentFishingY, 0f))))
                {
                    Vector2 direction = lastMoveDirection;
                    if (direction == Vector2.zero)
                    {
                        direction = Vector2.down;
                    }
                    else
                    {
                        // Normalize và xác định hướng chính
                        if (Mathf.Abs(direction.x) >= Mathf.Abs(direction.y))
                        {
                            // Hướng ngang (Side)
                            direction = new Vector2(Mathf.Sign(direction.x), 0f);
                        }
                        else
                        {
                            // Hướng dọc
                            direction = new Vector2(0f, Mathf.Sign(direction.y));
                        }
                    }
                    
                    // Set FishingX và FishingY dựa trên hướng
                    if (Mathf.Abs(direction.x) > 0.1f) // Side (Left hoặc Right)
                    {
                        currentFishingX = 1f;
                        currentFishingY = 0f;
                    }
                    else if (direction.y > 0.1f) // Up
                    {
                        currentFishingX = 0f;
                        currentFishingY = 1f;
                    }
                    else // Down
                    {
                        currentFishingX = 0f;
                        currentFishingY = -1f;
                    }
                }
            }
            
            // Force set lại FishingX và FishingY trước khi trigger
            anim.SetFloat(fishingBlendXParam, currentFishingX);
            anim.SetFloat(fishingBlendYParam, currentFishingY);
            
            // Reset trigger trước rồi mới set
            if (!string.IsNullOrEmpty(fishingCapturedFishTrigger))
            {
                anim.ResetTrigger(fishingCapturedFishTrigger);
                anim.SetTrigger(fishingCapturedFishTrigger);
            }
            else
            {
                Debug.LogWarning("[PlayerMovement] ⚠️ fishingCapturedFishTrigger chưa được set!");
            }
            
            // Set lại FishingX và FishingY sau 1 frame để đảm bảo không bị reset
            StartCoroutine(SetFishingDirectionAfterTransition(currentFishingX, currentFishingY));
        }
    }
    
    private void OnFishingMinigameFail()
    {
        Debug.Log("[PlayerMovement] ❌ Fishing minigame failed! Fish escaped!");
        
        // Trigger CapturedNoFish animation
        if (anim != null)
        {
            // Dùng giá trị đã lưu khi vào FishingHooked (đảm bảo đúng hướng)
            float currentFishingX = savedFishingX;
            float currentFishingY = savedFishingY;
            
            // Nếu giá trị đã lưu không hợp lệ, thử lấy từ animator hiện tại
            if (!((Mathf.Approximately(currentFishingX, 0f) && Mathf.Approximately(currentFishingY, 1f)) ||  // Up
                  (Mathf.Approximately(currentFishingX, 0f) && Mathf.Approximately(currentFishingY, -1f)) || // Down
                  (Mathf.Approximately(currentFishingX, 1f) && Mathf.Approximately(currentFishingY, 0f))))   // Side
            {
                // Thử lấy từ animator
                currentFishingX = anim.GetFloat(fishingBlendXParam);
                currentFishingY = anim.GetFloat(fishingBlendYParam);
                
                // Nếu vẫn không hợp lệ, tính lại từ lastMoveDirection
                if (!((Mathf.Approximately(currentFishingX, 0f) && Mathf.Approximately(currentFishingY, 1f)) ||
                      (Mathf.Approximately(currentFishingX, 0f) && Mathf.Approximately(currentFishingY, -1f)) ||
                      (Mathf.Approximately(currentFishingX, 1f) && Mathf.Approximately(currentFishingY, 0f))))
                {
                    Vector2 direction = lastMoveDirection;
                    if (direction == Vector2.zero)
                    {
                        direction = Vector2.down;
                    }
                    else
                    {
                        // Normalize và xác định hướng chính
                        if (Mathf.Abs(direction.x) >= Mathf.Abs(direction.y))
                        {
                            // Hướng ngang (Side)
                            direction = new Vector2(Mathf.Sign(direction.x), 0f);
                        }
                        else
                        {
                            // Hướng dọc
                            direction = new Vector2(0f, Mathf.Sign(direction.y));
                        }
                    }
                    
                    // Set FishingX và FishingY dựa trên hướng
                    if (Mathf.Abs(direction.x) > 0.1f) // Side (Left hoặc Right)
                    {
                        currentFishingX = 1f;
                        currentFishingY = 0f;
                    }
                    else if (direction.y > 0.1f) // Up
                    {
                        currentFishingX = 0f;
                        currentFishingY = 1f;
                    }
                    else // Down
                    {
                        currentFishingX = 0f;
                        currentFishingY = -1f;
                    }
                }
            }
            
            // Force set lại FishingX và FishingY nhiều lần trước khi trigger để đảm bảo
            anim.SetFloat(fishingBlendXParam, currentFishingX);
            anim.SetFloat(fishingBlendYParam, currentFishingY);
            anim.SetFloat(fishingBlendXParam, currentFishingX); // Set lại lần 2
            anim.SetFloat(fishingBlendYParam, currentFishingY); // Set lại lần 2
            
            // Reset trigger trước rồi mới set
            if (!string.IsNullOrEmpty(fishingCapturedNoFishTrigger))
            {
                anim.ResetTrigger(fishingCapturedNoFishTrigger);
                
                // Set lại FishingX và FishingY một lần nữa ngay trước khi trigger (đảm bảo không bị reset)
                anim.SetFloat(fishingBlendXParam, currentFishingX);
                anim.SetFloat(fishingBlendYParam, currentFishingY);
                
                anim.SetTrigger(fishingCapturedNoFishTrigger);
                
                // Set lại ngay sau khi trigger (trong cùng frame) - nhiều lần
                anim.SetFloat(fishingBlendXParam, currentFishingX);
                anim.SetFloat(fishingBlendYParam, currentFishingY);
                anim.SetFloat(fishingBlendXParam, currentFishingX);
                anim.SetFloat(fishingBlendYParam, currentFishingY);
            }
            else
            {
                Debug.LogWarning("[PlayerMovement] ⚠️ fishingCapturedNoFishTrigger chưa được set!");
            }
            
            // Set lại FishingX và FishingY sau 1 frame để đảm bảo không bị reset
            StartCoroutine(SetFishingDirectionAfterTransitionNoFish(currentFishingX, currentFishingY));
        }
        
        // Reset input và movement
        input = Vector2.zero;
        if (rb != null) rb.velocity = Vector2.zero;
        isMovingToMouse = false;
    }
    
    private IEnumerator SetFishingDirectionAfterTransition(float fishingX, float fishingY)
    {
        yield return null; // Đợi 1 frame để Animator xử lý transition
        
        if (anim != null)
        {
            // Set lại FishingX và FishingY sau transition để đảm bảo blendtree nhận đúng hướng
            anim.SetFloat(fishingBlendXParam, fishingX);
            anim.SetFloat(fishingBlendYParam, fishingY);
            Debug.Log($"[PlayerMovement] 🔧 Đã set lại FishingX={fishingX}, FishingY={fishingY} sau transition (frame 1)");
            
            // Set lại một lần nữa sau 0.1s để đảm bảo (nếu có code nào đó reset)
            yield return new WaitForSeconds(0.1f);
            anim.SetFloat(fishingBlendXParam, fishingX);
            anim.SetFloat(fishingBlendYParam, fishingY);
            Debug.Log($"[PlayerMovement] 🔧 Đã set lại FishingX={fishingX}, FishingY={fishingY} sau transition (0.1s)");
        }
    }
    
    private IEnumerator SetFishingDirectionAfterTransitionNoFish(float fishingX, float fishingY)
    {
        // Set lại ngay trong frame hiện tại (trước khi yield)
        if (anim != null)
        {
            anim.SetFloat(fishingBlendXParam, fishingX);
            anim.SetFloat(fishingBlendYParam, fishingY);
        }
        
        yield return null; // Đợi 1 frame để Animator xử lý transition
        
        if (anim != null)
        {
            // Kiểm tra xem đã vào state PlayerCapturedNoFish chưa
            var stateInfo = anim.GetCurrentAnimatorStateInfo(0);
            bool isInCapturedNoFish = !string.IsNullOrEmpty(fishingCapturedNoFishStateName) && stateInfo.IsName(fishingCapturedNoFishStateName);
            
            // Set lại FishingX và FishingY sau transition để đảm bảo blendtree nhận đúng hướng
            anim.SetFloat(fishingBlendXParam, fishingX);
            anim.SetFloat(fishingBlendYParam, fishingY);
            
            // Đặc biệt cho Side direction, set lại nhiều lần hơn
            if (Mathf.Approximately(fishingX, 1f) && Mathf.Approximately(fishingY, 0f))
            {
                // Force set Side direction nhiều lần
                for (int i = 0; i < 5; i++)
                {
                    anim.SetFloat(fishingBlendXParam, 1f);
                    anim.SetFloat(fishingBlendYParam, 0f);
                }
            }
            
            // Kiểm tra giá trị hiện tại
            float currentX = anim.GetFloat(fishingBlendXParam);
            float currentY = anim.GetFloat(fishingBlendYParam);
            if (!Mathf.Approximately(currentX, fishingX) || !Mathf.Approximately(currentY, fishingY))
            {
                // Force set lại
                anim.SetFloat(fishingBlendXParam, fishingX);
                anim.SetFloat(fishingBlendYParam, fishingY);
            }
            
            // Set lại liên tục trong một khoảng thời gian ngắn (đặc biệt cho Side)
            if (Mathf.Approximately(fishingX, 1f) && Mathf.Approximately(fishingY, 0f))
            {
                // Set lại mỗi 0.01s trong 0.1s (10 lần)
                for (int i = 0; i < 10; i++)
                {
                    yield return new WaitForSeconds(0.01f);
                    anim.SetFloat(fishingBlendXParam, 1f);
                    anim.SetFloat(fishingBlendYParam, 0f);
                }
            }
            else
            {
                // Set lại một lần nữa sau 0.05s
                yield return new WaitForSeconds(0.05f);
                anim.SetFloat(fishingBlendXParam, fishingX);
                anim.SetFloat(fishingBlendYParam, fishingY);
                
                // Set lại một lần nữa sau 0.1s để đảm bảo (nếu có code nào đó reset)
                yield return new WaitForSeconds(0.05f);
                anim.SetFloat(fishingBlendXParam, fishingX);
                anim.SetFloat(fishingBlendYParam, fishingY);
            }
        }
    }

    #endregion

    #region Rock Mining

    private bool TryTriggerRockMine(Vector3 mouseScreenPosition)
    {
        // Kiểm tra player có đang cầm Pickaxe không
        if (!IsPickaxeSelected())
        {
            return false;
        }

        if (rockTilemap == null || anim == null)
        {
            if (rockTilemap == null)
                Debug.LogWarning("[PlayerMovement] TryTriggerRockMine failed: rockTilemap chưa được gán.");
            if (anim == null)
                Debug.LogWarning("[PlayerMovement] TryTriggerRockMine failed: animator null.");
            return false;
        }

        var cam = Camera.main;
        if (cam == null)
        {
            Debug.LogWarning("[PlayerMovement] TryTriggerRockMine failed: Camera.main null.");
            return false;
        }

        var worldPos = cam.ScreenToWorldPoint(mouseScreenPosition);
        worldPos.z = 0f;

        Vector3Int cell = rockTilemap.WorldToCell(worldPos);
        var tileAtCell = rockTilemap.GetTile(cell);

        // Nếu cell click không có tile, tìm trong vùng lân cận
        if (tileAtCell == null)
        {
            Vector3Int[] searchArea = new Vector3Int[] {
                cell + Vector3Int.up,
                cell + Vector3Int.down,
                cell + Vector3Int.left,
                cell + Vector3Int.right,
                cell + new Vector3Int(1, 1, 0),
                cell + new Vector3Int(-1, 1, 0),
                cell + new Vector3Int(1, -1, 0),
                cell + new Vector3Int(-1, -1, 0)
            };

            foreach (var neighbor in searchArea)
            {
                var neighborTile = rockTilemap.GetTile(neighbor);
                if (neighborTile != null)
                {
                    cell = neighbor;
                    tileAtCell = neighborTile;
                    Debug.Log($"[PlayerMovement] Tìm thấy rock tile ở cell lân cận {neighbor}: {neighborTile.name}");
                    break;
                }
            }
        }

        if (tileAtCell == null)
        {
            Debug.Log($"[PlayerMovement] TryTriggerRockMine: không tìm thấy đá quanh cell {cell}");
            return false;
        }

        Vector3 cellCenter = rockTilemap.GetCellCenterWorld(cell);
        Vector2 cellCenter2D = new Vector2(cellCenter.x, cellCenter.y);
        float distance = Vector2.Distance(Position, cellCenter2D);
        if (distance > rockInteractDistance)
        {
            Debug.Log($"[PlayerMovement] TryTriggerRockMine: quá xa ({distance:F2} > {rockInteractDistance})");
            return false;
        }

        Debug.Log($"[PlayerMovement] Rock mine triggered at cell {cell} (world {cellCenter2D}). LastMoveDir={lastMoveDirection}");
        PlayPickaxeAnimation(lastMoveDirection);
        
        // Gọi RockManager để xử lý
        if (rockManager != null)
        {
            rockManager.HandleRockMining(cell, tileAtCell);
        }
        else
        {
            Debug.LogWarning("[PlayerMovement] RockManager chưa được gán!");
        }
        
        return true;
    }

    private void PlayPickaxeAnimation(Vector2 direction)
    {
        if (anim == null)
                return;

        if (direction == Vector2.zero)
            direction = Vector2.down;
        else if (Mathf.Abs(direction.x) >= Mathf.Abs(direction.y))
            direction = new Vector2(Mathf.Sign(direction.x), 0f);
        else
            direction = new Vector2(0f, Mathf.Sign(direction.y));

        Debug.Log($"[PlayerMovement] PlayPickaxeAnimation dir={direction}");

        float pickaxeX = direction.x;
        float pickaxeY = direction.y;

        if (Mathf.Abs(direction.x) > Mathf.Abs(direction.y))
        {
            // Flip player theo hướng đập
            FaceDirectionInstant(direction.x);
            pickaxeX = 1f;
            pickaxeY = 0f;
        }

        if (!string.IsNullOrEmpty(pickaxeBlendXParam))
            anim.SetFloat(pickaxeBlendXParam, pickaxeX);
        if (!string.IsNullOrEmpty(pickaxeBlendYParam))
            anim.SetFloat(pickaxeBlendYParam, pickaxeY);

        // Play trực tiếp state để animation chạy ngay từ đầu
        anim.Play("PickaxeBlend", 0, 0f);
        Debug.Log($"[PlayerMovement] Play PickaxeBlend (PickaxeX={pickaxeX}, PickaxeY={pickaxeY})");
    }

    public void PlaySickleAnimation(Vector2 direction)
    {
        if (anim == null)
                return;

        if (direction == Vector2.zero)
            direction = Vector2.down;
        else if (Mathf.Abs(direction.x) >= Mathf.Abs(direction.y))
            direction = new Vector2(Mathf.Sign(direction.x), 0f);
        else
            direction = new Vector2(0f, Mathf.Sign(direction.y));

        Debug.Log($"[PlayerMovement] PlaySickleAnimation dir={direction}");

        float sickleX = direction.x;
        float sickleY = direction.y;

        if (Mathf.Abs(direction.x) > Mathf.Abs(direction.y))
        {
            // Flip player theo hướng gặt
            FaceDirectionInstant(direction.x);
            sickleX = 1f;
            sickleY = 0f;
        }

        if (!string.IsNullOrEmpty(sickleBlendXParam))
            anim.SetFloat(sickleBlendXParam, sickleX);
        if (!string.IsNullOrEmpty(sickleBlendYParam))
            anim.SetFloat(sickleBlendYParam, sickleY);

        // Thử dùng trigger trước (nếu có trong Animator)
        if (!string.IsNullOrEmpty(sickleBlendTrigger) && HasAnimatorParameter(sickleBlendTrigger))
        {
            anim.SetTrigger(sickleBlendTrigger);
            Debug.Log($"[PlayerMovement] Set Sickle trigger (SickleX={sickleX}, SickleY={sickleY})");
        }
        // Nếu không có trigger, thử play state trực tiếp
        else if (!string.IsNullOrEmpty(sickleBlendStateName))
        {
            try
            {
                anim.Play(sickleBlendStateName, 0, 0f);
                Debug.Log($"[PlayerMovement] Play {sickleBlendStateName} (SickleX={sickleX}, SickleY={sickleY})");
            }
            catch (System.Exception e)
            {
                Debug.LogWarning($"[PlayerMovement] Không tìm thấy animation state '{sickleBlendStateName}'. Hãy tạo state này trong Animator hoặc sử dụng trigger '{sickleBlendTrigger}'. Lỗi: {e.Message}");
            }
        }
    }

    /// <summary>
    /// Kiểm tra xem Animator có parameter với tên cho trước không
    /// </summary>
    private bool HasAnimatorParameter(string paramName)
    {
        if (anim == null || anim.runtimeAnimatorController == null)
        {
            Debug.LogWarning("[PlayerMovement] HasAnimatorParameter: anim hoặc runtimeAnimatorController null");
            return false;
        }
        
        if (string.IsNullOrEmpty(paramName))
        {
            Debug.LogWarning("[PlayerMovement] HasAnimatorParameter: paramName null hoặc empty");
            return false;
        }
        
        foreach (var param in anim.parameters)
        {
            // So sánh case-sensitive
            if (param.name.Equals(paramName, System.StringComparison.Ordinal))
            {
                Debug.Log($"[PlayerMovement] Tìm thấy parameter '{paramName}' (Type: {param.type})");
                return true;
            }
        }
        
        Debug.LogWarning($"[PlayerMovement] Không tìm thấy parameter '{paramName}' trong Animator. Tổng số parameters: {anim.parameters.Length}");
        return false;
    }

    #endregion
}
