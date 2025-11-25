using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Tilemaps;

[System.Serializable]
public class TreeChopTileMapping
{
    [Tooltip("Tile gốc của cây (tile bình thường)")]
    public TileBase originalTile;
    [Tooltip("Animated tile khi cây bị chặt")]
    public TileBase chopAnimatedTile;
    [Tooltip("Thời gian animation chạy (giây), sau đó quay về tile gốc")]
    public float animationDuration = 0.5f;
}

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
    [Tooltip("Map từ tile gốc sang animated tile khi chặt")]
    [SerializeField] private List<TreeChopTileMapping> treeChopMappings = new List<TreeChopTileMapping>();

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
        if (Input.GetMouseButtonDown(0))
        {
            Debug.Log("[PlayerMovement] Left click detected");
            if (IsPointerOverToolbar())
            {
                Debug.Log("[PlayerMovement] Click bị chặn vì đang ở Toolbar.");
                CancelMouseMovement();
                return;
            }

            if (TryTriggerTreeChop(Input.mousePosition))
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
        PlayTreeChopAnimation(cell, tileAtCell);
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

    // Lưu coroutine đang chạy cho mỗi cell để có thể cancel khi chặt liên tục
    private Dictionary<Vector3Int, Coroutine> activeTreeAnimations = new Dictionary<Vector3Int, Coroutine>();

    private void PlayTreeChopAnimation(Vector3Int cell, TileBase currentTile)
    {
        if (forestTreeTilemap == null) return;

        // Tìm mapping cho tile này (có thể là original hoặc animated tile đang chạy)
        TreeChopTileMapping mapping = null;
        foreach (var m in treeChopMappings)
        {
            if (m.originalTile == currentTile || 
                (m.originalTile != null && m.originalTile.name == currentTile.name) ||
                m.chopAnimatedTile == currentTile ||
                (m.chopAnimatedTile != null && m.chopAnimatedTile.name == currentTile.name))
            {
                mapping = m;
                break;
            }
        }

        if (mapping == null || mapping.chopAnimatedTile == null)
        {
            Debug.Log($"[PlayerMovement] Không tìm thấy animated tile cho {currentTile.name}");
            return;
        }

        // Cancel coroutine cũ nếu đang chạy (reset animation)
        if (activeTreeAnimations.TryGetValue(cell, out Coroutine oldCoroutine))
        {
            if (oldCoroutine != null)
                StopCoroutine(oldCoroutine);
            activeTreeAnimations.Remove(cell);
        }

        // Swap sang animated tile (set lại để reset animation từ đầu)
        forestTreeTilemap.SetTile(cell, mapping.chopAnimatedTile);
        // Refresh tile để force reset animation
        forestTreeTilemap.RefreshTile(cell);
        Debug.Log($"[PlayerMovement] Swap/Reset tile -> {mapping.chopAnimatedTile.name} tại {cell}");

        // Sau khi animation xong, quay về tile gốc
        var newCoroutine = StartCoroutine(RevertTreeTileAfterDelay(cell, mapping.originalTile, mapping.animationDuration));
        activeTreeAnimations[cell] = newCoroutine;
    }

    private System.Collections.IEnumerator RevertTreeTileAfterDelay(Vector3Int cell, TileBase originalTile, float delay)
    {
        yield return new WaitForSeconds(delay);
        
        if (forestTreeTilemap != null && originalTile != null)
        {
            forestTreeTilemap.SetTile(cell, originalTile);
            Debug.Log($"[PlayerMovement] Revert tile về {originalTile.name} tại {cell}");
        }

        // Xóa khỏi dictionary
        activeTreeAnimations.Remove(cell);
    }
}
