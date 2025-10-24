// BuildingMapService.cs
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class BuildingMapService : MonoBehaviour {
    public static BuildingMapService I { get; private set; }
    public Grid grid;

    private HashSet<Vector3Int> _occupied = new();

    void Awake() { I = this; }

    void Start()
    {
        // Auto nạp occupied từ các công trình có sẵn trong scene
        foreach (var inst in FindObjectsOfType<BuildingInstance>())
            MarkOccupied(inst.def.sizeInCells, inst.originCell, true);
    }

    public bool AreaFree(BoundsInt area)
    {
        foreach (var p in area.allPositionsWithin)
            if (_occupied.Contains(p)) return false;
        return true;
    }

    public void MarkOccupied(Vector2Int size, Vector3Int origin, bool occupy)
    {
        for (int y = 0; y < size.y; y++)
            for (int x = 0; x < size.x; x++)
            {
                var p = new Vector3Int(origin.x + x, origin.y + y, 0);
                if (occupy) _occupied.Add(p); else _occupied.Remove(p);
            }
    }
}
