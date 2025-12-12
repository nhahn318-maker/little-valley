using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.EventSystems;

public class PlayerFarmController : MonoBehaviour {
    [Header("Tilemaps")]
    [SerializeField] private Tilemap tm_Ground;
    [SerializeField] private Tilemap tm_Grass;
    [SerializeField] private Tilemap tm_Soil;
    [SerializeField] private Tilemap tm_WetSoil;
    [SerializeField] private Tilemap tm_Crop;

    [Header("Refs")]
    [SerializeField] private PlayerMovement playerMovement;
    [SerializeField] private Animator anim;
    [SerializeField] private TileMapManager tileMapManager;
    [SerializeField] private SeasonManager seasonManager;

    [Header("Inventory/Items")]
    [SerializeField] private Toolbar_UI toolbar;
    [SerializeField] private List<ItemData> itemDatabase;     // để tra harvest item nếu chưa kéo cụ thể
    [SerializeField] private ItemData beetrootData;           // optional
    [SerializeField] private ItemData cabbageData;            // optional
    [SerializeField] private ItemData tomatoData;             // NEW optional
    [SerializeField] private ItemData watermelonData;         // NEW optional
    [SerializeField] private ItemData strawberryData;         // NEW optional
    [SerializeField] private ItemData grapesData;
    [SerializeField] private ItemData pumpkinData;
    [SerializeField] private ItemData grainData;            // Lúa - thức ăn cho gà

    [Header("Grow Config (seconds per stage)")]
    [SerializeField] private float beetrootSecondsPerStage = 20f;
    [SerializeField] private float cabbageSecondsPerStage = 25f;
    [SerializeField] private float tomatoSecondsPerStage = 18f; // tuỳ chỉnh
    [SerializeField] private float watermelonSecondsPerStage = 30f; // tuỳ chỉnh
    [SerializeField] private float strawberrySecondsPerStage = 22f; // tuỳ chỉnh
    [SerializeField] private float grapesSecondsPerStage = 22f;
    [SerializeField] private float pumpkinSecondsPerStage = 25f;
    [SerializeField] private float grainSecondsPerStage = 20f;      // Lúa - thời gian phát triển

    [Header("Player")]
    [SerializeField] private Player player;
    [Header("Input")]
    [SerializeField] private bool enableMouseActions = true;
    [SerializeField] private Camera targetCamera;
    [SerializeField] private RectTransform toolbarUIRoot;
    [SerializeField] private bool blockActionsOnlyToolbar = true;
    [Header("Mouse Action Movement")]
    [SerializeField] private float actionReachDistance = 0.5f;
    [SerializeField] private float actionMoveTimeout = 1.5f;

    private Dictionary<string, ItemData> _itemByName;
    private readonly HashSet<Vector3Int> growing = new HashSet<Vector3Int>();
    private readonly Dictionary<Vector3Int, TilemapState> stateCache = new Dictionary<Vector3Int, TilemapState>();
    private bool stateCacheInitialized;
    private Coroutine pendingMouseActionRoutine;
    private static readonly List<RaycastResult> toolbarRaycastResults = new List<RaycastResult>();

    private enum FarmActionType
    {
        Hoe,
        Plant,
        Water,
        Harvest
    }

    void Awake()
    {
        _itemByName = new Dictionary<string, ItemData>();
        if (itemDatabase != null)
        {
            foreach (var it in itemDatabase)
            {
                if (it != null && !string.IsNullOrEmpty(it.itemName))
                    _itemByName[it.itemName] = it;
            }
        }

        if (targetCamera == null)
        {
            targetCamera = Camera.main;
        }

        BuildStateCache();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.C)) HandleHoeAction();
        if (Input.GetKeyDown(KeyCode.V)) HandlePlantAction();
        if (Input.GetKeyDown(KeyCode.B)) HandleWaterAction();
        if (Input.GetKeyDown(KeyCode.M)) HandleHarvestAction();

        if (enableMouseActions && Input.GetMouseButtonDown(0) && !IsPointerOverBlockedUI())
        {
            HandleMousePrimaryAction();
        }
    }

    private bool IsPointerOverBlockedUI()
    {
        if (blockActionsOnlyToolbar && toolbarUIRoot != null)
        {
            if (!toolbarUIRoot.gameObject.activeInHierarchy) return false;

            var cam = GetCanvasCamera(toolbarUIRoot);
            if (RectTransformUtility.RectangleContainsScreenPoint(toolbarUIRoot, Input.mousePosition, cam))
                return true;

            if (EventSystem.current == null) return false;
            toolbarRaycastResults.Clear();
            var pointerData = new PointerEventData(EventSystem.current) { position = Input.mousePosition };
            EventSystem.current.RaycastAll(pointerData, toolbarRaycastResults);
            for (int i = 0; i < toolbarRaycastResults.Count; i++)
            {
                if (toolbarRaycastResults[i].gameObject.GetComponentInParent<Toolbar_UI>() != null)
                    return true;
            }
            return false;
        }

        if (EventSystem.current == null) return false;
        return EventSystem.current.IsPointerOverGameObject();
    }

    // ====== Actions ======
    private void HandleHoeAction(bool useMouseTarget = false, Vector3Int? overrideCell = null)
    {
        if (!IsHoeSelected()) { Debug.Log("Không phải cuốc"); return; }

        Vector3Int targetCell;
        if (overrideCell.HasValue)
            targetCell = overrideCell.Value;
        else if (!TryGetActionCell(tm_Soil, useMouseTarget, out targetCell))
        {
            Debug.Log("Không xác định được ô để cuốc.");
            return;
        }

        // ✅ KHÔNG dựa vào tm_Grass nữa — đọc state từ dữ liệu
        var state = GetState(targetCell);
        if (!IsTillableState(state))
        {
            Debug.Log($"Không thể cuốc. State hiện tại: {state}");
            return;
        }

        // Vệ sinh các lớp overlay
        tm_Grass.SetTile(targetCell, null);
        tm_WetSoil.SetTile(targetCell, null);
        tm_Crop.SetTile(targetCell, null);

        // Vẽ Soil + cập nhật state
        tm_Soil.SetTile(targetCell, tileMapManager.DugSoilRuleTile);
        RefreshNeighbors(targetCell);
        tileMapManager.SetTerrainState(targetCell.x, targetCell.y, TilemapState.Soil);
        CacheState(targetCell, TilemapState.Soil);

        Vector2 dir = playerMovement.LastMoveDirection;
        if (dir == Vector2.zero) dir = Vector2.down;
        PlayHoeAnimation(dir);
    }

    private void HandlePlantAction(bool useMouseTarget = false, Vector3Int? overrideCell = null)
    {
        if (!TryGetSelectedSeedCropType(out var cropType, out var seedName))
        {
            Debug.Log("Slot hiện tại không phải hạt giống được hỗ trợ.");
            return;
        }

        // Kiểm tra mùa nếu có SeasonManager
        if (seasonManager != null && !IsCropAvailableInCurrentSeason(cropType))
        {
            Season currentSeason = seasonManager.GetCurrentSeason();
            string seasonName = seasonManager.GetSeasonName(currentSeason);
            string[] availableSeasons = GetAvailableSeasonsForCrop(cropType);
            string cropName = GetCropName(cropType);
            
            // Hiển thị dialog thông báo
            NotificationDialog.ShowCropSeasonError(cropName, seasonName, availableSeasons);
            
            Debug.Log($"Không thể trồng {cropType} vào mùa {seasonName}. Hãy đợi mùa phù hợp.");
            return;
        }

        Vector3Int target;
        if (overrideCell.HasValue)
            target = overrideCell.Value;
        else if (!TryGetActionCell(tm_Soil, useMouseTarget, out target))
        {
            Debug.Log("Không xác định được ô để trồng.");
            return;
        }

        // Cho phép trồng nếu ô đang là Soil (đã cuốc) và chưa có crop hiển thị
        var soil = tm_Soil.GetTile(target);
        var cropT = tm_Crop.GetTile(target);

        if (soil == tileMapManager.DugSoilRuleTile && cropT == null)
        {
            // phải có hạt
            if (!TryConsumeItem(seedName, 1))
            {
                // Hiển thị dialog thông báo không đủ hạt giống
                int currentCount = GetItemCount(seedName);
                NotificationDialog.ShowInsufficientItemError(seedName, 1, currentCount);
                
                Debug.Log($"Không đủ hạt giống: {seedName}");
                return;
            }

            var stages = tileMapManager.GetStages(cropType);
            if (stages == null || stages.Count == 0)
            {
                Debug.LogWarning($"Chưa gán stages cho {cropType}");
                return;
            }

            tm_Crop.SetTile(target, stages[0]);
            tileMapManager.SetPlanted(target.x, target.y, cropType);
            CacheState(target, TilemapState.Planted);
            StartGrowthIfNeeded(target);
        }
        else
        {
            Debug.Log("Không thể trồng cây - Kiểm tra điều kiện (phải là ô Soil trống).");
        }
    }

    private void HandleWaterAction(bool useMouseTarget = false, Vector3Int? overrideCell = null)
    {
        if (!IsWateringCanSelected()) { Debug.Log("Không phải bình tưới"); return; }

        Vector3Int target;
        if (overrideCell.HasValue)
            target = overrideCell.Value;
        else if (!TryGetActionCell(tm_Soil, useMouseTarget, out target))
        {
            Debug.Log("Không xác định được ô để tưới.");
            return;
        }
        var soil = tm_Soil.GetTile(target);
        var wet = tm_WetSoil.GetTile(target);
        var state = GetState(target);

        if (soil == tileMapManager.DugSoilRuleTile && wet == null)
        {
            Vector2 dir = playerMovement.LastMoveDirection;
            if (dir == Vector2.zero) dir = Vector2.down;
            PlayWateringAnimation(dir);

            tm_WetSoil.SetTile(target, tileMapManager.WetSoilRuleTile);

            bool isPlanted = state == TilemapState.Planted;
            if (!isPlanted)
                isPlanted = tileMapManager.IsPlanted(target);

            if (isPlanted)
            {
                tileMapManager.SetWatered(target.x, target.y, true);
                CacheState(target, TilemapState.Planted);
                StartGrowthIfNeeded(target);
            }
            else
            {
                tileMapManager.SetWatered(target.x, target.y, true);
                CacheState(target, TilemapState.WetSoil);
            }
        }
        else
        {
            Debug.Log($"Không thể tưới - Soil:{soil != null} Wet:{wet != null}");
        }
    }

    private void HandleHarvestAction(bool useMouseTarget = false, Vector3Int? overrideCell = null)
    {
        Vector3Int target;
        if (overrideCell.HasValue)
            target = overrideCell.Value;
        else if (!TryGetActionCell(tm_Ground, useMouseTarget, out target))
        {
            Debug.Log("Không xác định được ô để thu hoạch.");
            return;
        }

        var crop = tileMapManager.GetCropType(target);
        var stages = tileMapManager.GetStages(crop);
        if (crop == CropType.None || stages == null || stages.Count == 0)
        {
            Debug.Log("Không có cây để thu hoạch.");
            return;
        }

        int curStage = tileMapManager.GetGrowthStage(target);
        int last = stages.Count - 1;

        // Kiểm tra nếu là Grain và đã mature thì phải cầm Sickle
        if (crop == CropType.Grain && curStage >= last)
        {
            if (!IsSickleSelected())
            {
                Debug.Log("Phải cầm Sickle để thu hoạch Grain!");
                return;
            }

            // Play Sickle animation
            Vector2 dir = playerMovement.LastMoveDirection;
            if (dir == Vector2.zero) dir = Vector2.down;
            if (playerMovement != null)
            {
                playerMovement.PlaySickleAnimation(dir);
            }
        }

        if (curStage >= last)
        {
            tm_Crop.SetTile(target, null);
            tileMapManager.SetHarvested(target.x, target.y, TilemapState.WetSoil);
            CacheState(target, TilemapState.WetSoil);

            if (player != null && player.inventory != null)
            {
                ItemData data = null;
                switch (crop)
                {
                    case CropType.Beetroot: data = beetrootData ?? GetItemDataByName("Beetroot"); break;
                    case CropType.Cabbage: data = cabbageData ?? GetItemDataByName("Cabbage"); break;
                    case CropType.Tomato: data = tomatoData ?? GetItemDataByName("Tomato"); break;
                    case CropType.Watermelon: data = watermelonData ?? GetItemDataByName("Watermelon"); break;
                    case CropType.Strawberry: data = strawberryData ?? GetItemDataByName("Strawberry"); break;
                    case CropType.Grapes: data = grapesData ?? GetItemDataByName("Grapes"); break;
                    case CropType.Pumpkin: data = pumpkinData ?? GetItemDataByName("Pumpkin"); break;
                    case CropType.Grain: data = grainData ?? GetItemDataByName("Grain"); break;
                }
                if (data != null) player.inventory.AddByData(data);
            }

            Debug.Log($"Đã thu hoạch {crop}!");
        }
        else
        {
            Debug.Log("Chưa chín để thu hoạch.");
        }
    }

    // ====== Growth (chỉ khi ô đang watered) ======
    private void StartGrowthIfNeeded(Vector3Int cell)
    {
        if (!tileMapManager.IsPlanted(cell)) return;

        var crop = tileMapManager.GetCropType(cell);
        var stages = tileMapManager.GetStages(crop);
        if (stages == null || stages.Count == 0) return;

        int stage = tileMapManager.GetGrowthStage(cell);
        int last = stages.Count - 1;
        if (stage >= last) return;
        if (growing.Contains(cell)) return;

        growing.Add(cell);
        float seconds = GetSecondsPerStage(crop);
        StartCoroutine(GrowOnlyWhenWet(cell, crop, stage + 1, seconds));
    }

    private IEnumerator GrowOnlyWhenWet(Vector3Int cellPos, CropType crop, int startStage, float secondsPerStage)
    {
        var stages = tileMapManager.GetStages(crop);
        int last = stages.Count - 1;

        for (int s = startStage; s <= last; s++)
        {
            float t = 0f;
            while (t < secondsPerStage)
            {
                if (tileMapManager.IsWatered(cellPos)) t += Time.deltaTime;
                yield return null;
            }
            tm_Crop.SetTile(cellPos, stages[s]);
            tileMapManager.SetGrowthStage(cellPos.x, cellPos.y, s);
        }
        growing.Remove(cellPos);
    }

    public void KickAllGrowth()
    {
        foreach (var d in LoadDataManager.userInGame.mapInGame.lstTilemapDetail)
        {
            if (d.tilemapState == TilemapState.Planted && d.crop != CropType.None)
            {
                var stages = tileMapManager.GetStages(d.crop);
                if (stages == null || stages.Count == 0) continue;
                if (d.growthStage < stages.Count - 1)
                {
                    var cell = new Vector3Int(d.x, d.y, 0);
                    StartGrowthIfNeeded(cell);
                }
            }
        }
    }
    private void ExecuteFarmAction(FarmActionType type, Vector3Int cell)
    {
        switch (type)
        {
            case FarmActionType.Hoe:
                HandleHoeAction(false, cell);
                break;
            case FarmActionType.Plant:
                HandlePlantAction(false, cell);
                break;
            case FarmActionType.Water:
                HandleWaterAction(false, cell);
                break;
            case FarmActionType.Harvest:
                HandleHarvestAction(false, cell);
                break;
        }
    }

    private bool TryQueueMouseAction(FarmActionType type, Tilemap tilemap, Vector3Int cell)
    {
        if (playerMovement == null || tilemap == null) return false;

        Vector3 worldTarget = tilemap.GetCellCenterWorld(cell);
        Vector2 target2D = new Vector2(worldTarget.x, worldTarget.y);
        if (Vector2.Distance(playerMovement.Position, target2D) <= actionReachDistance)
            return false;

        playerMovement.MoveToWorldPosition(target2D);
        if (pendingMouseActionRoutine != null)
            StopCoroutine(pendingMouseActionRoutine);
        pendingMouseActionRoutine = StartCoroutine(WaitAndExecuteQueuedAction(type, cell, target2D));
        return true;
    }

    private IEnumerator WaitAndExecuteQueuedAction(FarmActionType type, Vector3Int cell, Vector2 worldTarget)
    {
        float elapsed = 0f;
        while (elapsed < actionMoveTimeout)
        {
            if (playerMovement == null)
            {
                pendingMouseActionRoutine = null;
                yield break;
            }

            if (Vector2.Distance(playerMovement.Position, worldTarget) <= actionReachDistance)
            {
                ExecuteFarmAction(type, cell);
                pendingMouseActionRoutine = null;
                yield break;
            }

            elapsed += Time.deltaTime;
            yield return null;
        }

        pendingMouseActionRoutine = null;
        Debug.Log("Không thể tới gần ô mục tiêu để thực hiện hành động.");
    }

    // ====== Helpers ======
    private Vector3Int GetTargetCell(Tilemap tilemap)
    {
        Vector2 dir = playerMovement.LastMoveDirection;
        if (dir == Vector2.zero) dir = Vector2.down;
        else
        {
            if (Mathf.Abs(dir.x) >= Mathf.Abs(dir.y)) dir = new Vector2(Mathf.Sign(dir.x), 0);
            else dir = new Vector2(0, Mathf.Sign(dir.y));
        }
        Vector3Int playerCell = tilemap.WorldToCell(transform.position);
        return playerCell + new Vector3Int((int)dir.x, (int)dir.y, 0);
    }

    private bool TryGetMouseTargetCell(Tilemap tilemap, out Vector3Int cell)
    {
        cell = Vector3Int.zero;
        var cam = targetCamera != null ? targetCamera : Camera.main;
        if (cam == null) return false;

        Vector3 world = cam.ScreenToWorldPoint(Input.mousePosition);
        world.z = 0f;
        cell = tilemap.WorldToCell(world);
        return true;
    }

    private bool TryGetActionCell(Tilemap tilemap, bool useMouse, out Vector3Int cell)
    {
        if (useMouse)
        {
            return TryGetMouseTargetCell(tilemap, out cell);
        }

        cell = GetTargetCell(tilemap);
        return true;
    }

    private void RefreshNeighbors(Vector3Int cell)
    {
        for (int x = -1; x <= 1; x++)
            for (int y = -1; y <= 1; y++)
                tm_Soil.RefreshTile(new Vector3Int(cell.x + x, cell.y + y, cell.z));
    }

    private void PlayHoeAnimation(Vector2 dir)
    {
        anim.SetFloat("HoeX", dir.x);
        anim.SetFloat("HoeY", dir.y);
        anim.SetTrigger("Hoe");
    }

    private void PlayWateringAnimation(Vector2 dir)
    {
        anim.SetFloat("WateringX", dir.x);
        anim.SetFloat("WateringY", dir.y);
        anim.SetTrigger("Watering");
    }

    private ItemData GetSelectedItemData()
    {
        if (toolbar == null) return null;
        string name = toolbar.GetSelectedItemName();
        if (string.IsNullOrEmpty(name)) return null;
        return _itemByName.TryGetValue(name, out var data) ? data : null;
    }

    private bool IsWateringCanSelected()
    {
        var cur = GetSelectedItemData();
        return cur != null && cur.itemType == ItemType.Tool && cur.toolType == ToolType.Watering_Can;
    }

    private bool IsHoeSelected()
    {
        var cur = GetSelectedItemData();
        return cur != null && cur.itemType == ItemType.Tool && cur.toolType == ToolType.Hoe;
    }

    private bool IsSickleSelected()
    {
        var cur = GetSelectedItemData();
        return cur != null && cur.itemType == ItemType.Tool && cur.toolType == ToolType.Sickle;
    }

    // Map seed name -> CropType
    private bool TryGetSelectedSeedCropType(out CropType cropType, out string seedName)
    {
        cropType = CropType.None; seedName = null;
        var cur = GetSelectedItemData();

        string itemName = cur?.itemName;
        if (string.IsNullOrEmpty(itemName))
        {
            itemName = toolbar != null ? toolbar.GetSelectedItemName() : null;
        }
        if (string.IsNullOrEmpty(itemName)) return false;

        string norm = itemName.Replace(' ', '_');

        if (norm == "Beetroot_Seeds") { cropType = CropType.Beetroot; seedName = itemName; return true; }
        if (norm == "Cabbage_Seeds") { cropType = CropType.Cabbage; seedName = itemName; return true; }
        if (norm == "Tomato_Seeds") { cropType = CropType.Tomato; seedName = itemName; return true; }
        if (norm == "Watermelon_Seeds") { cropType = CropType.Watermelon; seedName = itemName; return true; }
        if (norm == "Strawberry_Seeds") { cropType = CropType.Strawberry; seedName = itemName; return true; }
        if (norm == "Grapes_Seeds") { cropType = CropType.Grapes; seedName = itemName; return true; }
        if (norm == "Pumpkin_Seeds") { cropType = CropType.Pumpkin; seedName = itemName; return true; }
        if (norm == "Grain_Seeds") { cropType = CropType.Grain; seedName = itemName; return true; }
        return false;
    }

    private bool TryConsumeItem(string itemName, int amount = 1)
    {
        if (player?.inventory == null || string.IsNullOrEmpty(itemName) || amount <= 0) return false;

        int remain = amount;
        for (int i = 0; i < player.inventory.slots.Count && remain > 0; i++)
        {
            var s = player.inventory.slots[i];
            if (s.itemName == itemName && s.count > 0)
            {
                int take = Mathf.Min(s.count, remain);
                s.count -= take;
                if (s.count == 0)
                {
                    s.itemName = "";
                    s.icon = null;
                }
                player.inventory.slots[i] = s;
                remain -= take;
            }
        }
        bool ok = (remain == 0);
        if (ok) player.inventory.OnChanged?.Invoke();
        return ok;
    }

    private float GetSecondsPerStage(CropType crop)
    {
        switch (crop)
        {
            case CropType.Beetroot: return beetrootSecondsPerStage;
            case CropType.Cabbage: return cabbageSecondsPerStage;
            case CropType.Tomato: return tomatoSecondsPerStage;
            case CropType.Watermelon: return watermelonSecondsPerStage;
            case CropType.Strawberry: return strawberrySecondsPerStage;
            case CropType.Grapes: return grapesSecondsPerStage;
            case CropType.Pumpkin: return pumpkinSecondsPerStage;
            case CropType.Grain: return grainSecondsPerStage;
            default: return 0f;
        }
    }

    private ItemData GetItemDataByName(string name)
    {
        if (string.IsNullOrEmpty(name) || itemDatabase == null) return null;
        if (_itemByName.TryGetValue(name, out var it)) return it;
        string Norm(string s) => string.IsNullOrEmpty(s) ? "" : s.Replace(' ', '_').ToLowerInvariant();
        string key = Norm(name);
        foreach (var d in itemDatabase)
        {
            if (d != null && Norm(d.itemName) == key) return d;
        }
        return null;
    }

    // ====== NEW: đọc state từ dữ liệu, tránh phụ thuộc tm_Grass ======
    private TilemapState GetState(Vector3Int cell)
    {
        if (!stateCacheInitialized)
            BuildStateCache();

        if (stateCache.TryGetValue(cell, out var cached))
            return cached;

        var map = LoadDataManager.userInGame?.mapInGame;
        if (map != null && map.lstTilemapDetail != null)
        {
            for (int i = 0; i < map.lstTilemapDetail.Count; i++)
            {
                var d = map.lstTilemapDetail[i];
                if (d.x == cell.x && d.y == cell.y)
                {
                    CacheState(cell, d.tilemapState);
                    return d.tilemapState;
                }
            }
        }

        CacheState(cell, TilemapState.Grass);
        return TilemapState.Grass; // mặc định
    }

    private bool IsTillableState(TilemapState state)
    {
        // Cho cuốc khi là cỏ hoặc nền đất thường (không planted)
        return state == TilemapState.Grass || state == TilemapState.Ground;
    }

    private void BuildStateCache()
    {
        stateCache.Clear();
        var map = LoadDataManager.userInGame?.mapInGame;
        if (map != null && map.lstTilemapDetail != null)
        {
            for (int i = 0; i < map.lstTilemapDetail.Count; i++)
            {
                var d = map.lstTilemapDetail[i];
                stateCache[new Vector3Int(d.x, d.y, 0)] = d.tilemapState;
            }
        }
        stateCacheInitialized = true;
    }

    private void CacheState(Vector3Int cell, TilemapState state)
    {
        if (!stateCacheInitialized)
            BuildStateCache();
        stateCache[cell] = state;
    }

    /// <summary>
    /// Kiểm tra crop có thể trồng vào mùa hiện tại không
    /// Có thể override method này để tùy chỉnh logic theo mùa
    /// </summary>
    private bool IsCropAvailableInCurrentSeason(CropType cropType)
    {
        if (seasonManager == null) return true; // Nếu không có SeasonManager thì cho phép tất cả

        Season currentSeason = seasonManager.GetCurrentSeason();

        // Mapping crop với mùa có thể trồng (có thể tùy chỉnh)
        switch (cropType)
        {
            case CropType.Beetroot:
                return currentSeason == Season.Spring || currentSeason == Season.Fall;
            
            case CropType.Cabbage:
                return currentSeason == Season.Spring || currentSeason == Season.Fall;
            
            case CropType.Tomato:
                return currentSeason == Season.Summer;
            
            case CropType.Watermelon:
                return currentSeason == Season.Summer;
            
            case CropType.Strawberry:
                return currentSeason == Season.Spring || currentSeason == Season.Summer;
            
            case CropType.Grapes:
                return currentSeason == Season.Summer || currentSeason == Season.Fall;
            
            case CropType.Pumpkin:
                return currentSeason == Season.Fall;
            
            case CropType.Grain:
                return currentSeason == Season.Spring || currentSeason == Season.Summer || currentSeason == Season.Fall; // Lúa trồng được 3 mùa
            
            default:
                return true; // Mặc định cho phép tất cả
        }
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
        return targetCamera != null ? targetCamera : Camera.main;
    }

    public RectTransform GetToolbarRect()
    {
        return toolbar != null ? toolbar.GetComponent<RectTransform>() : null;
    }

    private void HandleMousePrimaryAction()
    {
        if (pendingMouseActionRoutine != null)
        {
            StopCoroutine(pendingMouseActionRoutine);
            pendingMouseActionRoutine = null;
        }

        var selected = GetSelectedItemData();
        Tilemap targetMap = null;
        FarmActionType actionType = FarmActionType.Harvest;

        if (selected != null && selected.itemType == ItemType.Tool)
        {
            if (selected.toolType == ToolType.Hoe)
            {
                targetMap = tm_Soil;
                actionType = FarmActionType.Hoe;
            }
            else if (selected.toolType == ToolType.Watering_Can)
            {
                targetMap = tm_Soil;
                actionType = FarmActionType.Water;
            }
            else if (selected.toolType == ToolType.Sickle)
            {
                // Sickle dùng để thu hoạch Grain
                targetMap = tm_Ground;
                actionType = FarmActionType.Harvest;
            }
            else
            {
                return;
            }
        }
        else if (TryGetSelectedSeedCropType(out _, out _))
        {
            targetMap = tm_Soil;
            actionType = FarmActionType.Plant;
        }
        else if (selected == null)
        {
            targetMap = tm_Ground;
            actionType = FarmActionType.Harvest;
        }
        else
        {
            return;
        }

        if (targetMap == null) return;

        if (!TryGetActionCell(targetMap, true, out var cell))
        {
            Debug.Log("Không xác định được ô mục tiêu.");
            return;
        }

        if (TryQueueMouseAction(actionType, targetMap, cell))
            return;

        ExecuteFarmAction(actionType, cell);
    }

    public bool IsHandsEmpty()
    {
        var selected = GetSelectedItemData();
        if (selected == null) return true;
        if (selected.itemType == ItemType.Tool) return false;
        if (TryGetSelectedSeedCropType(out _, out _)) return false;
        return string.IsNullOrEmpty(toolbar?.GetSelectedItemName());
    }
    
    /// <summary>
    /// Lấy danh sách mùa có thể trồng crop (dạng tên tiếng Việt)
    /// </summary>
    private string[] GetAvailableSeasonsForCrop(CropType cropType)
    {
        if (seasonManager == null) return new string[] { "Tất cả" };
        
        List<string> seasons = new List<string>();
        
        switch (cropType)
        {
            case CropType.Beetroot:
            case CropType.Cabbage:
                seasons.Add(seasonManager.GetSeasonName(Season.Spring));
                seasons.Add(seasonManager.GetSeasonName(Season.Fall));
                break;
            
            case CropType.Tomato:
            case CropType.Watermelon:
                seasons.Add(seasonManager.GetSeasonName(Season.Summer));
                break;
            
            case CropType.Strawberry:
                seasons.Add(seasonManager.GetSeasonName(Season.Spring));
                seasons.Add(seasonManager.GetSeasonName(Season.Summer));
                break;
            
            case CropType.Grapes:
                seasons.Add(seasonManager.GetSeasonName(Season.Summer));
                seasons.Add(seasonManager.GetSeasonName(Season.Fall));
                break;
            
            case CropType.Pumpkin:
                seasons.Add(seasonManager.GetSeasonName(Season.Fall));
                break;
            
            case CropType.Grain:
                seasons.Add(seasonManager.GetSeasonName(Season.Spring));
                seasons.Add(seasonManager.GetSeasonName(Season.Summer));
                seasons.Add(seasonManager.GetSeasonName(Season.Fall));
                break;
            
            default:
                seasons.Add("Tất cả");
                break;
        }
        
        return seasons.ToArray();
    }
    
    /// <summary>
    /// Lấy tên crop (tiếng Việt)
    /// </summary>
    private string GetCropName(CropType cropType)
    {
        switch (cropType)
        {
            case CropType.Beetroot: return "Củ dền";
            case CropType.Cabbage: return "Bắp cải";
            case CropType.Tomato: return "Cà chua";
            case CropType.Watermelon: return "Dưa hấu";
            case CropType.Strawberry: return "Dâu tây";
            case CropType.Grapes: return "Nho";
            case CropType.Pumpkin: return "Bí ngô";
            case CropType.Grain: return "Lúa";
            default: return cropType.ToString();
        }
    }
    
    /// <summary>
    /// Lấy số lượng item trong inventory
    /// </summary>
    private int GetItemCount(string itemName)
    {
        if (toolbar == null || toolbar.inventory == null || toolbar.inventory.slots == null)
            return 0;
        
        int count = 0;
        foreach (var slot in toolbar.inventory.slots)
        {
            if (slot.itemName == itemName)
            {
                count += slot.count;
            }
        }
        return count;
    }
}
