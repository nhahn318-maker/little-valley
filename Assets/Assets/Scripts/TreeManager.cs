using System.Collections;
using System.Collections.Generic;
using UnityEngine;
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
    [Tooltip("Số lần chặt để phá cây")]
    public int hitsRequired = 3;
    [Tooltip("Item drop khi phá cây (optional)")]
    public ItemData dropItem;
    [Tooltip("Số lượng item drop")]
    public int dropAmount = 1;
    [Tooltip("Stump tile (gốc cây) sẽ spawn sau khi chặt big tree (optional). Nếu null thì không spawn stump")]
    public TileBase stumpTile;
    [Tooltip("Animated tile khi stump bị chặt (optional). Nếu null thì dùng chopAnimatedTile")]
    public TileBase stumpChopAnimatedTile;
    [Tooltip("Số lần chặt để phá stump (mặc định 1)")]
    public int stumpHitsRequired = 1;
    [Tooltip("Item drop khi chặt stump (optional). Nếu null thì dùng dropItem")]
    public ItemData stumpDropItem;
    [Tooltip("Số lượng item drop khi chặt stump (mặc định = dropAmount / 2)")]
    public int stumpDropAmount = 0;
    [Tooltip("Thời gian (ngày game) để stump lớn lên thành big tree")]
    public float growTimeDays = 3f;
    [Tooltip("Small tree tile (cây con) sẽ spawn và lớn lên thành big tree theo mùa (optional)")]
    public TileBase smallTreeTile;
    [Tooltip("Thời gian (ngày game) để small tree lớn lên thành big tree. Mặc định 3 ngày")]
    public float smallTreeGrowTimeDays = 3f;
    [Tooltip("Animated tile khi small tree bị chặt (optional). Nếu null thì không có animation")]
    public TileBase smallTreeChopAnimatedTile;
}

public class TreeManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Tilemap forestTreeTilemap;
    [SerializeField] private DayAndNightManager dayNightManager;
    [SerializeField] private ItemManager itemManager;
    [SerializeField] private Animator playerAnimator;
    [SerializeField] private SeasonManager seasonManager;
    
    [Header("Tree Settings")]
    [SerializeField, Tooltip("Duration của axe animation (giây). Nếu = 0 sẽ tự động lấy từ Animator. Mặc định 0.5s")]
    private float axeAnimationDuration = 0.5f;
    [Tooltip("Map từ tile gốc sang animated tile khi chặt")]
    [SerializeField] private List<TreeChopTileMapping> treeChopMappings = new List<TreeChopTileMapping>();

    [Header("Forest Tree Tiles by Season")]
    [Tooltip("Tiles cây cho mùa xuân (theo thứ tự, phải khớp với tiles trong Forest tilemap)")]
    [SerializeField] private List<TileBase> forestTiles_Spring = new List<TileBase>();
    [Tooltip("Tiles cây cho mùa hạ (theo thứ tự, phải khớp với Spring)")]
    [SerializeField] private List<TileBase> forestTiles_Summer = new List<TileBase>();
    [Tooltip("Tiles cây cho mùa thu (theo thứ tự, phải khớp với Spring)")]
    [SerializeField] private List<TileBase> forestTiles_Fall = new List<TileBase>();
    [Tooltip("Tiles cây cho mùa đông (nếu không có, sẽ dùng Spring)")]
    [SerializeField] private List<TileBase> forestTiles_Winter = new List<TileBase>();

    // Tree chopping - lưu số lần chặt và coroutine cho mỗi cell
    private Dictionary<Vector3Int, int> treeHitCounts = new Dictionary<Vector3Int, int>();
    private Dictionary<Vector3Int, Coroutine> activeTreeAnimations = new Dictionary<Vector3Int, Coroutine>();
    
    // Stump tracking - lưu thời gian spawn của stump để lớn lên
    private Dictionary<Vector3Int, double> stumpSpawnTimes = new Dictionary<Vector3Int, double>();
    
    // Small tree tracking - lưu thời gian spawn của small tree để lớn lên
    private Dictionary<Vector3Int, double> smallTreeSpawnTimes = new Dictionary<Vector3Int, double>();
    
    // Season change - Dictionary để map tile hiện tại sang tile mùa mới
    private Dictionary<TileBase, int> tileToIndexMap = new Dictionary<TileBase, int>();
    
    // Dictionary để lưu mapping từ cell position đến index của tile (dựa trên SpringSummer)
    private Dictionary<Vector3Int, int> cellToTileIndexMap = new Dictionary<Vector3Int, int>();

    private void Start()
    {
        // Tự động tìm references nếu chưa được gán
        if (dayNightManager == null)
            dayNightManager = FindObjectOfType<DayAndNightManager>();
        if (itemManager == null)
        {
            itemManager = FindObjectOfType<ItemManager>();
            if (itemManager == null && GameManager.instance != null)
                itemManager = GameManager.instance.itemManager;
        }
        if (playerAnimator == null)
        {
            // Tìm Animator từ Player hoặc PlayerMovement
            Player player = FindObjectOfType<Player>();
            if (player != null)
                playerAnimator = player.GetComponent<Animator>();
            if (playerAnimator == null)
            {
                PlayerMovement playerMovement = FindObjectOfType<PlayerMovement>();
                if (playerMovement != null)
                    playerAnimator = playerMovement.GetComponent<Animator>();
            }
        }
        if (seasonManager == null)
            seasonManager = FindObjectOfType<SeasonManager>();

        // Khởi tạo mapping tiles cho Forest theo mùa
        InitializeForestTileMapping();
        
        // Khởi tạo mapping từ cell position đến tile index
        InitializeCellToTileIndexMapping();
        
        // Khởi tạo tracking cho các small tree đã có sẵn trên map
        InitializeExistingSmallTrees();
        
        // Debug: Liệt kê tất cả tiles hiện có trong Forest_Tree
        if (forestTreeTilemap != null)
        {
            DebugForestTiles();
        }

        // Subscribe vào event đổi mùa
        if (seasonManager != null)
        {
            seasonManager.OnSeasonChanged += OnSeasonChanged;
            Debug.Log("[TreeManager] Đã subscribe vào OnSeasonChanged event");
            
            // Áp dụng tiles cho mùa hiện tại
            if (forestTreeTilemap != null)
            {
                Season currentSeason = seasonManager.GetCurrentSeason();
                ApplyForestTilesForSeason(currentSeason);
            }
        }
        else
        {
            Debug.LogError("[TreeManager] SeasonManager là NULL! Không thể subscribe vào event đổi mùa!");
        }
    }

    private void OnDestroy()
    {
        // Unsubscribe khi destroy
        if (seasonManager != null)
            seasonManager.OnSeasonChanged -= OnSeasonChanged;
    }

    private float lastCheckTime = 0f;
    private const float CHECK_INTERVAL = 2f; // Check mỗi 2 giây để giảm tải và tránh warning
    private bool isProcessingGrow = false; // Flag để tránh xử lý đồng thời

    private void Update()
    {
        // Check và grow stump/small tree thành big tree (chỉ check mỗi 2 giây để tối ưu)
        if (!isProcessingGrow && Time.time - lastCheckTime >= CHECK_INTERVAL)
        {
            CheckAndGrowSmallTrees();
            lastCheckTime = Time.time;
        }
    }

    /// <summary>
    /// Xử lý khi player chặt cây
    /// </summary>
    public void HandleTreeChop(Vector3Int cell, TileBase currentTile)
    {
        if (forestTreeTilemap == null) return;

        // Tìm mapping cho tile này (bao gồm cả stump và small tree)
        // Ưu tiên kiểm tra smallTreeTile và stumpTile trước vì chúng cụ thể hơn
        TreeChopTileMapping mapping = null;
        TreeChopTileMapping smallTreeMappingWithAnimation = null; // Ưu tiên mapping có smallTreeChopAnimatedTile
        
        foreach (var m in treeChopMappings)
        {
            // Ưu tiên kiểm tra smallTreeTile trước
            if (m.smallTreeTile == currentTile ||
                (m.smallTreeTile != null && m.smallTreeTile.name == currentTile.name))
            {
                // Nếu mapping này có smallTreeChopAnimatedTile, ưu tiên nó
                if (m.smallTreeChopAnimatedTile != null)
                {
                    smallTreeMappingWithAnimation = m;
                }
                // Nếu chưa có mapping nào được chọn, dùng mapping này
                if (mapping == null)
                {
                    mapping = m;
                }
            }
            // Sau đó kiểm tra stumpTile
            else if (m.stumpTile == currentTile ||
                (m.stumpTile != null && m.stumpTile.name == currentTile.name))
            {
                if (mapping == null)
                {
                    mapping = m;
                    break; // Stump chỉ có một mapping nên break luôn
                }
            }
            // Cuối cùng mới kiểm tra originalTile và animatedTile
            else if (m.originalTile == currentTile || 
                (m.originalTile != null && m.originalTile.name == currentTile.name) ||
                m.chopAnimatedTile == currentTile ||
                (m.chopAnimatedTile != null && m.chopAnimatedTile.name == currentTile.name))
            {
                if (mapping == null)
                {
                    mapping = m;
                    break; // Original tile chỉ có một mapping nên break luôn
                }
            }
        }
        
        // Nếu tìm thấy mapping có smallTreeChopAnimatedTile, dùng nó
        if (smallTreeMappingWithAnimation != null)
        {
            mapping = smallTreeMappingWithAnimation;
        }

        if (mapping == null)
        {
            Debug.Log($"[TreeManager] Không tìm thấy mapping cho tree tile {currentTile.name}");
            return;
        }

        // Kiểm tra nếu đang chặt stump
        bool isStump = (mapping.stumpTile == currentTile || 
                       (mapping.stumpTile != null && mapping.stumpTile.name == currentTile.name));

        bool isSmallTree = (mapping.smallTreeTile == currentTile || 
                           (mapping.smallTreeTile != null && mapping.smallTreeTile.name == currentTile.name));

        // Debug log chi tiết để kiểm tra
        Debug.Log($"[TreeManager] ===== DEBUG TREE CHOP =====");
        Debug.Log($"[TreeManager] Cell: {cell}, CurrentTile: {currentTile.name} (type: {currentTile.GetType().Name})");
        Debug.Log($"[TreeManager] Mapping found - OriginalTile: {(mapping.originalTile != null ? mapping.originalTile.name : "null")}, " +
                  $"SmallTreeTile: {(mapping.smallTreeTile != null ? mapping.smallTreeTile.name : "null")}, " +
                  $"StumpTile: {(mapping.stumpTile != null ? mapping.stumpTile.name : "null")}");
        Debug.Log($"[TreeManager] isStump: {isStump}, isSmallTree: {isSmallTree}");
        Debug.Log($"[TreeManager] SmallTreeChopAnimatedTile: {(mapping.smallTreeChopAnimatedTile != null ? mapping.smallTreeChopAnimatedTile.name : "NULL!")}");
        Debug.Log($"[TreeManager] ChopAnimatedTile: {(mapping.chopAnimatedTile != null ? mapping.chopAnimatedTile.name : "null")}");
        
        // Kiểm tra tất cả các mapping để tìm mapping có smallTreeTile match
        Debug.Log($"[TreeManager] === Tất cả mappings ===");
        for (int i = 0; i < treeChopMappings.Count; i++)
        {
            var m = treeChopMappings[i];
            bool matchesSmallTree = (m.smallTreeTile == currentTile || 
                                    (m.smallTreeTile != null && m.smallTreeTile.name == currentTile.name));
            Debug.Log($"[TreeManager] Mapping[{i}]: OriginalTile={m.originalTile?.name ?? "null"}, " +
                     $"SmallTreeTile={m.smallTreeTile?.name ?? "null"}, " +
                     $"SmallTreeChopAnimatedTile={m.smallTreeChopAnimatedTile?.name ?? "NULL"}, " +
                     $"MatchesSmallTree={matchesSmallTree}");
        }
        Debug.Log($"[TreeManager] =========================");

        // Tăng số lần chặt
        if (!treeHitCounts.ContainsKey(cell))
        {
            treeHitCounts[cell] = 0;
        }
        treeHitCounts[cell]++;

        // Nếu là stump, dùng stumpHitsRequired
        int requiredHits = isStump ? mapping.stumpHitsRequired : mapping.hitsRequired;
        int currentHits = treeHitCounts[cell];
        Debug.Log($"[TreeManager] Chặt {(isStump ? "stump " : (isSmallTree ? "small tree " : ""))}tree tại {cell}: {currentHits}/{requiredHits}");

        // Play animation tile (nếu có)
        // Nếu là stump, dùng stumpChopAnimatedTile (nếu có), nếu không thì dùng chopAnimatedTile
        // Nếu là small tree, dùng smallTreeChopAnimatedTile (nếu có)
        // Nếu là big tree, dùng chopAnimatedTile
        TileBase animatedTileToUse = null;
        if (isStump)
        {
            animatedTileToUse = mapping.stumpChopAnimatedTile != null ? mapping.stumpChopAnimatedTile : mapping.chopAnimatedTile;
        }
        else if (isSmallTree)
        {
            // Small tree: dùng animation riêng nếu có
            animatedTileToUse = mapping.smallTreeChopAnimatedTile;
            if (animatedTileToUse == null)
            {
                Debug.LogWarning($"[TreeManager] Small tree tại {cell} không có smallTreeChopAnimatedTile!");
            }
            else
            {
                Debug.Log($"[TreeManager] Sử dụng smallTreeChopAnimatedTile: {animatedTileToUse.name}");
            }
        }
        else
        {
            animatedTileToUse = mapping.chopAnimatedTile;
        }

        if (animatedTileToUse != null)
        {
            PlayTreeChopAnimation(cell, mapping, isStump, isSmallTree, animatedTileToUse);
        }
        else
        {
            Debug.LogWarning($"[TreeManager] Không có animated tile để play cho {(isStump ? "stump" : (isSmallTree ? "small tree" : "tree"))} tại {cell}");
        }

        // Kiểm tra đã chặt đủ số lần chưa
        if (currentHits >= requiredHits)
        {
            DestroyTree(cell, mapping, isStump, isSmallTree);
        }
    }

    private void PlayTreeChopAnimation(Vector3Int cell, TreeChopTileMapping mapping, bool isStump, bool isSmallTree, TileBase animatedTile)
    {
        if (forestTreeTilemap == null || animatedTile == null) return;

        // Cancel coroutine cũ nếu đang chạy (reset animation)
        if (activeTreeAnimations.TryGetValue(cell, out Coroutine oldCoroutine))
        {
            if (oldCoroutine != null)
                StopCoroutine(oldCoroutine);
            activeTreeAnimations.Remove(cell);
        }

        // Swap sang animated tile
        forestTreeTilemap.SetTile(cell, animatedTile);
        // Không cần RefreshTile - Unity sẽ tự động refresh
        Debug.Log($"[TreeManager] Swap {(isStump ? "stump" : (isSmallTree ? "small tree" : "tree"))} tile -> {animatedTile.name} tại {cell}");

        // Lấy duration của axe animation để đồng bộ
        float animationDuration = GetAxeAnimationDuration();

        // Xác định tile gốc để revert về
        // Nếu là stump, revert về stumpTile
        // Nếu là small tree, revert về smallTreeTile (QUAN TRỌNG!)
        // Nếu là big tree, revert về originalTile
        TileBase tileToRevertTo;
        if (isStump)
        {
            tileToRevertTo = mapping.stumpTile;
        }
        else if (isSmallTree)
        {
            tileToRevertTo = mapping.smallTreeTile; // QUAN TRỌNG: revert về small tree, không phải big tree!
        }
        else
        {
            tileToRevertTo = mapping.originalTile;
        }

        // Sau khi animation xong, quay về tile gốc (nếu chưa bị phá)
        var newCoroutine = StartCoroutine(RevertTreeTileAfterDelay(cell, tileToRevertTo, animationDuration));
        activeTreeAnimations[cell] = newCoroutine;
    }

    private System.Collections.IEnumerator RevertTreeTileAfterDelay(Vector3Int cell, TileBase originalTile, float delay)
    {
        yield return new WaitForSeconds(delay);

        // Chỉ revert nếu cây/stump vẫn còn (chưa bị phá)
        if (forestTreeTilemap != null && originalTile != null && treeHitCounts.ContainsKey(cell))
        {
            forestTreeTilemap.SetTile(cell, originalTile);
            Debug.Log($"[TreeManager] Revert tile về {originalTile.name} tại {cell}");
        }

        activeTreeAnimations.Remove(cell);
    }

    private void DestroyTree(Vector3Int cell, TreeChopTileMapping mapping, bool isStump = false, bool isSmallTree = false)
    {
        string treeType = isStump ? "stump " : (isSmallTree ? "small tree " : "");
        Debug.Log($"[TreeManager] Phá {treeType}tree tại {cell}!");

        // Nếu là stump hoặc small tree, xóa luôn (không spawn lại)
        if (isStump)
        {
            forestTreeTilemap.SetTile(cell, null);
            stumpSpawnTimes.Remove(cell);
        }
        else if (isSmallTree)
        {
            forestTreeTilemap.SetTile(cell, null);
            smallTreeSpawnTimes.Remove(cell);
        }
        else
        {
            // Spawn stump nếu có
            if (mapping.stumpTile != null)
            {
                forestTreeTilemap.SetTile(cell, mapping.stumpTile);
                
                // Lưu thời gian spawn để track khi nào lớn lên
                if (dayNightManager != null)
                {
                    double spawnTime = dayNightManager.GetGameSecondsAbsolute();
                    stumpSpawnTimes[cell] = spawnTime;
                    Debug.Log($"[TreeManager] Spawn stump tại {cell}, sẽ lớn lên sau {mapping.growTimeDays} ngày");
                }
                else
                {
                    Debug.LogWarning("[TreeManager] Không tìm thấy DayAndNightManager, stump sẽ không lớn lên!");
                }
            }
            else
            {
                // Nếu không có stump, xóa tile
                forestTreeTilemap.SetTile(cell, null);
            }
        }

        // Reset hit count
        treeHitCounts.Remove(cell);

        // Cancel animation coroutine nếu đang chạy
        if (activeTreeAnimations.TryGetValue(cell, out Coroutine coroutine))
        {
            if (coroutine != null)
                StopCoroutine(coroutine);
            activeTreeAnimations.Remove(cell);
        }

        // Spawn item trong scene để player nhặt
        // Nếu là stump, dùng stumpDropItem và stumpDropAmount, nếu không có thì dùng dropItem
        ItemData itemToDrop = isStump ? (mapping.stumpDropItem != null ? mapping.stumpDropItem : mapping.dropItem) : mapping.dropItem;
        
        if (itemToDrop != null)
        {
            if (itemManager == null)
            {
                Debug.LogWarning("[TreeManager] Không tìm thấy ItemManager trong scene, không thể spawn item!");
                return;
            }

            // Lấy item prefab từ ItemManager
            Item itemPrefab = itemManager.GetItemByName(itemToDrop.itemName);
            if (itemPrefab == null)
            {
                Debug.LogWarning($"[TreeManager] Không tìm thấy Item prefab cho '{itemToDrop.itemName}' trong ItemManager!");
                return;
            }

            // Kiểm tra item prefab có Collectable component không
            if (itemPrefab.GetComponent<Collectable>() == null)
            {
                Debug.LogWarning($"[TreeManager] Item prefab '{itemToDrop.itemName}' không có Collectable component, player sẽ không nhặt được!");
            }

            // Lấy vị trí world của cell
            Vector3 cellWorldPos = forestTreeTilemap.GetCellCenterWorld(cell);

            // Nếu là stump, dùng stumpDropAmount (nếu = 0 thì dùng dropAmount / 2)
            int actualDropAmount;
            if (isStump)
            {
                actualDropAmount = mapping.stumpDropAmount > 0 ? mapping.stumpDropAmount : Mathf.Max(1, mapping.dropAmount / 2);
            }
            else
            {
                actualDropAmount = mapping.dropAmount;
            }

            // Spawn từng item
            for (int i = 0; i < actualDropAmount; i++)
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

                Debug.Log($"[TreeManager] Đã spawn {itemToDrop.itemName} tại {spawnPosition}");
            }
        }
    }


    /// <summary>
    /// Check và grow stump/small tree thành big tree sau một khoảng thời gian
    /// </summary>
    private void CheckAndGrowSmallTrees()
    {
        if (dayNightManager == null || forestTreeTilemap == null) return;
        if (stumpSpawnTimes.Count == 0 && smallTreeSpawnTimes.Count == 0) return;

        double currentTime = dayNightManager.GetGameSecondsAbsolute();
        List<Vector3Int> stumpsToGrow = new List<Vector3Int>();
        List<Vector3Int> smallTreesToGrow = new List<Vector3Int>();

        // Tìm các stump đã đủ thời gian để lớn lên
        foreach (var kvp in stumpSpawnTimes)
        {
            Vector3Int cell = kvp.Key;
            double spawnTime = kvp.Value;
            
            // Tìm mapping cho stump này
            TreeChopTileMapping mapping = null;
            var currentTile = forestTreeTilemap.GetTile(cell);
            
            if (currentTile == null) continue;

            foreach (var m in treeChopMappings)
            {
                if (m.stumpTile == currentTile || 
                    (m.stumpTile != null && m.stumpTile.name == currentTile.name))
                {
                    mapping = m;
                    break;
                }
            }

            if (mapping == null || mapping.originalTile == null) continue;

            // Tính thời gian đã trôi qua (giây)
            double elapsedSeconds = currentTime - spawnTime;
            double requiredSeconds = mapping.growTimeDays * 86400.0; // Chuyển ngày thành giây

            if (elapsedSeconds >= requiredSeconds)
            {
                stumpsToGrow.Add(cell);
            }
        }

        // Tìm các small tree đã đủ thời gian để lớn lên
        foreach (var kvp in smallTreeSpawnTimes)
        {
            Vector3Int cell = kvp.Key;
            double spawnTime = kvp.Value;
            
            // Tìm mapping cho small tree này
            TreeChopTileMapping mapping = null;
            var currentTile = forestTreeTilemap.GetTile(cell);
            
            if (currentTile == null) continue;

            foreach (var m in treeChopMappings)
            {
                if (m.smallTreeTile == currentTile || 
                    (m.smallTreeTile != null && m.smallTreeTile.name == currentTile.name))
                {
                    mapping = m;
                    break;
                }
            }

            if (mapping == null) continue;

            // Tính thời gian đã trôi qua (giây)
            double elapsedSeconds = currentTime - spawnTime;
            double requiredSeconds = mapping.smallTreeGrowTimeDays * 86400.0; // Chuyển ngày thành giây

            if (elapsedSeconds >= requiredSeconds)
            {
                smallTreesToGrow.Add(cell);
            }
        }

        // Batch update: Thu thập tất cả các thay đổi trước, sau đó apply một lần
        Dictionary<Vector3Int, TileBase> tilesToSet = new Dictionary<Vector3Int, TileBase>();

        // Grow các stump thành big tree (theo originalTile)
        foreach (var cell in stumpsToGrow)
        {
            var currentTile = forestTreeTilemap.GetTile(cell);
            TreeChopTileMapping mapping = null;

            foreach (var m in treeChopMappings)
            {
                if (m.stumpTile == currentTile || 
                    (m.stumpTile != null && m.stumpTile.name == currentTile.name))
                {
                    mapping = m;
                    break;
                }
            }

            if (mapping != null && mapping.originalTile != null)
            {
                tilesToSet[cell] = mapping.originalTile;
                stumpSpawnTimes.Remove(cell);
                Debug.Log($"[TreeManager] Stump tại {cell} đã lớn lên thành big tree!");
            }
        }

        // Grow các small tree thành big tree (theo mùa hiện tại)
        foreach (var cell in smallTreesToGrow)
        {
            var currentTile = forestTreeTilemap.GetTile(cell);
            TreeChopTileMapping mapping = null;

            foreach (var m in treeChopMappings)
            {
                if (m.smallTreeTile == currentTile || 
                    (m.smallTreeTile != null && m.smallTreeTile.name == currentTile.name))
                {
                    mapping = m;
                    break;
                }
            }

            if (mapping != null)
            {
                // Chọn tree theo mùa hiện tại
                TileBase treeTileForSeason = GetTreeTileForCurrentSeason(mapping);
                if (treeTileForSeason != null)
                {
                    tilesToSet[cell] = treeTileForSeason;
                    smallTreeSpawnTimes.Remove(cell);
                    
                    // Cập nhật cellToTileIndexMap để track tile mới
                    int tileIndex = FindTileIndex(treeTileForSeason);
                    if (tileIndex >= 0)
                    {
                        cellToTileIndexMap[cell] = tileIndex;
                    }
                    
                    Debug.Log($"[TreeManager] Small tree tại {cell} đã lớn lên thành big tree theo mùa!");
                }
                else
                {
                    Debug.LogWarning($"[TreeManager] Không tìm thấy tree tile cho mùa hiện tại tại {cell}");
                }
            }
        }

        // Apply tất cả các thay đổi một lần để tránh warning
        if (tilesToSet.Count > 0)
        {
            isProcessingGrow = true;
            
            // Sử dụng coroutine để spread out updates và tránh warning
            StartCoroutine(ApplyTileChangesCoroutine(tilesToSet));
        }
    }

    /// <summary>
    /// Coroutine để apply tile changes một cách an toàn, tránh warning
    /// </summary>
    private System.Collections.IEnumerator ApplyTileChangesCoroutine(Dictionary<Vector3Int, TileBase> tilesToSet)
    {
        // Chờ đến cuối frame để Unity renderer được update
        yield return new WaitForEndOfFrame();
        
        // Set tất cả tiles (Unity sẽ tự động batch và refresh)
        foreach (var kvp in tilesToSet)
        {
            forestTreeTilemap.SetTile(kvp.Key, kvp.Value);
        }
        
        // Không cần gọi RefreshTile hoặc CompressBounds - Unity sẽ tự động xử lý
        
        isProcessingGrow = false;
    }

    /// <summary>
    /// Lấy tree tile phù hợp với mùa hiện tại dựa trên mapping
    /// </summary>
    private TileBase GetTreeTileForCurrentSeason(TreeChopTileMapping mapping)
    {
        if (seasonManager == null) return mapping.originalTile;

        Season currentSeason = seasonManager.GetCurrentSeason();
        List<TileBase> seasonTiles = GetForestTilesForSeason(currentSeason);
        
        if (seasonTiles == null || seasonTiles.Count == 0)
        {
            Debug.LogWarning($"[TreeManager] Không có tiles cho mùa {currentSeason}, dùng originalTile");
            return mapping.originalTile;
        }

        // Tìm index của originalTile trong Spring list (list cơ sở)
        int tileIndex = -1;
        for (int i = 0; i < forestTiles_Spring.Count; i++)
        {
            if (forestTiles_Spring[i] != null && 
                (forestTiles_Spring[i] == mapping.originalTile || 
                 forestTiles_Spring[i].name == mapping.originalTile.name))
            {
                tileIndex = i;
                break;
            }
        }

        // Nếu tìm thấy index, dùng tile tương ứng trong mùa hiện tại
        if (tileIndex >= 0 && tileIndex < seasonTiles.Count && seasonTiles[tileIndex] != null)
        {
            return seasonTiles[tileIndex];
        }

        // Fallback: dùng originalTile
        Debug.LogWarning($"[TreeManager] Không tìm thấy tile tương ứng cho mùa {currentSeason} tại index {tileIndex}, dùng originalTile");
        return mapping.originalTile;
    }

    /// <summary>
    /// Xử lý khi đổi mùa: đổi tiles cây
    /// </summary>
    private void OnSeasonChanged(Season newSeason)
    {
        Debug.Log($"[TreeManager] OnSeasonChanged được gọi! Mùa mới: {newSeason}");
        
        // Đổi tiles cây theo mùa mới
        if (forestTreeTilemap != null)
        {
            Debug.Log($"[TreeManager] Bắt đầu đổi tiles cây cho mùa {newSeason}");
            ApplyForestTilesForSeason(newSeason);
        }
        else
        {
            Debug.LogError("[TreeManager] forestTreeTilemap là NULL! Không thể đổi tiles cây. Hãy gán Forest_Tree vào Inspector!");
        }
    }

    /// <summary>
    /// Khởi tạo mapping giữa tiles và index để swap theo mùa
    /// </summary>
    private void InitializeForestTileMapping()
    {
        if (forestTreeTilemap == null) return;

        tileToIndexMap.Clear();

        // Lấy tất cả tiles từ Spring (mùa mặc định)
        for (int i = 0; i < forestTiles_Spring.Count; i++)
        {
            if (forestTiles_Spring[i] != null)
            {
                tileToIndexMap[forestTiles_Spring[i]] = i;
            }
        }

        // Map tiles từ Summer
        for (int i = 0; i < forestTiles_Summer.Count; i++)
        {
            if (forestTiles_Summer[i] != null)
            {
                // Nếu chưa có trong map, thêm vào
                if (!tileToIndexMap.ContainsKey(forestTiles_Summer[i]))
                {
                    tileToIndexMap[forestTiles_Summer[i]] = i;
                }
            }
        }

        // Cũng map tiles từ Fall để có thể swap ngược lại
        for (int i = 0; i < forestTiles_Fall.Count; i++)
        {
            if (forestTiles_Fall[i] != null)
            {
                // Nếu chưa có trong map, thêm vào
                if (!tileToIndexMap.ContainsKey(forestTiles_Fall[i]))
                {
                    tileToIndexMap[forestTiles_Fall[i]] = i;
                }
            }
        }

        // Map tiles từ Winter nếu có
        for (int i = 0; i < forestTiles_Winter.Count; i++)
        {
            if (forestTiles_Winter[i] != null)
            {
                if (!tileToIndexMap.ContainsKey(forestTiles_Winter[i]))
                {
                    tileToIndexMap[forestTiles_Winter[i]] = i;
                }
            }
        }
    }

    /// <summary>
    /// Khởi tạo mapping từ cell position đến tile index
    /// Tìm index của mỗi tile trong Spring list (list cơ sở) và lưu vào dictionary
    /// </summary>
    private void InitializeCellToTileIndexMapping()
    {
        if (forestTreeTilemap == null) return;

        cellToTileIndexMap.Clear();

        BoundsInt bounds = forestTreeTilemap.cellBounds;
        // Mở rộng bounds một chút để đảm bảo không bỏ sót
        bounds.min -= new Vector3Int(1, 1, 0);
        bounds.max += new Vector3Int(1, 1, 0);

        int mappedCount = 0;
        int notFoundCount = 0;

        for (int x = bounds.min.x; x < bounds.max.x; x++)
        {
            for (int y = bounds.min.y; y < bounds.max.y; y++)
            {
                var cell = new Vector3Int(x, y, 0);
                TileBase currentTile = forestTreeTilemap.GetTile(cell);

                if (currentTile != null)
                {
                    // Tìm index của tile trong Spring list (list cơ sở)
                    // Nếu không tìm thấy trong Spring, thử tìm trong các list mùa khác
                    int tileIndex = -1;
                    
                    // Ưu tiên tìm trong Spring trước
                    for (int i = 0; i < forestTiles_Spring.Count; i++)
                    {
                        if (forestTiles_Spring[i] != null)
                        {
                            if (forestTiles_Spring[i] == currentTile || 
                                forestTiles_Spring[i].name == currentTile.name)
                            {
                                tileIndex = i;
                                break;
                            }
                        }
                    }
                    
                    // Nếu không tìm thấy trong Spring, tìm trong Summer
                    if (tileIndex < 0)
                    {
                        for (int i = 0; i < forestTiles_Summer.Count; i++)
                        {
                            if (forestTiles_Summer[i] != null)
                            {
                                if (forestTiles_Summer[i] == currentTile || 
                                    forestTiles_Summer[i].name == currentTile.name)
                                {
                                    tileIndex = i; // Giả định index giống nhau
                                    break;
                                }
                            }
                        }
                    }
                    
                    // Nếu không tìm thấy trong Spring/Summer, tìm trong Fall hoặc Winter
                    if (tileIndex < 0)
                    {
                        // Tìm trong Fall
                        for (int i = 0; i < forestTiles_Fall.Count; i++)
                        {
                            if (forestTiles_Fall[i] != null)
                            {
                                if (forestTiles_Fall[i] == currentTile || 
                                    forestTiles_Fall[i].name == currentTile.name)
                                {
                                    tileIndex = i; // Giả định index giống nhau
                                    break;
                                }
                            }
                        }
                    }
                    
                    if (tileIndex < 0)
                    {
                        // Tìm trong Winter
                        for (int i = 0; i < forestTiles_Winter.Count; i++)
                        {
                            if (forestTiles_Winter[i] != null)
                            {
                                if (forestTiles_Winter[i] == currentTile || 
                                    forestTiles_Winter[i].name == currentTile.name)
                                {
                                    tileIndex = i; // Giả định index giống nhau
                                    break;
                                }
                            }
                        }
                    }
                    
                    if (tileIndex >= 0)
                    {
                        cellToTileIndexMap[cell] = tileIndex;
                        mappedCount++;
                    }
                    else
                    {
                        notFoundCount++;
                        if (notFoundCount <= 5)
                        {
                            //Debug.LogWarning($"[TreeManager] Không tìm thấy index cho tile: {currentTile.name} tại cell ({x}, {y}) khi khởi tạo mapping");
                        }
                    }
                }
            }
        }

        Debug.Log($"[TreeManager] Đã khởi tạo mapping: {mappedCount} cells được map, {notFoundCount} cells không tìm thấy index");
    }

    /// <summary>
    /// Khởi tạo tracking cho các small tree đã có sẵn trên map
    /// </summary>
    private void InitializeExistingSmallTrees()
    {
        if (forestTreeTilemap == null || dayNightManager == null) return;

        BoundsInt bounds = forestTreeTilemap.cellBounds;
        bounds.min -= new Vector3Int(1, 1, 0);
        bounds.max += new Vector3Int(1, 1, 0);

        int smallTreeCount = 0;
        double currentTime = dayNightManager.GetGameSecondsAbsolute();

        for (int x = bounds.min.x; x < bounds.max.x; x++)
        {
            for (int y = bounds.min.y; y < bounds.max.y; y++)
            {
                var cell = new Vector3Int(x, y, 0);
                TileBase currentTile = forestTreeTilemap.GetTile(cell);

                if (currentTile == null) continue;

                // Kiểm tra xem tile này có phải là small tree không
                foreach (var mapping in treeChopMappings)
                {
                    if (mapping.smallTreeTile == currentTile || 
                        (mapping.smallTreeTile != null && mapping.smallTreeTile.name == currentTile.name))
                    {
                        // Nếu chưa được track, thêm vào với thời gian spawn là hiện tại
                        // để chúng lớn lên sau 3 ngày từ bây giờ
                        if (!smallTreeSpawnTimes.ContainsKey(cell))
                        {
                            // Set spawn time là hiện tại để chúng lớn lên sau 3 ngày từ bây giờ
                            smallTreeSpawnTimes[cell] = currentTime;
                            smallTreeCount++;
                            Debug.Log($"[TreeManager] Đã tìm thấy small tree tại {cell}, đã thêm vào tracking. Sẽ lớn lên sau {mapping.smallTreeGrowTimeDays} ngày từ bây giờ");
                        }
                        break;
                    }
                }
            }
        }

        Debug.Log($"[TreeManager] Đã khởi tạo tracking cho {smallTreeCount} small tree đã có sẵn trên map");
    }

    /// <summary>
    /// Áp dụng tiles cây cho mùa cụ thể
    /// </summary>
    private void ApplyForestTilesForSeason(Season season)
    {
        if (forestTreeTilemap == null)
        {
            Debug.LogWarning("[TreeManager] forestTreeTilemap is null!");
            return;
        }

        List<TileBase> targetTiles = GetForestTilesForSeason(season);
        if (targetTiles == null || targetTiles.Count == 0)
        {
            Debug.LogWarning($"[TreeManager] Không có tiles cho mùa {season}. TargetTiles count: {(targetTiles?.Count ?? 0)}");
            return;
        }

        Debug.Log($"[TreeManager] Bắt đầu đổi tiles cho mùa {season}. Số tiles target: {targetTiles.Count}");

        // Nếu mapping chưa được khởi tạo, khởi tạo ngay
        if (cellToTileIndexMap.Count == 0)
        {
            Debug.LogWarning("[TreeManager] cellToTileIndexMap chưa được khởi tạo, đang khởi tạo...");
            InitializeCellToTileIndexMapping();
        }

        int swappedCount = 0;
        int notFoundCount = 0;
        int nullTileCount = 0;
        int skippedCount = 0;

        // Duyệt qua tất cả các cell đã được map
        foreach (var kvp in cellToTileIndexMap)
        {
            var cell = kvp.Key;
            int tileIndex = kvp.Value;
            TileBase currentTile = forestTreeTilemap.GetTile(cell);

            // Chỉ xử lý nếu cell vẫn còn tile
            if (currentTile != null)
            {
                if (tileIndex >= 0 && tileIndex < targetTiles.Count)
                {
                    TileBase targetTile = targetTiles[tileIndex];
                    if (targetTile != null)
                    {
                        // Kiểm tra xem tile mới có khác tile cũ không
                        // So sánh reference trước (nhanh nhất), nếu khác thì chắc chắn là khác
                        // Nếu reference giống nhau, so sánh tên để chắc chắn
                        bool isDifferent = (currentTile != targetTile);
                        
                        // Nếu reference khác nhau, chắc chắn là khác tile
                        // Nếu reference giống nhau nhưng tên khác (không thể xảy ra trong Unity), vẫn coi là khác
                        if (!isDifferent && currentTile.name != targetTile.name)
                        {
                            isDifferent = true;
                        }
                        
                        if (isDifferent)
                        {
                            // Thay thế bằng tile của mùa mới
                            forestTreeTilemap.SetTile(cell, targetTile);
                            swappedCount++;
                        }
                        else
                        {
                            skippedCount++;
                        }
                    }
                    else
                    {
                        nullTileCount++;
                        if (nullTileCount <= 3)
                        {
                            Debug.LogWarning($"[TreeManager] Tile tại index {tileIndex} trong targetTiles là null cho mùa {season}");
                        }
                    }
                }
                else
                {
                    notFoundCount++;
                    if (notFoundCount <= 3)
                    {
                        Debug.LogWarning($"[TreeManager] Index {tileIndex} vượt quá phạm vi targetTiles (count: {targetTiles.Count})");
                    }
                }
            }
        }

        // Cũng duyệt qua bounds để tìm các cell mới có thể đã được thêm vào
        BoundsInt bounds = forestTreeTilemap.cellBounds;
        bounds.min -= new Vector3Int(1, 1, 0);
        bounds.max += new Vector3Int(1, 1, 0);

        for (int x = bounds.min.x; x < bounds.max.x; x++)
        {
            for (int y = bounds.min.y; y < bounds.max.y; y++)
            {
                var cell = new Vector3Int(x, y, 0);
                
                // Nếu cell chưa được map, thử tìm index và map nó
                if (!cellToTileIndexMap.ContainsKey(cell))
                {
                    TileBase currentTile = forestTreeTilemap.GetTile(cell);
                    if (currentTile != null)
                    {
                        int tileIndex = FindTileIndex(currentTile);
                        if (tileIndex >= 0)
                        {
                            cellToTileIndexMap[cell] = tileIndex;
                            // Áp dụng tile mới ngay
                            if (tileIndex < targetTiles.Count && targetTiles[tileIndex] != null)
                            {
                                forestTreeTilemap.SetTile(cell, targetTiles[tileIndex]);
                                swappedCount++;
                            }
                        }
                    }
                }
            }
        }

        Debug.Log($"[TreeManager] Đã đổi {swappedCount} tiles cây cho mùa {season}. Bỏ qua (đã đúng): {skippedCount}, Không tìm thấy: {notFoundCount}, Null tiles: {nullTileCount}");
    }

    /// <summary>
    /// Tìm index của một tile trong bất kỳ danh sách mùa nào
    /// Sử dụng nhiều cách so sánh để tăng độ chính xác
    /// </summary>
    private int FindTileIndex(TileBase tile)
    {
        if (tile == null) return -1;

        // Cách 1: So sánh reference trực tiếp (nhanh nhất)
        // Tìm trong Spring trước (mùa mặc định)
        for (int i = 0; i < forestTiles_Spring.Count; i++)
        {
            if (forestTiles_Spring[i] != null)
            {
                // So sánh reference
                if (forestTiles_Spring[i] == tile)
                    return i;
                // So sánh tên (fallback)
                if (forestTiles_Spring[i].name == tile.name)
                    return i;
            }
        }

        // Tìm trong Summer
        for (int i = 0; i < forestTiles_Summer.Count; i++)
        {
            if (forestTiles_Summer[i] != null)
            {
                if (forestTiles_Summer[i] == tile)
                    return i;
                if (forestTiles_Summer[i].name == tile.name)
                    return i;
            }
        }

        // Tìm trong Fall
        for (int i = 0; i < forestTiles_Fall.Count; i++)
        {
            if (forestTiles_Fall[i] != null)
            {
                if (forestTiles_Fall[i] == tile)
                    return i;
                if (forestTiles_Fall[i].name == tile.name)
                    return i;
            }
        }

        // Tìm trong Winter
        for (int i = 0; i < forestTiles_Winter.Count; i++)
        {
            if (forestTiles_Winter[i] != null)
            {
                if (forestTiles_Winter[i] == tile)
                    return i;
                if (forestTiles_Winter[i].name == tile.name)
                    return i;
            }
        }

        return -1; // Không tìm thấy
    }

    /// <summary>
    /// Debug: Liệt kê tất cả tiles hiện có trong Forest_Tree
    /// </summary>
    private void DebugForestTiles()
    {
        if (forestTreeTilemap == null) return;

        var bounds = forestTreeTilemap.cellBounds;
        HashSet<TileBase> uniqueTiles = new HashSet<TileBase>();

        for (int x = bounds.min.x; x < bounds.max.x; x++)
        {
            for (int y = bounds.min.y; y < bounds.max.y; y++)
            {
                var cell = new Vector3Int(x, y, 0);
                TileBase tile = forestTreeTilemap.GetTile(cell);
                if (tile != null)
                {
                    uniqueTiles.Add(tile);
                }
            }
        }

        Debug.Log($"[TreeManager] Tìm thấy {uniqueTiles.Count} loại tiles khác nhau trong Forest_Tree:");

        // So sánh với tiles trong Spring list
        Debug.Log($"[TreeManager] Spring list có {forestTiles_Spring.Count} tiles:");
        for (int i = 0; i < forestTiles_Spring.Count; i++)
        {
            if (forestTiles_Spring[i] != null)
            {
                bool foundInScene = uniqueTiles.Contains(forestTiles_Spring[i]);
                Debug.Log($"  [{i}] {forestTiles_Spring[i].name} - {(foundInScene ? "✓ CÓ trong scene" : "✗ KHÔNG có trong scene")}");
            }
            else
            {
                Debug.LogWarning($"  [{i}] NULL");
            }
        }
    }

    /// <summary>
    /// Lấy danh sách tiles cho mùa cụ thể
    /// </summary>
    private List<TileBase> GetForestTilesForSeason(Season season)
    {
        switch (season)
        {
            case Season.Spring:
                // Xuân có tiles riêng
                return forestTiles_Spring;
            
            case Season.Summer:
                // Hạ có tiles riêng
                return forestTiles_Summer;
            
            case Season.Fall:
                // Thu có tiles riêng
                return forestTiles_Fall;
            
            case Season.Winter:
                // Đông: nếu có tiles riêng thì dùng, không thì dùng Spring
                if (forestTiles_Winter != null && forestTiles_Winter.Count > 0)
                    return forestTiles_Winter;
                else
                    return forestTiles_Spring; // Dùng Spring làm mặc định
            
            default:
                return forestTiles_Spring; // Mặc định dùng Spring
        }
    }

    /// <summary>
    /// Lấy duration của axe animation để đồng bộ với tree tile animation
    /// </summary>
    private float GetAxeAnimationDuration()
    {
        // Nếu đã set manual duration thì dùng nó
        if (axeAnimationDuration > 0f)
        {
            return axeAnimationDuration;
        }

        // Nếu không, thử lấy từ Animator
        if (playerAnimator != null)
        {
            // Lấy clip "AxeBlend" hoặc clip có chứa "Axe" từ Animator
            RuntimeAnimatorController ac = playerAnimator.runtimeAnimatorController;
            if (ac != null)
            {
                foreach (AnimationClip clip in ac.animationClips)
                {
                    if (clip != null && clip.name.Contains("Axe"))
                    {
                        float duration = clip.length;
                        Debug.Log($"[TreeManager] Tìm thấy axe animation clip '{clip.name}' với duration {duration}s");
                        return duration;
                    }
                }
            }
        }

        // Fallback về giá trị mặc định
        Debug.LogWarning("[TreeManager] Không tìm thấy axe animation duration, dùng giá trị mặc định 0.5s");
        return 0.5f;
    }

    /// <summary>
    /// Track một small tree đã có sẵn trên map (gọi khi vẽ cây con mới vào map)
    /// </summary>
    public void TrackExistingSmallTree(Vector3Int cell)
    {
        if (forestTreeTilemap == null || dayNightManager == null) return;
        if (smallTreeSpawnTimes.ContainsKey(cell)) return; // Đã được track rồi

        TileBase currentTile = forestTreeTilemap.GetTile(cell);
        if (currentTile == null) return;

        // Tìm mapping cho small tree này
        foreach (var mapping in treeChopMappings)
        {
            if (mapping.smallTreeTile == currentTile || 
                (mapping.smallTreeTile != null && mapping.smallTreeTile.name == currentTile.name))
            {
                double currentTime = dayNightManager.GetGameSecondsAbsolute();
                smallTreeSpawnTimes[cell] = currentTime;
                Debug.Log($"[TreeManager] Đã track small tree tại {cell}. Sẽ lớn lên sau {mapping.smallTreeGrowTimeDays} ngày");
                return;
            }
        }
    }

    /// <summary>
    /// Spawn small tree tại vị trí cell. Small tree sẽ lớn lên thành big tree sau 3 ngày (hoặc theo smallTreeGrowTimeDays) theo mùa hiện tại
    /// </summary>
    public void SpawnSmallTree(Vector3Int cell, TreeChopTileMapping mapping = null)
    {
        if (forestTreeTilemap == null)
        {
            Debug.LogWarning("[TreeManager] forestTreeTilemap là null, không thể spawn small tree!");
            return;
        }

        // Kiểm tra cell đã có tile chưa
        if (forestTreeTilemap.GetTile(cell) != null)
        {
            Debug.LogWarning($"[TreeManager] Cell {cell} đã có tile, không thể spawn small tree!");
            return;
        }

        // Tìm mapping nếu chưa được cung cấp
        if (mapping == null)
        {
            if (treeChopMappings.Count > 0)
            {
                // Dùng mapping đầu tiên có smallTreeTile
                foreach (var m in treeChopMappings)
                {
                    if (m.smallTreeTile != null)
                    {
                        mapping = m;
                        break;
                    }
                }
            }
        }

        if (mapping == null || mapping.smallTreeTile == null)
        {
            Debug.LogWarning("[TreeManager] Không tìm thấy mapping với smallTreeTile!");
            return;
        }

        // Spawn small tree
        forestTreeTilemap.SetTile(cell, mapping.smallTreeTile);
        
        // Lưu thời gian spawn để track khi nào lớn lên
        if (dayNightManager != null)
        {
            double spawnTime = dayNightManager.GetGameSecondsAbsolute();
            smallTreeSpawnTimes[cell] = spawnTime;
            Debug.Log($"[TreeManager] Spawn small tree tại {cell}, sẽ lớn lên sau {mapping.smallTreeGrowTimeDays} ngày");
        }
        else
        {
            Debug.LogWarning("[TreeManager] Không tìm thấy DayAndNightManager, small tree sẽ không lớn lên!");
        }
    }
}

