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
    public Tilemap tm_Cliff; // NEW: cliff tilemap để đổi theo mùa (nếu có)
    public Tilemap tm_Water; // NEW: water tilemap để đổi nước theo mùa

    // Thêm vào phần đầu class TileMapManager
    [Header("Base tiles")]
    [SerializeField] private TileBase grassTile; // Kéo tile cỏ dùng ở tm_Grass vào đây
    
    [Header("Grass Tiles by Season")]
    [Tooltip("Danh sách grass tiles cho mùa Xuân (dùng làm cơ sở)")]
    [SerializeField] private List<TileBase> grassTiles_Spring = new List<TileBase>();
    
    [Tooltip("Danh sách grass tiles cho mùa Hạ (phải cùng số lượng và thứ tự với Spring)")]
    [SerializeField] private List<TileBase> grassTiles_Summer = new List<TileBase>();
    
    [Tooltip("Danh sách grass tiles cho mùa Thu (phải cùng số lượng và thứ tự với Spring)")]
    [SerializeField] private List<TileBase> grassTiles_Fall = new List<TileBase>();
    
    [Tooltip("Danh sách grass tiles cho mùa Đông (phải cùng số lượng và thứ tự với Spring)")]
    [SerializeField] private List<TileBase> grassTiles_Winter = new List<TileBase>();
    
    // Dictionary để map grass tile -> index trong Spring list
    private Dictionary<TileBase, int> grassTileToIndexMap = new Dictionary<TileBase, int>();

    [Header("Water Tiles by Season")]
    [Tooltip("Danh sách water tiles cho mùa Xuân (dùng làm cơ sở, có thể là Animated Tile)")]
    [SerializeField] private List<TileBase> waterTiles_Spring = new List<TileBase>();
    [Tooltip("Danh sách water tiles cho mùa Hạ (phải cùng số lượng và thứ tự với Spring)")]
    [SerializeField] private List<TileBase> waterTiles_Summer = new List<TileBase>();
    [Tooltip("Danh sách water tiles cho mùa Thu (phải cùng số lượng và thứ tự với Spring)")]
    [SerializeField] private List<TileBase> waterTiles_Fall = new List<TileBase>();
    [Tooltip("Danh sách water tiles cho mùa Đông (phải cùng số lượng và thứ tự với Spring, có thể là băng)")]
    [SerializeField] private List<TileBase> waterTiles_Winter = new List<TileBase>();

    private Dictionary<TileBase, int> waterTileToIndexMap = new Dictionary<TileBase, int>();

    [Header("Cliff Tiles by Season")]
    [Tooltip("Danh sách cliff tiles cho mùa Xuân (cơ sở, cùng số lượng/thứ tự ở các mùa khác)")]
    [SerializeField] private List<TileBase> cliffTiles_Spring = new List<TileBase>();
    [Tooltip("Danh sách cliff tiles cho mùa Hạ (phải cùng số lượng và thứ tự với Spring)")]
    [SerializeField] private List<TileBase> cliffTiles_Summer = new List<TileBase>();
    [Tooltip("Danh sách cliff tiles cho mùa Thu (phải cùng số lượng và thứ tự với Spring)")]
    [SerializeField] private List<TileBase> cliffTiles_Fall = new List<TileBase>();
    [Tooltip("Danh sách cliff tiles cho mùa Đông (phải cùng số lượng và thứ tự với Spring)")]
    [SerializeField] private List<TileBase> cliffTiles_Winter = new List<TileBase>();

    private Dictionary<TileBase, int> cliffTileToIndexMap = new Dictionary<TileBase, int>();
    
    [Header("Ground Tiles by Season")]
    [Tooltip("Danh sách ground tiles cho mùa Xuân (cơ sở, cùng số lượng/thứ tự ở các mùa khác)")]
    [SerializeField] private List<TileBase> groundTiles_Spring = new List<TileBase>();
    [Tooltip("Danh sách ground tiles cho mùa Hạ (phải cùng số lượng và thứ tự với Spring)")]
    [SerializeField] private List<TileBase> groundTiles_Summer = new List<TileBase>();
    [Tooltip("Danh sách ground tiles cho mùa Thu (phải cùng số lượng và thứ tự với Spring)")]
    [SerializeField] private List<TileBase> groundTiles_Fall = new List<TileBase>();
    [Tooltip("Danh sách ground tiles cho mùa Đông (phải cùng số lượng và thứ tự với Spring)")]
    [SerializeField] private List<TileBase> groundTiles_Winter = new List<TileBase>();

    private Dictionary<TileBase, int> groundTileToIndexMap = new Dictionary<TileBase, int>();

    [Header("Crop tiles (small -> big)")]
    [SerializeField] private List<TileBase> lstTb_Beetroot;
    [SerializeField] private List<TileBase> lstTb_Cabbage;
    [SerializeField] private List<TileBase> lstTb_Tomato;       // NEW
    [SerializeField] private List<TileBase> lstTb_Watermelon;   // NEW
    [SerializeField] private List<TileBase> lstTb_Strawberry;   // NEW
    [SerializeField] private List<TileBase> lstTb_Grapes;
    [SerializeField] private List<TileBase> lstTb_Pumpkin;
    [SerializeField] private List<TileBase> lstTb_Grain;       // Lúa - thức ăn cho gà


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
    private bool hasSubscribedToSeasonEvent = false; // Flag để tránh subscribe nhiều lần

    private void Awake()
    {
        // Subscribe vào event đổi mùa SỚM (trước khi Start() chạy)
        // Để đảm bảo không bỏ lỡ event khi đổi mùa ngay từ đầu game
        if (seasonManager == null)
        {
            seasonManager = FindObjectOfType<SeasonManager>();
        }

        if (seasonManager != null && !hasSubscribedToSeasonEvent)
        {
            seasonManager.OnSeasonChanged += OnSeasonChanged;
            hasSubscribedToSeasonEvent = true;
        }
    }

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

        // Tự động tìm SeasonManager nếu chưa được gán (fallback nếu Awake() chưa tìm thấy)
        if (seasonManager == null)
        {
            seasonManager = FindObjectOfType<SeasonManager>();
            if (seasonManager != null)
            {
                // Subscribe nếu chưa subscribe trong Awake()
                if (!hasSubscribedToSeasonEvent)
                {
                    seasonManager.OnSeasonChanged += OnSeasonChanged;
                    hasSubscribedToSeasonEvent = true;
                }
            }
        }

        // Khởi tạo và áp dụng grass tiles (chỉ khi đã có seasonManager và map đã load)
        if (seasonManager != null)
        {
            // Khởi tạo grass / water / cliff / ground tile mapping
            InitializeGrassTileMapping();
            InitializeWaterTileMapping();
            InitializeCliffTileMapping();
            InitializeGroundTileMapping();
            
            // Áp dụng grass / water / cliff / ground tiles cho mùa hiện tại
            if (tm_Grass != null || tm_Water != null || tm_Cliff != null || tm_Ground != null)
            {
                Season currentSeason = seasonManager.GetCurrentSeason();
                if (tm_Grass != null)
                    ApplyGrassTilesForSeason(currentSeason);
                if (tm_Water != null)
                    ApplyWaterTilesForSeason(currentSeason);
                if (tm_Cliff != null)
                    ApplyCliffTilesForSeason(currentSeason);
                if (tm_Ground != null)
                    ApplyGroundTilesForSeason(currentSeason);
            }
        }
        else
        {
            Debug.LogError("[TileMapManager] Start: SeasonManager là NULL! Không thể khởi tạo grass tiles!");
            Debug.LogError("[TileMapManager] Hãy kiểm tra Inspector và gán SeasonManager vào field 'seasonManager'!");
        }
    }

    private void OnDestroy()
    {
        // Unsubscribe khi destroy
        if (seasonManager != null)
            seasonManager.OnSeasonChanged -= OnSeasonChanged;
    }

    /// <summary>
    /// Xử lý khi đổi mùa: xóa các crop không phù hợp mùa mới và đổi grass tiles
    /// </summary>
    private void OnSeasonChanged(Season newSeason)
    {
        // 1) Đổi grass tiles theo mùa mới
        if (tm_Grass != null)
        {
            ApplyGrassTilesForSeason(newSeason);
        }
        
        // 1b) Đổi water tiles theo mùa mới
        if (tm_Water != null)
        {
            ApplyWaterTilesForSeason(newSeason);
        }

        // 1c) Đổi cliff tiles theo mùa mới
        if (tm_Cliff != null)
        {
            ApplyCliffTilesForSeason(newSeason);
        }
        
        // 1d) Đổi ground tiles theo mùa mới
        if (tm_Ground != null)
        {
            ApplyGroundTilesForSeason(newSeason);
        }
        
        // 2) Xóa các crop không phù hợp mùa mới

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
            }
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
    
    /// <summary>
    /// Khởi tạo mapping từ grass tile sang index trong Spring list
    /// </summary>
    private void InitializeGrassTileMapping()
    {
        grassTileToIndexMap.Clear();
        
        // Map tất cả grass tiles từ Spring (mùa cơ sở)
        for (int i = 0; i < grassTiles_Spring.Count; i++)
        {
            if (grassTiles_Spring[i] != null)
            {
                grassTileToIndexMap[grassTiles_Spring[i]] = i;
            }
        }
        
    }

    /// <summary>
    /// Khởi tạo mapping giữa cliff tiles và index của chúng
    /// </summary>
    private void InitializeCliffTileMapping()
    {
        cliffTileToIndexMap.Clear();

        for (int i = 0; i < cliffTiles_Spring.Count; i++)
        {
            if (cliffTiles_Spring[i] != null)
            {
                cliffTileToIndexMap[cliffTiles_Spring[i]] = i;
            }
        }

    }

    /// <summary>
    /// Khởi tạo mapping giữa ground tiles và index của chúng
    /// </summary>
    private void InitializeGroundTileMapping()
    {
        groundTileToIndexMap.Clear();

        for (int i = 0; i < groundTiles_Spring.Count; i++)
        {
            if (groundTiles_Spring[i] != null)
            {
                groundTileToIndexMap[groundTiles_Spring[i]] = i;
            }
        }

    }
    
    /// <summary>
    /// Khởi tạo mapping giữa water tiles và index của chúng
    /// </summary>
    private void InitializeWaterTileMapping()
    {
        waterTileToIndexMap.Clear();

        // Map tất cả water tiles từ Spring (mùa cơ sở)
        for (int i = 0; i < waterTiles_Spring.Count; i++)
        {
            if (waterTiles_Spring[i] != null)
            {
                waterTileToIndexMap[waterTiles_Spring[i]] = i;
            }
        }

    }
    
    /// <summary>
    /// Lấy danh sách grass tiles cho mùa cụ thể
    /// </summary>
    private List<TileBase> GetGrassTilesForSeason(Season season)
    {
        switch (season)
        {
            case Season.Spring:
                return grassTiles_Spring;
            case Season.Summer:
                return grassTiles_Summer;
            case Season.Fall:
                return grassTiles_Fall;
            case Season.Winter:
                return grassTiles_Winter;
            default:
                return grassTiles_Spring;
        }
    }

    private List<TileBase> GetWaterTilesForSeason(Season season)
    {
        switch (season)
        {
            case Season.Spring:
                return waterTiles_Spring;
            case Season.Summer:
                return waterTiles_Summer;
            case Season.Fall:
                return waterTiles_Fall;
            case Season.Winter:
                return waterTiles_Winter;
            default:
                return waterTiles_Spring;
        }
    }

    private List<TileBase> GetCliffTilesForSeason(Season season)
    {
        switch (season)
        {
            case Season.Spring:
                return cliffTiles_Spring;
            case Season.Summer:
                return cliffTiles_Summer;
            case Season.Fall:
                return cliffTiles_Fall;
            case Season.Winter:
                return cliffTiles_Winter;
            default:
                return cliffTiles_Spring;
        }
    }
    
    private List<TileBase> GetGroundTilesForSeason(Season season)
    {
        switch (season)
        {
            case Season.Spring:
                return groundTiles_Spring;
            case Season.Summer:
                return groundTiles_Summer;
            case Season.Fall:
                return groundTiles_Fall;
            case Season.Winter:
                return groundTiles_Winter;
            default:
                return groundTiles_Spring;
        }
    }
    
    /// <summary>
    /// Tìm index của grass tile trong Spring list
    /// </summary>
    private int FindGrassTileIndex(TileBase tile)
    {
        if (tile == null) return -1;
        
        // Tìm trong Spring list trước
        for (int i = 0; i < grassTiles_Spring.Count; i++)
        {
            if (grassTiles_Spring[i] != null)
            {
                if (grassTiles_Spring[i] == tile || 
                    (grassTiles_Spring[i].name == tile.name))
                {
                    return i;
                }
            }
        }
        
        // Nếu không tìm thấy trong Spring, tìm trong các mùa khác
        // (có thể tilemap đang dùng tile từ mùa khác)
        for (int i = 0; i < grassTiles_Summer.Count; i++)
        {
            if (grassTiles_Summer[i] != null && 
                (grassTiles_Summer[i] == tile || grassTiles_Summer[i].name == tile.name))
            {
                return i; // Giả định index giống nhau
            }
        }
        
        for (int i = 0; i < grassTiles_Fall.Count; i++)
        {
            if (grassTiles_Fall[i] != null && 
                (grassTiles_Fall[i] == tile || grassTiles_Fall[i].name == tile.name))
            {
                return i;
            }
        }
        
        for (int i = 0; i < grassTiles_Winter.Count; i++)
        {
            if (grassTiles_Winter[i] != null && 
                (grassTiles_Winter[i] == tile || grassTiles_Winter[i].name == tile.name))
            {
                return i;
            }
        }
        
        return -1;
    }

    /// <summary>
    /// Tìm index của water tile trong Spring list
    /// </summary>
    private int FindWaterTileIndex(TileBase tile)
    {
        if (tile == null) return -1;

        for (int i = 0; i < waterTiles_Spring.Count; i++)
        {
            if (waterTiles_Spring[i] != null)
            {
                if (waterTiles_Spring[i] == tile ||
                    waterTiles_Spring[i].name == tile.name)
                {
                    return i;
                }
            }
        }

        // Nếu không tìm thấy trong Spring, thử các mùa khác
        for (int i = 0; i < waterTiles_Summer.Count; i++)
        {
            if (waterTiles_Summer[i] != null &&
                (waterTiles_Summer[i] == tile || waterTiles_Summer[i].name == tile.name))
            {
                return i;
            }
        }
        for (int i = 0; i < waterTiles_Fall.Count; i++)
        {
            if (waterTiles_Fall[i] != null &&
                (waterTiles_Fall[i] == tile || waterTiles_Fall[i].name == tile.name))
            {
                return i;
            }
        }
        for (int i = 0; i < waterTiles_Winter.Count; i++)
        {
            if (waterTiles_Winter[i] != null &&
                (waterTiles_Winter[i] == tile || waterTiles_Winter[i].name == tile.name))
            {
                return i;
            }
        }

        return -1;
    }

    /// <summary>
    /// Tìm index của cliff tile trong Spring list (hoặc các mùa khác nếu không tìm thấy)
    /// </summary>
    private int FindCliffTileIndex(TileBase tile)
    {
        if (tile == null) return -1;

        // Thử tìm trong Spring list trước
        for (int i = 0; i < cliffTiles_Spring.Count; i++)
        {
            if (cliffTiles_Spring[i] != null)
            {
                if (cliffTiles_Spring[i] == tile ||
                    cliffTiles_Spring[i].name == tile.name)
                {
                    return i;
                }
            }
        }
        
        // Nếu không tìm thấy trong Spring, thử các mùa khác
        for (int i = 0; i < cliffTiles_Summer.Count; i++)
        {
            if (cliffTiles_Summer[i] != null &&
                (cliffTiles_Summer[i] == tile || cliffTiles_Summer[i].name == tile.name))
            {
                return i;
            }
        }
        for (int i = 0; i < cliffTiles_Fall.Count; i++)
        {
            if (cliffTiles_Fall[i] != null &&
                (cliffTiles_Fall[i] == tile || cliffTiles_Fall[i].name == tile.name))
            {
                return i;
            }
        }
        for (int i = 0; i < cliffTiles_Winter.Count; i++)
        {
            if (cliffTiles_Winter[i] != null &&
                (cliffTiles_Winter[i] == tile || cliffTiles_Winter[i].name == tile.name))
            {
                return i;
            }
        }
        
        return -1;
    }
    
    /// <summary>
    /// Tìm index của ground tile trong Spring list
    /// </summary>
    private int FindGroundTileIndex(TileBase tile)
    {
        if (tile == null) return -1;

        for (int i = 0; i < groundTiles_Spring.Count; i++)
        {
            if (groundTiles_Spring[i] != null)
            {
                if (groundTiles_Spring[i] == tile ||
                    groundTiles_Spring[i].name == tile.name)
                {
                    return i;
                }
            }
        }
        
        // Nếu không tìm thấy trong Spring, thử các mùa khác
        for (int i = 0; i < groundTiles_Summer.Count; i++)
        {
            if (groundTiles_Summer[i] != null &&
                (groundTiles_Summer[i] == tile || groundTiles_Summer[i].name == tile.name))
            {
                return i;
            }
        }
        for (int i = 0; i < groundTiles_Fall.Count; i++)
        {
            if (groundTiles_Fall[i] != null &&
                (groundTiles_Fall[i] == tile || groundTiles_Fall[i].name == tile.name))
            {
                return i;
            }
        }
        for (int i = 0; i < groundTiles_Winter.Count; i++)
        {
            if (groundTiles_Winter[i] != null &&
                (groundTiles_Winter[i] == tile || groundTiles_Winter[i].name == tile.name))
            {
                return i;
            }
        }
        
        return -1;
    }
    
    /// <summary>
    /// Áp dụng grass tiles cho mùa cụ thể
    /// </summary>
    private void ApplyGrassTilesForSeason(Season season)
    {
        if (tm_Grass == null)
        {
            Debug.LogWarning("[TileMapManager] tm_Grass is null! Không thể đổi grass tiles.");
            return;
        }
        
        List<TileBase> targetTiles = GetGrassTilesForSeason(season);
        if (targetTiles == null || targetTiles.Count == 0)
        {
            Debug.LogWarning($"[TileMapManager] Không có grass tiles cho mùa {season}. Dùng Spring tiles.");
            targetTiles = grassTiles_Spring;
        }
        
        if (targetTiles.Count == 0)
        {
            Debug.LogWarning("[TileMapManager] Không có grass tiles nào được gán! Bỏ qua đổi màu grass.");
            Debug.LogWarning("[TileMapManager] Hãy kiểm tra Inspector và gán tiles vào các list: grassTiles_Spring, grassTiles_Summer, etc.");
            return;
        }
        
        // Kiểm tra xem target tiles có null không
        int nullTargetCount = 0;
        for (int i = 0; i < targetTiles.Count; i++)
        {
            if (targetTiles[i] == null)
            {
                nullTargetCount++;
                Debug.LogWarning($"[TileMapManager] Target tile tại index {i} cho mùa {season} là NULL!");
            }
        }
        
        
        int swappedCount = 0;
        int notFoundCount = 0;
        int nullTileCount = 0;
        int alreadyCorrectCount = 0;
        
        // Duyệt qua tất cả cells trong tm_Grass
        BoundsInt bounds = tm_Grass.cellBounds;
        bounds.min -= new Vector3Int(1, 1, 0);
        bounds.max += new Vector3Int(1, 1, 0);
        
        for (int x = bounds.min.x; x < bounds.max.x; x++)
        {
            for (int y = bounds.min.y; y < bounds.max.y; y++)
            {
                var cell = new Vector3Int(x, y, 0);
                TileBase currentTile = tm_Grass.GetTile(cell);
                
                // Chỉ xử lý nếu cell có tile
                if (currentTile != null)
                {
                    int tileIndex = FindGrassTileIndex(currentTile);
                    
                    if (tileIndex >= 0 && tileIndex < targetTiles.Count)
                    {
                        TileBase targetTile = targetTiles[tileIndex];
                        if (targetTile != null)
                        {
                            // Chỉ swap nếu tile khác nhau
                            if (currentTile != targetTile)
                            {
                                tm_Grass.SetTile(cell, targetTile);
                                swappedCount++;
                            }
                            else
                            {
                                alreadyCorrectCount++;
                            }
                        }
                        else
                        {
                            nullTileCount++;
                            if (nullTileCount <= 3) // Log first 3 only
                            {
                                Debug.LogWarning($"[TileMapManager] Target tile tại index {tileIndex} là NULL! Current tile: {currentTile.name}");
                            }
                        }
                    }
                    else
                    {
                        notFoundCount++;
                        if (notFoundCount <= 5) // Log first 5 để debug
                        {
                            Debug.LogWarning($"[TileMapManager] Không tìm thấy index cho tile '{currentTile.name}' (tại cell {cell}). TileIndex: {tileIndex}, TargetCount: {targetTiles.Count}");
                            Debug.LogWarning($"[TileMapManager] Tile này KHÔNG có trong grassTiles_Spring list! Hãy kiểm tra:");
                            Debug.LogWarning($"[TileMapManager] 1. Tiles trong tilemap có giống với 'Tileset Grass Spring_55' không?");
                            Debug.LogWarning($"[TileMapManager] 2. Hoặc thêm tile này vào grassTiles_Spring list (index 0)");
                        }
                    }
                }
            }
        }
        

        // Force refresh để Animated Tile cập nhật ngay sau khi swap
        tm_Grass.RefreshAllTiles();
    }

    /// <summary>
    /// Áp dụng water tiles cho mùa cụ thể (hỗ trợ Animated Tile)
    /// </summary>
    private void ApplyWaterTilesForSeason(Season season)
    {
        if (tm_Water == null)
        {
            Debug.LogWarning("[TileMapManager] tm_Water is null! Không thể đổi water tiles.");
            return;
        }

        List<TileBase> targetTiles = GetWaterTilesForSeason(season);
        if (targetTiles == null || targetTiles.Count == 0)
        {
            Debug.LogWarning($"[TileMapManager] Không có water tiles cho mùa {season}. Dùng Spring tiles.");
            targetTiles = waterTiles_Spring;
        }

        if (targetTiles.Count == 0)
        {
            Debug.LogWarning("[TileMapManager] Không có water tiles nào được gán! Bỏ qua đổi nước.");
            return;
        }

        int nullTargetCount = 0;
        for (int i = 0; i < targetTiles.Count; i++)
        {
            if (targetTiles[i] == null)
            {
                nullTargetCount++;
                Debug.LogWarning($"[TileMapManager] Water target tile tại index {i} cho mùa {season} là NULL!");
            }
        }


        int swappedCount = 0;
        int notFoundCount = 0;
        int nullTileCount = 0;
        int alreadyCorrectCount = 0;

        BoundsInt bounds = tm_Water.cellBounds;
        for (int x = bounds.min.x; x < bounds.max.x; x++)
        {
            for (int y = bounds.min.y; y < bounds.max.y; y++)
            {
                var cell = new Vector3Int(x, y, 0);
                TileBase currentTile = tm_Water.GetTile(cell);

                if (currentTile != null)
                {
                    int tileIndex = FindWaterTileIndex(currentTile);

                    if (tileIndex >= 0 && tileIndex < targetTiles.Count)
                    {
                        TileBase targetTile = targetTiles[tileIndex];
                        if (targetTile != null)
                        {
                            if (currentTile != targetTile)
                            {
                                tm_Water.SetTile(cell, targetTile);
                                swappedCount++;
                            }
                            else
                            {
                                alreadyCorrectCount++;
                            }
                        }
                        else
                        {
                            nullTileCount++;
                            if (nullTileCount <= 3)
                            {
                                Debug.LogWarning($"[TileMapManager] Water target tile tại index {tileIndex} là NULL! Current tile: {currentTile.name}");
                            }
                        }
                    }
                    else
                    {
                        notFoundCount++;
                        if (notFoundCount <= 3)
                        {
                            Debug.LogWarning($"[TileMapManager] Không tìm thấy index cho water tile '{currentTile.name}' (cell {cell}). TargetCount: {targetTiles.Count}");
                        }
                    }
                }
            }
        }

        tm_Water.RefreshAllTiles();
    }

    /// <summary>
    /// Áp dụng cliff tiles cho mùa cụ thể
    /// </summary>
    private void ApplyCliffTilesForSeason(Season season)
    {
        if (tm_Cliff == null)
        {
            Debug.LogWarning("[TileMapManager] tm_Cliff is null! Không thể đổi cliff tiles.");
            return;
        }

        List<TileBase> targetTiles = GetCliffTilesForSeason(season);
        if (targetTiles == null || targetTiles.Count == 0)
        {
            Debug.LogWarning($"[TileMapManager] Không có cliff tiles cho mùa {season}. Dùng Spring tiles.");
            targetTiles = cliffTiles_Spring;
        }

        if (targetTiles.Count == 0)
        {
            Debug.LogWarning("[TileMapManager] Không có cliff tiles nào được gán! Bỏ qua đổi cliff.");
            return;
        }

        int nullTargetCount = 0;
        for (int i = 0; i < targetTiles.Count; i++)
        {
            if (targetTiles[i] == null)
            {
                nullTargetCount++;
                Debug.LogWarning($"[TileMapManager] Cliff target tile tại index {i} cho mùa {season} là NULL!");
            }
        }


        int swappedCount = 0;
        int notFoundCount = 0;
        int nullTileCount = 0;
        int alreadyCorrectCount = 0;

        BoundsInt bounds = tm_Cliff.cellBounds;
        for (int x = bounds.min.x; x < bounds.max.x; x++)
        {
            for (int y = bounds.min.y; y < bounds.max.y; y++)
            {
                var cell = new Vector3Int(x, y, 0);
                TileBase currentTile = tm_Cliff.GetTile(cell);

                if (currentTile != null)
                {
                    // Thử dùng dictionary mapping trước (nhanh hơn)
                    int tileIndex = -1;
                    if (cliffTileToIndexMap.ContainsKey(currentTile))
                    {
                        tileIndex = cliffTileToIndexMap[currentTile];
                    }
                    else
                    {
                        // Nếu không tìm thấy trong dictionary, thử tìm bằng name
                        tileIndex = FindCliffTileIndex(currentTile);
                        
                        // Nếu tìm thấy, thêm vào dictionary để lần sau nhanh hơn
                        if (tileIndex >= 0)
                        {
                            cliffTileToIndexMap[currentTile] = tileIndex;
                        }
                    }

                    if (tileIndex >= 0 && tileIndex < targetTiles.Count)
                    {
                        TileBase targetTile = targetTiles[tileIndex];
                        if (targetTile != null)
                        {
                            if (currentTile != targetTile)
                            {
                                tm_Cliff.SetTile(cell, targetTile);
                                swappedCount++;
                            }
                            else
                            {
                                alreadyCorrectCount++;
                            }
                        }
                        else
                        {
                            nullTileCount++;
                            if (nullTileCount <= 3)
                            {
                                Debug.LogWarning($"[TileMapManager] Cliff target tile tại index {tileIndex} là NULL! Current tile: {currentTile.name}");
                            }
                        }
                    }
                    else
                    {
                        notFoundCount++;
                        if (notFoundCount <= 5) // Log first 5 để debug
                        {
                            Debug.LogWarning($"[TileMapManager] Không tìm thấy index cho cliff tile '{currentTile.name}' (tại cell {cell}). TileIndex: {tileIndex}, TargetCount: {targetTiles.Count}");
                            Debug.LogWarning($"[TileMapManager] Tile này KHÔNG có trong cliffTiles_Spring list! Hãy kiểm tra:");
                            Debug.LogWarning($"[TileMapManager] 1. Tiles trong cliff tilemap có giống với tiles trong cliffTiles_Spring không?");
                            Debug.LogWarning($"[TileMapManager] 2. Hoặc thêm tile này vào cliffTiles_Spring list");
                        }
                    }
                }
            }
        }

        // Force refresh để Animated Tile cập nhật ngay sau khi swap
        if (tm_Cliff != null)
        {
            tm_Cliff.RefreshAllTiles();
        }
        
        if (swappedCount == 0 && notFoundCount > 0)
        {
            Debug.LogError($"[TileMapManager] KHÔNG ĐỔI ĐƯỢC CLIFF TILE NÀO! Có thể tiles trong tilemap không khớp với tiles trong list. Hãy kiểm tra:");
            Debug.LogError("[TileMapManager] 1. Tiles trong cliff tilemap có giống với tiles trong cliffTiles_Spring không?");
            Debug.LogError("[TileMapManager] 2. Tất cả các list (Spring, Summer, Fall, Winter) đã được gán đầy đủ chưa?");
            Debug.LogError("[TileMapManager] 3. Số lượng tiles trong mỗi list có giống nhau không?");
        }
    }
    
    /// <summary>
    /// Áp dụng ground tiles cho mùa cụ thể
    /// </summary>
    private void ApplyGroundTilesForSeason(Season season)
    {
        if (tm_Ground == null)
        {
            Debug.LogWarning("[TileMapManager] tm_Ground is null! Không thể đổi ground tiles.");
            return;
        }

        List<TileBase> targetTiles = GetGroundTilesForSeason(season);
        if (targetTiles == null || targetTiles.Count == 0)
        {
            Debug.LogWarning($"[TileMapManager] Không có ground tiles cho mùa {season}. Dùng Spring tiles.");
            targetTiles = groundTiles_Spring;
        }

        if (targetTiles.Count == 0)
        {
            Debug.LogWarning("[TileMapManager] Không có ground tiles nào được gán! Bỏ qua đổi ground.");
            return;
        }

        int nullTargetCount = 0;
        for (int i = 0; i < targetTiles.Count; i++)
        {
            if (targetTiles[i] == null)
            {
                nullTargetCount++;
                Debug.LogWarning($"[TileMapManager] Ground target tile tại index {i} cho mùa {season} là NULL!");
            }
        }


        int swappedCount = 0;
        int notFoundCount = 0;
        int nullTileCount = 0;
        int alreadyCorrectCount = 0;

        BoundsInt bounds = tm_Ground.cellBounds;
        for (int x = bounds.min.x; x < bounds.max.x; x++)
        {
            for (int y = bounds.min.y; y < bounds.max.y; y++)
            {
                var cell = new Vector3Int(x, y, 0);
                TileBase currentTile = tm_Ground.GetTile(cell);

                if (currentTile != null)
                {
                    int tileIndex = FindGroundTileIndex(currentTile);

                    if (tileIndex >= 0 && tileIndex < targetTiles.Count)
                    {
                        TileBase targetTile = targetTiles[tileIndex];
                        if (targetTile != null)
                        {
                            if (currentTile != targetTile)
                            {
                                tm_Ground.SetTile(cell, targetTile);
                                swappedCount++;
                            }
                            else
                            {
                                alreadyCorrectCount++;
                            }
                        }
                        else
                        {
                            nullTileCount++;
                            if (nullTileCount <= 3)
                            {
                                Debug.LogWarning($"[TileMapManager] Ground target tile tại index {tileIndex} là NULL! Current tile: {currentTile.name}");
                            }
                        }
                    }
                    else
                    {
                        notFoundCount++;
                        if (notFoundCount <= 5) // Log first 5 để debug
                        {
                            Debug.LogWarning($"[TileMapManager] Không tìm thấy index cho ground tile '{currentTile.name}' (tại cell {cell}). TileIndex: {tileIndex}, TargetCount: {targetTiles.Count}");
                            Debug.LogWarning($"[TileMapManager] Tile này KHÔNG có trong groundTiles_Spring list! Hãy kiểm tra:");
                            Debug.LogWarning($"[TileMapManager] 1. Tiles trong ground tilemap có giống với tiles trong groundTiles_Spring không?");
                            Debug.LogWarning($"[TileMapManager] 2. Hoặc thêm tile này vào groundTiles_Spring list");
                        }
                    }
                }
            }
        }

        // Force refresh để Animated Tile cập nhật ngay sau khi swap
        if (tm_Ground != null)
        {
            tm_Ground.RefreshAllTiles();
        }
        
        if (swappedCount == 0 && notFoundCount > 0)
        {
            Debug.LogError($"[TileMapManager] KHÔNG ĐỔI ĐƯỢC GROUND TILE NÀO! Có thể tiles trong tilemap không khớp với tiles trong list. Hãy kiểm tra:");
            Debug.LogError("[TileMapManager] 1. Tiles trong ground tilemap có giống với tiles trong groundTiles_Spring không?");
            Debug.LogError("[TileMapManager] 2. Tất cả các list (Spring, Summer, Fall, Winter) đã được gán đầy đủ chưa?");
            Debug.LogError("[TileMapManager] 3. Số lượng tiles trong mỗi list có giống nhau không?");
        }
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


}
