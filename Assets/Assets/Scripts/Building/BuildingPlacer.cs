using UnityEngine;
using UnityEngine.Tilemaps;

public class BuildingPlacer : MonoBehaviour {
    [Header("Refs")]
    public Grid grid;
    [Tooltip("Các Tilemap được phép xây (Ground, Grass, ...)")]
    public Tilemap[] buildableMaps;
    [Tooltip("Các Tilemap cấm xây (Water, Cliff, Buildings, ...)")]
    public Tilemap[] blockerMaps;

    public GridOverlay overlay;
    public Wallet playerWallet;
    public GameObject ghostPrefab;

    // state
    BuildingDefinition _def;
    Vector2Int _footprint;         // ★ bản sao kích thước, KHÔNG sửa ScriptableObject
    GameObject _ghost;
    bool _placing;
    Camera _cam;

    public void StartPlace(BuildingDefinition def)
    {
        if (def == null) { Debug.LogError("[Placer] def null"); return; }
        if (!grid || !ghostPrefab) { Debug.LogError("[Placer] Chưa gán Grid/ghostPrefab"); return; }
        if (playerWallet && !playerWallet.CanAfford(def.price)) { Toast("Không đủ vàng."); return; }

        _def = def;
        _footprint = def.sizeInCells;       // ★ giữ riêng kích thước
        _placing = true;
        _cam = Camera.main;

        _ghost = Instantiate(ghostPrefab);

        // ★ căn ghost theo grid (nếu ghost có BuildingVisualAnchor và đã gán visualRoot = Coop_Visual)
        var gh = _ghost.GetComponent<BuildingVisualAnchor>();
        if (gh) gh.Align(_footprint, grid.cellSize);

        SetGhostAlpha(0.75f);
    }

    void Update()
    {
        if (!_placing) return;
        if (_cam == null) _cam = Camera.main;
        if (_cam == null) { CancelPlace(); return; }

        var world = _cam.ScreenToWorldPoint(Input.mousePosition);
        world.z = 0;
        var origin = grid.WorldToCell(world);

        if (_ghost) _ghost.transform.position = grid.GetCellCenterWorld(origin);

        // ★ overlay theo footprint bản sao
        var area = new BoundsInt(origin, new Vector3Int(_footprint.x, _footprint.y, 1));
        bool valid = IsAreaValid(area);

        overlay?.ShowArea(area, valid);

        if (Input.GetMouseButtonDown(0) && valid) Place(origin);
        if (Input.GetMouseButtonDown(1) || Input.GetKeyDown(KeyCode.Escape)) CancelPlace();

        // ★ xoay footprint CHỈ ở bản sao + cập nhật ghost
        if (Input.GetKeyDown(KeyCode.R))
        {
            _footprint = new Vector2Int(_footprint.y, _footprint.x);
            var gh = _ghost ? _ghost.GetComponent<BuildingVisualAnchor>() : null;
            if (gh) gh.Align(_footprint, grid.cellSize);
        }
    }

    bool IsAreaValid(BoundsInt area)
    {
        foreach (var p in area.allPositionsWithin)
        {
            if (!HasAnyTile(buildableMaps, p)) return false;
            if (HasAnyTile(blockerMaps, p)) return false;
        }
        // ★ kiểm tra chồng công trình 1 lần
        if (BuildingMapService.I != null && !BuildingMapService.I.AreaFree(area)) return false;
        return true;
    }

    static bool HasAnyTile(Tilemap[] maps, Vector3Int p)
    {
        if (maps == null) return false;
        for (int i = 0; i < maps.Length; ++i)
            if (maps[i] && maps[i].HasTile(p)) return true;
        return false;
    }

    void Place(Vector3Int origin)
    {
        if (playerWallet && !playerWallet.Spend(_def.price))
        {
            Toast("Thiếu vàng vào thời điểm đặt.");
            return;
        }

        var pos = grid.GetCellCenterWorld(origin);
        var go = Instantiate(_def.prefab, pos, Quaternion.identity);

        // ★ căn prefab thật theo grid
        var anchor = go.GetComponent<BuildingVisualAnchor>();
        if (anchor) anchor.Align(_footprint, grid.cellSize);

        var inst = go.GetComponent<BuildingInstance>() ?? go.AddComponent<BuildingInstance>();
        inst.Init(_def, origin);

        if (BuildingMapService.I != null)
            BuildingMapService.I.MarkOccupied(_footprint, origin, true); // ★ dùng footprint

        Toast($"Đã xây {_def.displayName}!");
        CancelPlace();
    }

    void CancelPlace()
    {
        _placing = false;
        _def = null;
        if (_ghost) Destroy(_ghost);
        _ghost = null;
        overlay?.Clear();
    }

    void SetGhostAlpha(float a)
    {
        if (!_ghost) return;
        foreach (var r in _ghost.GetComponentsInChildren<SpriteRenderer>())
        { var c = r.color; c.a = a; r.color = c; }
    }

    void Toast(string msg) => Debug.Log($"[BuildingPlacer] {msg}");
}
