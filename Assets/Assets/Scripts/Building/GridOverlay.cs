// GridOverlay.cs
using UnityEngine;
using UnityEngine.Tilemaps;

public class GridOverlay : MonoBehaviour {
    [Header("Where to draw")]
    public Tilemap overlay;          // Kéo Tilemap: HomeMap/BuildOverlay

    [Header("Make 1 tile at runtime from this sprite")]
    public Sprite tileSprite;        // Kéo sprite vuông (Create → 2D → Sprites → Square)

    [Header("Colors")]
    public Color validColor = new(0f, 1f, 0f, 0.35f);
    public Color invalidColor = new(1f, 0f, 0f, 0.35f);

    Tile _runtimeTile;

    void Awake()
    {
        if (tileSprite != null)
        {
            _runtimeTile = ScriptableObject.CreateInstance<Tile>();
            _runtimeTile.sprite = tileSprite;
        }
    }

    // Gọi từ BuildingPlacer mỗi frame hover
    public void ShowArea(BoundsInt area, bool valid)
    {
        if (!overlay || _runtimeTile == null) return;

        overlay.ClearAllTiles();
        var c = valid ? validColor : invalidColor;

        foreach (var p in area.allPositionsWithin)
        {
            overlay.SetTile(p, _runtimeTile);
            overlay.SetTileFlags(p, TileFlags.None); // cho phép đổi màu theo ô
            overlay.SetColor(p, c);
        }
    }

    public void Clear()
    {
        if (overlay) overlay.ClearAllTiles();
    }
}
