using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Tilemaps;

[System.Serializable]
public class RockMineTileMapping
{
    [Tooltip("Tile đá gốc (tile bình thường)")]
    public TileBase originalTile;
    [Tooltip("Animated tile khi đá bị đập")]
    public TileBase mineAnimatedTile;
    [Tooltip("Thời gian animation chạy (giây), sau đó quay về tile gốc")]
    public float animationDuration = 0.5f;
    [Tooltip("Số lần đập để phá đá")]
    public int hitsRequired = 3;
    [Tooltip("Item drop khi phá đá (optional)")]
    public ItemData dropItem;
    [Tooltip("Số lượng item drop")]
    public int dropAmount = 1;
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
    [SerializeField] private TreeManager treeManager;

    [Header("Rock Mine Settings")]
    [SerializeField] private Tilemap rockTilemap;
    [SerializeField] private float rockInteractDistance = 1.8f;
    [SerializeField] private string pickaxeBlendXParam = "PickaxeX";
    [SerializeField] private string pickaxeBlendYParam = "PickaxeY";
    [SerializeField, Tooltip("Duration của pickaxe animation (giây). Nếu = 0 sẽ tự động lấy từ Animator. Mặc định 0.75s")]
    private float pickaxeAnimationDuration = 0.75f;
    [Tooltip("Map từ tile gốc sang animated tile khi đập")]
    [SerializeField] private List<RockMineTileMapping> rockMineMappings = new List<RockMineTileMapping>();
    [SerializeField] private Player player;
    [SerializeField] private ItemManager itemManager;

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

    private bool IsPickaxeSelected()
    {
        if (toolbar == null) return false;
        string itemName = toolbar.GetSelectedItemName();
        if (string.IsNullOrEmpty(itemName)) return false;
        
        // Kiểm tra tên item có phải "Pickaxe" không
        return itemName.Equals("Pickaxe", System.StringComparison.OrdinalIgnoreCase);
    }

    // Rock mining - lưu số lần đập và coroutine cho mỗi cell
    private Dictionary<Vector3Int, int> rockHitCounts = new Dictionary<Vector3Int, int>();
    private Dictionary<Vector3Int, Coroutine> activeRockAnimations = new Dictionary<Vector3Int, Coroutine>();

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
        HandleRockMining(cell, tileAtCell);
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

    private void HandleRockMining(Vector3Int cell, TileBase currentTile)
    {
        // Tìm mapping cho tile này
        RockMineTileMapping mapping = null;
        foreach (var m in rockMineMappings)
        {
            if (m.originalTile == currentTile ||
                (m.originalTile != null && m.originalTile.name == currentTile.name) ||
                m.mineAnimatedTile == currentTile ||
                (m.mineAnimatedTile != null && m.mineAnimatedTile.name == currentTile.name))
            {
                mapping = m;
                break;
            }
        }

        if (mapping == null)
        {
            Debug.Log($"[PlayerMovement] Không tìm thấy mapping cho rock tile {currentTile.name}");
            return;
        }

        // Tăng số lần đập
        if (!rockHitCounts.ContainsKey(cell))
        {
            rockHitCounts[cell] = 0;
        }
        rockHitCounts[cell]++;

        int currentHits = rockHitCounts[cell];
        Debug.Log($"[PlayerMovement] Đập đá tại {cell}: {currentHits}/{mapping.hitsRequired}");

        // Play animation tile (nếu có)
        if (mapping.mineAnimatedTile != null)
        {
            PlayRockMineAnimation(cell, mapping);
        }

        // Kiểm tra đã đập đủ số lần chưa
        if (currentHits >= mapping.hitsRequired)
        {
            DestroyRock(cell, mapping);
        }
    }

    private void PlayRockMineAnimation(Vector3Int cell, RockMineTileMapping mapping)
    {
        if (rockTilemap == null || mapping.mineAnimatedTile == null) return;

        // Cancel coroutine cũ nếu đang chạy (reset animation)
        if (activeRockAnimations.TryGetValue(cell, out Coroutine oldCoroutine))
        {
            if (oldCoroutine != null)
                StopCoroutine(oldCoroutine);
            activeRockAnimations.Remove(cell);
        }

        // Swap sang animated tile
        rockTilemap.SetTile(cell, mapping.mineAnimatedTile);
        rockTilemap.RefreshTile(cell);
        Debug.Log($"[PlayerMovement] Swap rock tile -> {mapping.mineAnimatedTile.name} tại {cell}");

        // Lấy duration của pickaxe animation để đồng bộ
        float animationDuration = GetPickaxeAnimationDuration();
        
        // Sau khi animation xong, quay về tile gốc (nếu chưa bị phá)
        var newCoroutine = StartCoroutine(RevertRockTileAfterDelay(cell, mapping.originalTile, animationDuration));
        activeRockAnimations[cell] = newCoroutine;
    }

    /// <summary>
    /// Lấy duration của pickaxe animation để đồng bộ với rock tile animation
    /// </summary>
    private float GetPickaxeAnimationDuration()
    {
        // Nếu đã set manual duration thì dùng nó
        if (pickaxeAnimationDuration > 0f)
        {
            return pickaxeAnimationDuration;
        }

        // Nếu không, thử lấy từ Animator
        if (anim != null)
        {
            // Lấy clip "PickaxeBlend" từ Animator
            RuntimeAnimatorController ac = anim.runtimeAnimatorController;
            if (ac != null)
            {
                foreach (AnimationClip clip in ac.animationClips)
                {
                    if (clip != null && clip.name.Contains("Pickaxe"))
                    {
                        float duration = clip.length;
                        Debug.Log($"[PlayerMovement] Tìm thấy pickaxe animation clip '{clip.name}' với duration {duration}s");
                        return duration;
                    }
                }
            }
        }

        // Fallback về giá trị mặc định
        Debug.LogWarning("[PlayerMovement] Không tìm thấy pickaxe animation duration, dùng giá trị mặc định 0.75s");
        return 0.75f;
    }

    private System.Collections.IEnumerator RevertRockTileAfterDelay(Vector3Int cell, TileBase originalTile, float delay)
    {
        yield return new WaitForSeconds(delay);

        // Chỉ revert nếu đá vẫn còn (chưa bị phá)
        if (rockTilemap != null && originalTile != null && rockHitCounts.ContainsKey(cell))
        {
            rockTilemap.SetTile(cell, originalTile);
            Debug.Log($"[PlayerMovement] Revert rock tile về {originalTile.name} tại {cell}");
        }

        activeRockAnimations.Remove(cell);
    }

    private void DestroyRock(Vector3Int cell, RockMineTileMapping mapping)
    {
        Debug.Log($"[PlayerMovement] Phá đá tại {cell}!");

        // Xóa tile đá
        rockTilemap.SetTile(cell, null);

        // Reset hit count
        rockHitCounts.Remove(cell);

        // Cancel animation coroutine nếu đang chạy
        if (activeRockAnimations.TryGetValue(cell, out Coroutine coroutine))
        {
            if (coroutine != null)
                StopCoroutine(coroutine);
            activeRockAnimations.Remove(cell);
        }

        // Spawn item trong scene để player nhặt
        if (mapping.dropItem != null)
        {
            // Tìm ItemManager nếu chưa có (tự động tìm trong scene)
            if (itemManager == null)
            {
                itemManager = FindObjectOfType<ItemManager>();
                // Hoặc thử lấy từ GameManager nếu có
                if (itemManager == null && GameManager.instance != null)
                    itemManager = GameManager.instance.itemManager;
            }

            if (itemManager == null)
            {
                Debug.LogWarning("[PlayerMovement] Không tìm thấy ItemManager trong scene, không thể spawn item!");
                return;
            }

            // Lấy item prefab từ ItemManager
            Item itemPrefab = itemManager.GetItemByName(mapping.dropItem.itemName);
            if (itemPrefab == null)
            {
                Debug.LogWarning($"[PlayerMovement] Không tìm thấy Item prefab cho '{mapping.dropItem.itemName}' trong ItemManager!");
                return;
            }

            // Kiểm tra item prefab có Collectable component không
            if (itemPrefab.GetComponent<Collectable>() == null)
            {
                Debug.LogWarning($"[PlayerMovement] Item prefab '{mapping.dropItem.itemName}' không có Collectable component, player sẽ không nhặt được!");
            }

            // Lấy vị trí world của cell
            Vector3 cellWorldPos = rockTilemap.GetCellCenterWorld(cell);

            // Spawn từng item
            for (int i = 0; i < mapping.dropAmount; i++)
            {
                // Tạo offset ngẫu nhiên để item không spawn chồng lên nhau (giảm từ 0.5f xuống 0.2f)
                Vector3 spawnOffset = Random.insideUnitCircle * 0.2f;
                Vector3 spawnPosition = cellWorldPos + spawnOffset;

                // Instantiate item
                Item spawnedItem = Instantiate(itemPrefab, spawnPosition, Quaternion.identity);

                // Giảm kích thước item khi drop
                spawnedItem.transform.localScale = Vector3.one * 0.7f;

                // Thêm lực để item bay ra xung quanh (giảm từ 2f xuống 0.5f)
                if (spawnedItem.rb != null)
                {
                    Vector2 forceDirection = spawnOffset.normalized;
                    spawnedItem.rb.AddForce(forceDirection * 0.5f, ForceMode2D.Impulse);
                }

                Debug.Log($"[PlayerMovement] Đã spawn {mapping.dropItem.itemName} tại {spawnPosition}");
            }
        }
    }


    #endregion
}
