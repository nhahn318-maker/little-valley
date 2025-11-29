using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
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

    [Header("UI Panels")]
    [SerializeField] private GameObject inventoryBackground;
    [SerializeField] private GameObject shopPanel;
    [SerializeField] private GameObject shopCropPanel;
    [SerializeField] private GameObject shopBuildingPanel;
    [SerializeField] private GameObject shopAnimalPanel;
    [SerializeField] private GameObject chestPanel;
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
        return (inventoryBackground != null && inventoryBackground.activeSelf) ||
               (shopPanel != null && shopPanel.activeSelf) ||
               (shopCropPanel != null && shopCropPanel.activeSelf) ||
               (shopBuildingPanel != null && shopBuildingPanel.activeSelf) ||
               (shopAnimalPanel != null && shopAnimalPanel.activeSelf) ||
               (chestPanel != null && chestPanel.activeSelf);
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
            if (IsPointerOverToolbar())
            {
                Debug.Log("[PlayerMovement] Click bị chặn vì đang ở Toolbar.");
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
        if (!isWaiting)
        {
            Debug.Log("[PlayerMovement] Không thể hook vì không còn ở state WaitingFish");
            return;
        }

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

        // Set trigger (đã verify tồn tại)
        anim.SetTrigger(fishingHookedTrigger);
        Debug.Log($"[PlayerMovement] ✅ Đã set trigger '{fishingHookedTrigger}' để chuyển sang Hooked state");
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
