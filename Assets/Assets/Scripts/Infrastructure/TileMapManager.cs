using Firebase.Database;
using Newtonsoft.Json;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class TileMapManager : MonoBehaviour {
    [Header("RuleTiles")]
    [SerializeField] private RuleTile dugSoilRuleTile;
    [SerializeField] private RuleTile wetSoilRuleTile;

    [Header("Firebase / Refs")]
    [SerializeField] private FirebaseDatabaseManager databaseManager;
    [SerializeField] private PlayerFarmController playerFarmController;
    [SerializeField] private DayAndNightManager dayNight; // NEW: dùng để lấy GameTime
    [SerializeField] private SeasonManager seasonManager;

    [Header("Tilemaps")]
    public Tilemap tm_Ground;
    public Tilemap tm_Grass;
    public Tilemap tm_Forest;
    public Tilemap tm_ForestTree;  // NEW: Tilemap riêng cho cây (Forest_Tree)
    public Tilemap tm_Crop;
    public Tilemap tm_Soil;
    public Tilemap tm_WetSoil;

    // Thêm vào phần đầu class TileMapManager
    [Header("Base tiles")]
    [SerializeField] private TileBase grassTile; // Kéo tile cỏ dùng ở tm_Grass vào đây

    [Header("Crop tiles (small -> big)")]
    [SerializeField] private List<TileBase> lstTb_Beetroot;
    [SerializeField] private List<TileBase> lstTb_Cabbage;
    [SerializeField] private List<TileBase> lstTb_Tomato;       // NEW
    [SerializeField] private List<TileBase> lstTb_Watermelon;   // NEW
    [SerializeField] private List<TileBase> lstTb_Strawberry;   // NEW
    [SerializeField] private List<TileBase> lstTb_Grapes;
    [SerializeField] private List<TileBase> lstTb_Pumpkin;
    [SerializeField] private List<TileBase> lstTb_Grain;       // Lúa - thức ăn cho gà

    [Header("Forest Tree Tiles by Season")]
    [Tooltip("Tiles cây cho mùa xuân và hạ (chung màu, theo thứ tự, phải khớp với tiles trong Forest tilemap)")]
    [SerializeField] private List<TileBase> forestTiles_SpringSummer = new List<TileBase>();
    [Tooltip("Tiles cây cho mùa thu (theo thứ tự, phải khớp với SpringSummer)")]
    [SerializeField] private List<TileBase> forestTiles_Fall = new List<TileBase>();
    [Tooltip("Tiles cây cho mùa đông (nếu không có, sẽ dùng SpringSummer)")]
    [SerializeField] private List<TileBase> forestTiles_Winter = new List<TileBase>();
    
    // Dictionary để map tile hiện tại sang tile mùa mới
    private Dictionary<TileBase, int> tileToIndexMap = new Dictionary<TileBase, int>();
    
    // Dictionary để lưu mapping từ cell position đến index của tile (dựa trên SpringSummer)
    private Dictionary<Vector3Int, int> cellToTileIndexMap = new Dictionary<Vector3Int, int>();

    [Header("Soil Dry Settings (GAME time, seconds)")]
    [Tooltip("WetSoil tồn tại tối đa (giây game). Mặc định: 2 giờ.")]
    [SerializeField] private float wetSoilDurationGame = 2 * 3600f; // 2 giờ game
    [Tooltip("Tổng thời gian từ lúc bắt đầu ướt đến khi về Grass. Mặc định: 4 giờ.")]
    [SerializeField] private float soilDurationGame = 4 * 3600f;    // 4 giờ game (tính tổng)

    // Kiểm tra khô đất định kỳ (thời gian giây thật giữa 2 lần quét)
    [SerializeField] private float decayCheckIntervalRealSeconds = 2f;

    [Header("Saving")]
    [Tooltip("Delay trước khi lưu map lên server để gom nhiều thay đổi.")]
    [SerializeField] private float mapSaveDelaySeconds = 0.4f;
    [SerializeField] private bool autoSaveEnabled = false;

    private Coroutine decayRoutine;
    private bool mapDirty;

    private IEnumerator Start()
    {
        // Chờ đăng nhập
        yield return new WaitUntil(() => LoadDataManager.firebaseUser != null);

        if (LoadDataManager.userInGame == null)
            LoadDataManager.userInGame = new User("", 0, 0, null);
        if (LoadDataManager.userInGame.mapInGame == null)
            LoadDataManager.userInGame.mapInGame = new Map(new List<TilemapDetail>());

        yield return TryLoadMapFromFirebase();

        if (LoadDataManager.userInGame.mapInGame.lstTilemapDetail == null ||
            LoadDataManager.userInGame.mapInGame.lstTilemapDetail.Count == 0)
        {
            GenerateNewGrassMap();
            RequestAutoSave(true);
        }

        yield return null;
        yield return new WaitForEndOfFrame();
        RenderMap(LoadDataManager.userInGame.mapInGame);

        yield return null;
        playerFarmController?.KickAllGrowth();

        // Bắt đầu theo dõi khô đất
        if (decayRoutine != null) StopCoroutine(decayRoutine);
        decayRoutine = StartCoroutine(SoilDecayWatcher());

        // Subscribe vào event đổi mùa
        if (seasonManager != null)
        {
            seasonManager.OnSeasonChanged += OnSeasonChanged;
            Debug.Log("[TileMapManager] Đã subscribe vào OnSeasonChanged event");
        }
        else
        {
            Debug.LogError("[TileMapManager] SeasonManager là NULL! Không thể subscribe vào event đổi mùa!");
        }

        // Khởi tạo mapping tiles cho Forest
        InitializeForestTileMapping();
        
        // Khởi tạo mapping từ cell position đến tile index
        InitializeCellToTileIndexMapping();
        
        // Debug: Liệt kê tất cả tiles hiện có trong Forest_Tree
        if (tm_ForestTree != null)
        {
            DebugForestTiles();
        }
        
        // Áp dụng tiles cho mùa hiện tại
        if (seasonManager != null && tm_ForestTree != null)
        {
            Season currentSeason = seasonManager.GetCurrentSeason();
           // Debug.Log($"[TileMapManager] Khởi tạo với mùa hiện tại: {currentSeason}");
           // Debug.Log($"[TileMapManager] SpringSummer tiles: {forestTiles_SpringSummer.Count}, Fall tiles: {forestTiles_Fall.Count}, Winter tiles: {forestTiles_Winter.Count}");
            ApplyForestTilesForSeason(currentSeason);
        }
        else
        {
            Debug.LogWarning($"[TileMapManager] SeasonManager hoặc tm_ForestTree null khi khởi tạo! tm_ForestTree: {(tm_ForestTree != null ? "OK" : "NULL")}");
        }
    }

    private void OnDestroy()
    {
        // Unsubscribe khi destroy
        if (seasonManager != null)
            seasonManager.OnSeasonChanged -= OnSeasonChanged;
    }

    /// <summary>
    /// Xử lý khi đổi mùa: xóa các crop không phù hợp mùa mới và đổi tiles cây
    /// </summary>
    private void OnSeasonChanged(Season newSeason)
    {
        Debug.Log($"[TileMapManager] OnSeasonChanged được gọi! Mùa mới: {newSeason}");
        
        if (LoadDataManager.userInGame?.mapInGame?.lstTilemapDetail == null)
        {
            Debug.LogWarning("[TileMapManager] LoadDataManager.userInGame.mapInGame.lstTilemapDetail is null!");
        }

        bool anyChanged = false;
        int removedCount = 0;

        if (LoadDataManager.userInGame?.mapInGame?.lstTilemapDetail != null)
        {
            foreach (var detail in LoadDataManager.userInGame.mapInGame.lstTilemapDetail)
            {
                // Chỉ xử lý các ô đã trồng crop
                if (detail.tilemapState == TilemapState.Planted && detail.crop != CropType.None)
                {
                    // Kiểm tra crop có phù hợp mùa mới không
                    if (!IsCropAvailableInSeason(detail.crop, newSeason))
                    {
                        // Xóa crop, chuyển về đất ướt
                        var cell = new Vector3Int(detail.x, detail.y, 0);
                        SetHarvested(detail.x, detail.y, TilemapState.WetSoil);
                        removedCount++;
                        anyChanged = true;
                    }
                }
            }

            if (anyChanged)
            {
                Debug.Log($"[TileMapManager] Đã xóa {removedCount} crop không phù hợp mùa {seasonManager.GetSeasonName(newSeason)}");
            }
        }

        // Đổi tiles cây theo mùa mới
        Debug.Log($"[TileMapManager] Kiểm tra tm_ForestTree: {(tm_ForestTree != null ? "OK" : "NULL")}");
        if (tm_ForestTree != null)
        {
            Debug.Log($"[TileMapManager] Bắt đầu đổi tiles cây cho mùa {newSeason}");
            ApplyForestTilesForSeason(newSeason);
        }
        else
        {
            Debug.LogError("[TileMapManager] tm_ForestTree là NULL! Không thể đổi tiles cây. Hãy gán Forest_Tree vào Inspector!");
        }
    }

    private void OnDisable()
    {
        if (decayRoutine != null)
        {
            StopCoroutine(decayRoutine);
            decayRoutine = null;
        }

        CancelInvoke(nameof(FlushMapSave));
        FlushMapSave();
    }

    private void GenerateNewGrassMap()
    {
        var details = new List<TilemapDetail>();
        
        // Tính bounds hợp nhất từ tất cả các tilemaps để đảm bảo không bỏ sót tiles
        BoundsInt bounds = tm_Ground != null ? tm_Ground.cellBounds : new BoundsInt();
        
        // Thêm tm_Grass vào bounds để đảm bảo tất cả tiles cỏ đã vẽ sẵn đều được quản lý
        if (tm_Grass != null)
        {
            var grassBounds = tm_Grass.cellBounds;
            bounds.min = Vector3Int.Min(bounds.min, grassBounds.min);
            bounds.max = Vector3Int.Max(bounds.max, grassBounds.max);
        }
        
        if (tm_Forest != null)
        {
            var forestBounds = tm_Forest.cellBounds;
            bounds.min = Vector3Int.Min(bounds.min, forestBounds.min);
            bounds.max = Vector3Int.Max(bounds.max, forestBounds.max);
        }
        
        if (tm_ForestTree != null)
        {
            var forestTreeBounds = tm_ForestTree.cellBounds;
            bounds.min = Vector3Int.Min(bounds.min, forestTreeBounds.min);
            bounds.max = Vector3Int.Max(bounds.max, forestTreeBounds.max);
        }
        
        if (tm_Crop != null)
        {
            var cropBounds = tm_Crop.cellBounds;
            bounds.min = Vector3Int.Min(bounds.min, cropBounds.min);
            bounds.max = Vector3Int.Max(bounds.max, cropBounds.max);
        }
        
        if (tm_Soil != null)
        {
            var soilBounds = tm_Soil.cellBounds;
            bounds.min = Vector3Int.Min(bounds.min, soilBounds.min);
            bounds.max = Vector3Int.Max(bounds.max, soilBounds.max);
        }
        
        // Tạo tiles cho tất cả các vị trí trong bounds hợp nhất
        for (int x = bounds.min.x; x < bounds.max.x; x++)
            for (int y = bounds.min.y; y < bounds.max.y; y++)
                details.Add(new TilemapDetail(x, y, TilemapState.Grass));
        
        LoadDataManager.userInGame.mapInGame = new Map(details);
        Debug.Log($"[TileMapManager] Generated map với bounds: {bounds}, tổng số tiles: {details.Count}");
    }

    public void RenderMap(Map map)
    {
        for (int i = 0; i < map.GetLength(); i++)
            ApplyDetail(map.lstTilemapDetail[i]);
    }

    private void ApplyDetail(TilemapDetail d)
    {
        var cell = new Vector3Int(d.x, d.y, 0);

        switch (d.tilemapState)
        {
            case TilemapState.Soil:
                tm_Grass.SetTile(cell, null);
                tm_Soil.SetTile(cell, dugSoilRuleTile);
                tm_WetSoil.SetTile(cell, null);
                tm_Crop.SetTile(cell, null);
                break;

            case TilemapState.WetSoil:
                tm_Grass.SetTile(cell, null);
                tm_Soil.SetTile(cell, dugSoilRuleTile);
                tm_WetSoil.SetTile(cell, wetSoilRuleTile);
                tm_Crop.SetTile(cell, null);
                break;

            case TilemapState.Ground:
                tm_Grass.SetTile(cell, null);
                tm_Soil.SetTile(cell, null);
                tm_WetSoil.SetTile(cell, null);
                tm_Crop.SetTile(cell, null);
                break;

            case TilemapState.Grass:
                tm_Soil.SetTile(cell, null);
                tm_WetSoil.SetTile(cell, null);
                tm_Crop.SetTile(cell, null);
                // 🔁 QUAN TRỌNG: KHÔNG xóa tiles cỏ đã vẽ sẵn trong tm_Grass. 
                // Giữ nguyên tiles đã vẽ sẵn trong scene (không set null, không set tile mới)
                // Chỉ xóa các layer khác (Soil, WetSoil, Crop) để hiển thị cỏ
                break;

            case TilemapState.Planted:
                tm_Grass.SetTile(cell, null);
                tm_Soil.SetTile(cell, dugSoilRuleTile);
                tm_WetSoil.SetTile(cell, d.watered ? wetSoilRuleTile : null);

                var stages = GetStages(d.crop);
                if (stages != null && stages.Count > 0)
                {
                    int stage = Mathf.Clamp(d.growthStage, 0, stages.Count - 1);
                    tm_Crop.SetTile(cell, stages[stage]);
                }
                break;
        }
    }



    // ====== Helpers: GameTime & Anchor ======
    private double NowGameSeconds()
    {
        if (dayNight == null)
        {
            // Fallback an toàn nếu quên gán: 1s thật = 1s game
            return DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        }
        return dayNight.GetGameSecondsAbsolute();
    }

    /// <summary>
    /// Ghi mốc game-time vào plantedAt cho các ô KHÔNG trồng cây.
    /// Ta tận dụng plantedAt (long) làm "stateAnchorGameSec" khi ô không phải Planted.
    /// </summary>
    private void EnsureStateAnchor(TilemapDetail d)
    {
        if (d.tilemapState == TilemapState.Planted) return;
        if (d.plantedAt == 0)
            d.plantedAt = (long)Math.Floor(NowGameSeconds());
    }

    private void ResetStateAnchor(TilemapDetail d)
    {
        if (d.tilemapState == TilemapState.Planted) return;
        d.plantedAt = 0;
    }

    /// <summary>
    /// Đảm bảo tile tồn tại trong lstTilemapDetail, nếu chưa có thì thêm vào
    /// </summary>
    private TilemapDetail EnsureTileExists(int x, int y)
    {
        var list = LoadDataManager.userInGame.mapInGame.lstTilemapDetail;
        
        // Tìm tile hiện có
        for (int i = 0; i < list.Count; i++)
        {
            if (list[i].x == x && list[i].y == y)
                return list[i];
        }
        
        // Nếu không tìm thấy, tạo mới và thêm vào list
        var newDetail = new TilemapDetail(x, y, TilemapState.Grass);
        list.Add(newDetail);
        Debug.Log($"[TileMapManager] Đã tự động thêm tile ({x}, {y}) vào lstTilemapDetail");
        return newDetail;
    }

    // ====== State APIs + Save + Apply ======
    public void SetTerrainState(int x, int y, TilemapState state)
    {
        var d = EnsureTileExists(x, y);
        
        // Không cho chuyển Planted -> WetSoil trực tiếp
        if (d.tilemapState == TilemapState.Planted && state == TilemapState.WetSoil) return;

        d.tilemapState = state;

        // Ghi mốc game-time khi là đất trống (không có crop)
        if (d.tilemapState == TilemapState.WetSoil || d.tilemapState == TilemapState.Soil)
        {
            d.crop = CropType.None;
            d.growthStage = 0;
            d.watered = (state == TilemapState.WetSoil);
            d.plantedSeason = -1; // Reset mùa trồng
            EnsureStateAnchor(d); // mốc bắt đầu tính khô
        }
        else if (d.tilemapState == TilemapState.Grass || d.tilemapState == TilemapState.Ground)
        {
            d.crop = CropType.None;
            d.growthStage = 0;
            d.watered = false;
            d.plantedSeason = -1; // Reset mùa trồng
            ResetStateAnchor(d);
        }

        RequestAutoSave();
        ApplyDetail(d);
    }

    public bool SetWatered(int x, int y, bool value = true)
    {
        var d = EnsureTileExists(x, y);
        
        bool changed = false;

        if (d.tilemapState == TilemapState.Planted)
        {
            if (d.watered != value) { d.watered = value; changed = true; }
        }
        else if (d.tilemapState == TilemapState.Soil && value)
        {
            // Soil -> WetSoil và bắt đầu lại mốc khô
            d.tilemapState = TilemapState.WetSoil;
            d.watered = true;
            d.crop = CropType.None;
            d.growthStage = 0;
            d.plantedAt = (long)Math.Floor(NowGameSeconds()); // anchor
            changed = true;
        }

        if (changed)
        {
            RequestAutoSave();
            ApplyDetail(d);
        }
        return changed;
    }

    public void SetPlanted(int x, int y, CropType cropType)
    {
        var d = EnsureTileExists(x, y);
        
        bool wasWet = (d.tilemapState == TilemapState.WetSoil) || d.watered;

        d.tilemapState = TilemapState.Planted;
        d.crop = cropType;
        d.plantedAt = DateTimeOffset.UtcNow.ToUnixTimeSeconds(); // LƯU Ý: dùng Unix thật cho tăng trưởng cây
        d.growthStage = 0;
        d.watered = wasWet;

        // Lưu mùa khi trồng
        if (seasonManager != null)
            d.plantedSeason = (int)seasonManager.GetCurrentSeason();
        else
            d.plantedSeason = -1;

        RequestAutoSave();
        ApplyDetail(d);
    }

    public void SetHarvested(int x, int y, TilemapState terrainAfter = TilemapState.WetSoil)
    {
        var d = EnsureTileExists(x, y);
        
        d.tilemapState = terrainAfter;
        d.crop = CropType.None;
        d.plantedAt = (terrainAfter == TilemapState.WetSoil || terrainAfter == TilemapState.Soil)
                        ? (long)Math.Floor(NowGameSeconds())   // anchor cho chu kỳ khô
                        : 0;
        d.growthStage = 0;
        d.watered = (terrainAfter == TilemapState.WetSoil);
        d.plantedSeason = -1; // Reset mùa trồng

        RequestAutoSave();
        ApplyDetail(d);
    }

    public void SetGrowthStage(int x, int y, int stage)
    {
        var d = EnsureTileExists(x, y);
        
        d.growthStage = stage;
        RequestAutoSave();
        ApplyDetail(d);
    }

    public bool IsPlanted(Vector3Int cell)
    {
        foreach (var d in LoadDataManager.userInGame.mapInGame.lstTilemapDetail)
            if (d.x == cell.x && d.y == cell.y) return d.tilemapState == TilemapState.Planted;
        return false;
    }

    public bool IsWatered(Vector3Int cell)
    {
        foreach (var d in LoadDataManager.userInGame.mapInGame.lstTilemapDetail)
            if (d.x == cell.x && d.y == cell.y) return d.watered;
        return false;
    }

    public int GetGrowthStage(Vector3Int cell)
    {
        foreach (var d in LoadDataManager.userInGame.mapInGame.lstTilemapDetail)
            if (d.x == cell.x && d.y == cell.y) return d.growthStage;
        return 0;
    }

    public CropType GetCropType(Vector3Int cell)
    {
        foreach (var d in LoadDataManager.userInGame.mapInGame.lstTilemapDetail)
            if (d.x == cell.x && d.y == cell.y) return d.crop;
        return CropType.None;
    }

    private void RequestAutoSave(bool immediate = false)
    {
        if (!autoSaveEnabled) return;
        RequestSaveMap(immediate);
    }

    private void RequestSaveMap(bool immediate = false)
    {
        mapDirty = true;

        if (immediate || mapSaveDelaySeconds <= 0f)
        {
            CancelInvoke(nameof(FlushMapSave));
            FlushMapSave();
            return;
        }

        CancelInvoke(nameof(FlushMapSave));
        Invoke(nameof(FlushMapSave), mapSaveDelaySeconds);
    }

    private void FlushMapSave()
    {
        if (!mapDirty) return;
        mapDirty = false;
        SaveMapImmediate();
    }

    private void SaveMapImmediate()
    {
        var uid = LoadDataManager.firebaseUser.UserId;
        if (string.IsNullOrEmpty(uid))
        {
            Debug.LogWarning("[TileMapManager] Không thể lưu map vì thiếu userId.");
            return;
        }

        var mapJson = JsonConvert.SerializeObject(LoadDataManager.userInGame.mapInGame);
        databaseManager.WriteRawJson($"Users/{uid}/mapInGame", mapJson);
    }

    public void ForceSaveMapNow()
    {
        RequestSaveMap(true);
    }

    private IEnumerator TryLoadMapFromFirebase()
    {
        var uid = LoadDataManager.firebaseUser.UserId;
        var task = FirebaseDatabase.DefaultInstance.RootReference
            .Child("Users").Child(uid).Child("mapInGame")
            .GetValueAsync();

        yield return new WaitUntil(() => task.IsCompleted);

        if (task.Exception != null)
        {
            Debug.LogError("[TileMapManager] Read map failed: " + task.Exception);
            yield break;
        }

        var snap = task.Result;
        if (snap != null && snap.Exists)
        {
            var json = snap.GetRawJsonValue();
            try
            {
                var loaded = JsonConvert.DeserializeObject<Map>(json);
                if (loaded != null && loaded.lstTilemapDetail != null && loaded.lstTilemapDetail.Count > 0)
                {
                    LoadDataManager.userInGame.mapInGame = loaded;
                    Debug.Log("[TileMapManager] Map loaded: " + loaded.lstTilemapDetail.Count);
                }
            }
            catch (Exception e)
            {
                Debug.LogError("[TileMapManager] Parse map failed: " + e);
            }
        }
    }

    // ====== Soil Decay Loop (GAME TIME) ======
    private IEnumerator SoilDecayWatcher()
    {
        var wait = new WaitForSeconds(decayCheckIntervalRealSeconds);

        while (true)
        {
            yield return wait;

            if (WeatherManager.Instance != null && WeatherManager.Instance.IsRaining())
                continue;

            var map = LoadDataManager.userInGame?.mapInGame;
            if (map == null || map.lstTilemapDetail == null) continue;

            double nowGame = NowGameSeconds();
            bool anyChanged = false;

            for (int i = 0; i < map.lstTilemapDetail.Count; i++)
            {
                var d = map.lstTilemapDetail[i];

                // Chỉ xét các ô KHÔNG có crop
                if (d.tilemapState == TilemapState.WetSoil || d.tilemapState == TilemapState.Soil)
                {
                    // Nếu vô tình còn crop, bỏ qua
                    if (d.crop != CropType.None) continue;

                    // Mốc bắt đầu chu kỳ khô
                    if (d.plantedAt == 0) d.plantedAt = (long)Math.Floor(nowGame);

                    double elapsedGame = nowGame - d.plantedAt;

                    // Tổng thời gian ướt -> cỏ (Grass) là soilDurationGame
                    if (elapsedGame >= soilDurationGame)
                    {
                        d.tilemapState = TilemapState.Grass;
                        d.watered = false;
                        d.growthStage = 0;
                        d.crop = CropType.None;
                        d.plantedAt = 0; // kết thúc chu kỳ
                        ApplyDetail(d);
                        anyChanged = true;
                    }
                    // Nếu đã qua ngưỡng 2h game thì từ WetSoil -> Soil (nhưng vẫn giữ anchor để tính đủ 4h)
                    else if (d.tilemapState == TilemapState.WetSoil && elapsedGame >= wetSoilDurationGame)
                    {
                        d.tilemapState = TilemapState.Soil;
                        d.watered = false;
                        // KHÔNG reset plantedAt để tiếp tục đếm tới 4h tổng
                        ApplyDetail(d);
                        anyChanged = true;
                    }
                }
            }

            if (anyChanged) RequestAutoSave();
        }
    }

    // === Expose ===
    public List<TileBase> BeetrootStages => lstTb_Beetroot;
    public List<TileBase> CabbageStages => lstTb_Cabbage;
    public List<TileBase> TomatoStages => lstTb_Tomato;
    public List<TileBase> WatermelonStages => lstTb_Watermelon;
    public List<TileBase> StrawberryStages => lstTb_Strawberry;
    public List<TileBase> GrapesStages => lstTb_Grapes;
    public List<TileBase> PumpkinStages => lstTb_Pumpkin;

    public List<TileBase> GetStages(CropType crop)
    {
        switch (crop)
        {
            case CropType.Beetroot: return lstTb_Beetroot;
            case CropType.Cabbage: return lstTb_Cabbage;
            case CropType.Tomato: return lstTb_Tomato;
            case CropType.Watermelon: return lstTb_Watermelon;
            case CropType.Strawberry: return lstTb_Strawberry;
            case CropType.Grapes: return lstTb_Grapes;
            case CropType.Pumpkin: return lstTb_Pumpkin;
            case CropType.Grain: return lstTb_Grain;
            default: return null;
        }
    }

    public RuleTile DugSoilRuleTile => dugSoilRuleTile;
    public RuleTile WetSoilRuleTile => wetSoilRuleTile;

    public float WetSoilDurationGame => wetSoilDurationGame;
    public float SoilDurationGame => soilDurationGame;

    public bool IsGrassState(Vector3Int cell)
    {
        foreach (var d in LoadDataManager.userInGame.mapInGame.lstTilemapDetail)
            if (d.x == cell.x && d.y == cell.y) return d.tilemapState == TilemapState.Grass;
        return false;
    }

    public bool TryHoe(Vector3Int cell)
    {
        var d = EnsureTileExists(cell.x, cell.y);
        
        // Cho "cuốc" khi đang là Grass hoặc Ground và không có crop
        if ((d.tilemapState == TilemapState.Grass || d.tilemapState == TilemapState.Ground) &&
             d.crop == CropType.None)
        {
            SetTerrainState(cell.x, cell.y, TilemapState.Soil);
            return true;
        }
        return false;
    }

    // Gọi khi mưa bắt đầu: mọi Soil → WetSoil (đánh dấu watered), mọi Planted → watered = true
    public void WetAllByRain()
    {
        var map = LoadDataManager.userInGame?.mapInGame;
        if (map == null || map.lstTilemapDetail == null) return;

        bool anyChanged = false;
        double nowGame = NowGameSeconds();

        for (int i = 0; i < map.lstTilemapDetail.Count; i++)
        {
            var d = map.lstTilemapDetail[i];

            // Đất đã cuốc khô → làm ướt ngay và đặt mốc thời gian để sau mưa có thể khô dần
            if (d.tilemapState == TilemapState.Soil)
            {
                d.tilemapState = TilemapState.WetSoil;
                d.watered = true;
                d.crop = CropType.None;
                d.growthStage = 0;
                d.plantedAt = (long)Math.Floor(nowGame); // mốc để tính chu kỳ khô
                ApplyDetail(d);
                anyChanged = true;
            }
            // Ô đang trồng thì chỉ cần đánh dấu watered để tăng trưởng tiếp tục
            else if (d.tilemapState == TilemapState.Planted)
            {
                if (!d.watered)
                {
                    d.watered = true;
                    ApplyDetail(d);
                    anyChanged = true;
                }
            }
            // Grass/Ground/WetSoil: giữ nguyên
        }

        if (anyChanged) RequestAutoSave();
    }

    /// <summary>
    /// Kiểm tra crop có thể trồng vào mùa cụ thể không
    /// </summary>
    private bool IsCropAvailableInSeason(CropType cropType, Season season)
    {
        // Mapping crop với mùa có thể trồng (giống logic trong PlayerFarmController)
        switch (cropType)
        {
            case CropType.Beetroot:
                return season == Season.Spring || season == Season.Fall;
            
            case CropType.Cabbage:
                return season == Season.Spring || season == Season.Fall;
            
            case CropType.Tomato:
                return season == Season.Summer;
            
            case CropType.Watermelon:
                return season == Season.Summer;
            
            case CropType.Strawberry:
                return season == Season.Spring || season == Season.Summer;
            
            case CropType.Grapes:
                return season == Season.Summer || season == Season.Fall;
            
            case CropType.Pumpkin:
                return season == Season.Fall;
            
            case CropType.Grain:
                return season == Season.Spring || season == Season.Summer || season == Season.Fall; // Lúa trồng được 3 mùa
            
            default:
                return true; // Mặc định cho phép tất cả
        }
    }

    /// <summary>
    /// Khởi tạo mapping giữa tiles và index để swap theo mùa
    /// </summary>
    private void InitializeForestTileMapping()
    {
        if (tm_ForestTree == null) return;

        tileToIndexMap.Clear();

        // Lấy tất cả tiles từ SpringSummer (mùa mặc định)
        for (int i = 0; i < forestTiles_SpringSummer.Count; i++)
        {
            if (forestTiles_SpringSummer[i] != null)
            {
                tileToIndexMap[forestTiles_SpringSummer[i]] = i;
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
    /// Tìm index của mỗi tile trong SpringSummer list (list cơ sở) và lưu vào dictionary
    /// </summary>
    private void InitializeCellToTileIndexMapping()
    {
        if (tm_ForestTree == null) return;

        cellToTileIndexMap.Clear();

        BoundsInt bounds = tm_ForestTree.cellBounds;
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
                TileBase currentTile = tm_ForestTree.GetTile(cell);

                if (currentTile != null)
                {
                    // Tìm index của tile trong SpringSummer list (list cơ sở)
                    // Nếu không tìm thấy trong SpringSummer, thử tìm trong các list mùa khác
                    int tileIndex = -1;
                    
                    // Ưu tiên tìm trong SpringSummer trước
                    for (int i = 0; i < forestTiles_SpringSummer.Count; i++)
                    {
                        if (forestTiles_SpringSummer[i] != null)
                        {
                            if (forestTiles_SpringSummer[i] == currentTile || 
                                forestTiles_SpringSummer[i].name == currentTile.name)
                            {
                                tileIndex = i;
                                break;
                            }
                        }
                    }
                    
                    // Nếu không tìm thấy trong SpringSummer, tìm trong Fall hoặc Winter
                    // và map về index tương ứng trong SpringSummer (giả định cùng vị trí)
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
                            //Debug.LogWarning($"[TileMapManager] Không tìm thấy index cho tile: {currentTile.name} tại cell ({x}, {y}) khi khởi tạo mapping");
                        }
                    }
                }
            }
        }

        Debug.Log($"[TileMapManager] Đã khởi tạo mapping: {mappedCount} cells được map, {notFoundCount} cells không tìm thấy index");
    }

    /// <summary>
    /// Áp dụng tiles cây cho mùa cụ thể
    /// </summary>
    private void ApplyForestTilesForSeason(Season season)
    {
        if (tm_ForestTree == null)
        {
            Debug.LogWarning("[TileMapManager] tm_ForestTree is null!");
            return;
        }

        List<TileBase> targetTiles = GetForestTilesForSeason(season);
        if (targetTiles == null || targetTiles.Count == 0)
        {
            Debug.LogWarning($"[TileMapManager] Không có tiles cho mùa {season}. TargetTiles count: {(targetTiles?.Count ?? 0)}");
            return;
        }

        Debug.Log($"[TileMapManager] Bắt đầu đổi tiles cho mùa {season}. Số tiles target: {targetTiles.Count}");

        // Nếu mapping chưa được khởi tạo, khởi tạo ngay
        if (cellToTileIndexMap.Count == 0)
        {
            Debug.LogWarning("[TileMapManager] cellToTileIndexMap chưa được khởi tạo, đang khởi tạo...");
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
            TileBase currentTile = tm_ForestTree.GetTile(cell);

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
                            tm_ForestTree.SetTile(cell, targetTile);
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
                            Debug.LogWarning($"[TileMapManager] Tile tại index {tileIndex} trong targetTiles là null cho mùa {season}");
                        }
                    }
                }
                else
                {
                    notFoundCount++;
                    if (notFoundCount <= 3)
                    {
                        Debug.LogWarning($"[TileMapManager] Index {tileIndex} vượt quá phạm vi targetTiles (count: {targetTiles.Count})");
                    }
                }
            }
        }

        // Cũng duyệt qua bounds để tìm các cell mới có thể đã được thêm vào
        BoundsInt bounds = tm_ForestTree.cellBounds;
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
                    TileBase currentTile = tm_ForestTree.GetTile(cell);
                    if (currentTile != null)
                    {
                        int tileIndex = FindTileIndex(currentTile);
                        if (tileIndex >= 0)
                        {
                            cellToTileIndexMap[cell] = tileIndex;
                            // Áp dụng tile mới ngay
                            if (tileIndex < targetTiles.Count && targetTiles[tileIndex] != null)
                            {
                                tm_ForestTree.SetTile(cell, targetTiles[tileIndex]);
                                swappedCount++;
                            }
                        }
                    }
                }
            }
        }

        Debug.Log($"[TileMapManager] Đã đổi {swappedCount} tiles cây cho mùa {season}. Bỏ qua (đã đúng): {skippedCount}, Không tìm thấy: {notFoundCount}, Null tiles: {nullTileCount}");
    }

    /// <summary>
    /// Tìm index của một tile trong bất kỳ danh sách mùa nào
    /// Sử dụng nhiều cách so sánh để tăng độ chính xác
    /// </summary>
    private int FindTileIndex(TileBase tile)
    {
        if (tile == null) return -1;

        // Cách 1: So sánh reference trực tiếp (nhanh nhất)
        // Tìm trong SpringSummer trước (mùa mặc định)
        for (int i = 0; i < forestTiles_SpringSummer.Count; i++)
        {
            if (forestTiles_SpringSummer[i] != null)
            {
                // So sánh reference
                if (forestTiles_SpringSummer[i] == tile)
                    return i;
                // So sánh tên (fallback)
                if (forestTiles_SpringSummer[i].name == tile.name)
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
        if (tm_ForestTree == null) return;

        var bounds = tm_ForestTree.cellBounds;
        HashSet<TileBase> uniqueTiles = new HashSet<TileBase>();

        for (int x = bounds.min.x; x < bounds.max.x; x++)
        {
            for (int y = bounds.min.y; y < bounds.max.y; y++)
            {
                var cell = new Vector3Int(x, y, 0);
                TileBase tile = tm_ForestTree.GetTile(cell);
                if (tile != null)
                {
                    uniqueTiles.Add(tile);
                }
            }
        }

        Debug.Log($"[TileMapManager] Tìm thấy {uniqueTiles.Count} loại tiles khác nhau trong Forest_Tree:");
        foreach (var tile in uniqueTiles)
        {
            //Debug.Log($"  - {tile.name} (Type: {tile.GetType().Name})");
        }

        // So sánh với tiles trong SpringSummer list
        Debug.Log($"[TileMapManager] SpringSummer list có {forestTiles_SpringSummer.Count} tiles:");
        for (int i = 0; i < forestTiles_SpringSummer.Count; i++)
        {
            if (forestTiles_SpringSummer[i] != null)
            {
                bool foundInScene = uniqueTiles.Contains(forestTiles_SpringSummer[i]);
                Debug.Log($"  [{i}] {forestTiles_SpringSummer[i].name} - {(foundInScene ? "✓ CÓ trong scene" : "✗ KHÔNG có trong scene")}");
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
            case Season.Summer:
                // Xuân và Hạ dùng chung tiles
                return forestTiles_SpringSummer;
            
            case Season.Fall:
                // Thu có tiles riêng
                return forestTiles_Fall;
            
            case Season.Winter:
                // Đông: nếu có tiles riêng thì dùng, không thì dùng SpringSummer
                if (forestTiles_Winter != null && forestTiles_Winter.Count > 0)
                    return forestTiles_Winter;
                else
                    return forestTiles_SpringSummer; // Dùng chung với xuân/hạ
            
            default:
                return forestTiles_SpringSummer; // Mặc định
        }
    }

}
