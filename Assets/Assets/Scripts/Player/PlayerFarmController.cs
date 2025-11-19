using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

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

    private Dictionary<string, ItemData> _itemByName;
    private readonly HashSet<Vector3Int> growing = new HashSet<Vector3Int>();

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
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.C)) HandleHoeAction();
        if (Input.GetKeyDown(KeyCode.V)) HandlePlantAction();
        if (Input.GetKeyDown(KeyCode.B)) HandleWaterAction();
        if (Input.GetKeyDown(KeyCode.M)) HandleHarvestAction();
    }

    // ====== Actions ======
    private void HandleHoeAction()
    {
        if (!IsHoeSelected()) { Debug.Log("Không phải cuốc"); return; }

        Vector3Int targetCell = GetTargetCell(tm_Soil);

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

        Vector2 dir = playerMovement.LastMoveDirection;
        if (dir == Vector2.zero) dir = Vector2.down;
        PlayHoeAnimation(dir);
    }

    private void HandlePlantAction()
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
            Debug.Log($"Không thể trồng {cropType} vào mùa {seasonName}. Hãy đợi mùa phù hợp.");
            return;
        }

        Vector3Int target = GetTargetCell(tm_Soil);

        // Cho phép trồng nếu ô đang là Soil (đã cuốc) và chưa có crop hiển thị
        var soil = tm_Soil.GetTile(target);
        var cropT = tm_Crop.GetTile(target);

        if (soil == tileMapManager.DugSoilRuleTile && cropT == null)
        {
            // phải có hạt
            if (!TryConsumeItem(seedName, 1))
            {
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
            StartGrowthIfNeeded(target);
        }
        else
        {
            Debug.Log("Không thể trồng cây - Kiểm tra điều kiện (phải là ô Soil trống).");
        }
    }

    private void HandleWaterAction()
    {
        if (!IsWateringCanSelected()) { Debug.Log("Không phải bình tưới"); return; }

        Vector3Int target = GetTargetCell(tm_Soil);
        var soil = tm_Soil.GetTile(target);
        var wet = tm_WetSoil.GetTile(target);

        if (soil == tileMapManager.DugSoilRuleTile && wet == null)
        {
            Vector2 dir = playerMovement.LastMoveDirection;
            if (dir == Vector2.zero) dir = Vector2.down;
            PlayWateringAnimation(dir);

            tm_WetSoil.SetTile(target, tileMapManager.WetSoilRuleTile);

            if (tileMapManager.IsPlanted(target))
            {
                tileMapManager.SetWatered(target.x, target.y, true);
                StartGrowthIfNeeded(target);
            }
            else
            {
                tileMapManager.SetWatered(target.x, target.y, true);
            }
        }
        else
        {
            Debug.Log($"Không thể tưới - Soil:{soil != null} Wet:{wet != null}");
        }
    }

    private void HandleHarvestAction()
    {
        Vector3Int target = GetTargetCell(tm_Ground);

        var crop = tileMapManager.GetCropType(target);
        var stages = tileMapManager.GetStages(crop);
        if (crop == CropType.None || stages == null || stages.Count == 0)
        {
            Debug.Log("Không có cây để thu hoạch.");
            return;
        }

        int curStage = tileMapManager.GetGrowthStage(target);
        int last = stages.Count - 1;

        if (curStage >= last)
        {
            tm_Crop.SetTile(target, null);
            tileMapManager.SetHarvested(target.x, target.y, TilemapState.WetSoil);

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

    // Map seed name -> CropType
    private bool TryGetSelectedSeedCropType(out CropType cropType, out string seedName)
    {
        cropType = CropType.None; seedName = null;
        var cur = GetSelectedItemData();
        if (cur == null) return false;

        if (cur.itemName == "Beetroot_Seeds") { cropType = CropType.Beetroot; seedName = cur.itemName; return true; }
        if (cur.itemName == "Cabbage_Seeds") { cropType = CropType.Cabbage; seedName = cur.itemName; return true; }
        if (cur.itemName == "Tomato_Seeds") { cropType = CropType.Tomato; seedName = cur.itemName; return true; }
        if (cur.itemName == "Watermelon_Seeds") { cropType = CropType.Watermelon; seedName = cur.itemName; return true; }
        if (cur.itemName == "Strawberry_Seeds") { cropType = CropType.Strawberry; seedName = cur.itemName; return true; }
        if (cur.itemName == "Grapes_Seeds") { cropType = CropType.Grapes; seedName = cur.itemName; return true; }
        if (cur.itemName == "Pumpkin_Seeds") { cropType = CropType.Pumpkin; seedName = cur.itemName; return true; }
        if (cur.itemName == "Grain_Seeds") { cropType = CropType.Grain; seedName = cur.itemName; return true; }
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
        var map = LoadDataManager.userInGame?.mapInGame;
        if (map == null || map.lstTilemapDetail == null) return TilemapState.Grass;

        for (int i = 0; i < map.lstTilemapDetail.Count; i++)
        {
            var d = map.lstTilemapDetail[i];
            if (d.x == cell.x && d.y == cell.y) return d.tilemapState;
        }
        return TilemapState.Grass; // mặc định
    }

    private bool IsTillableState(TilemapState state)
    {
        // Cho cuốc khi là cỏ hoặc nền đất thường (không planted)
        return state == TilemapState.Grass || state == TilemapState.Ground;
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
}
