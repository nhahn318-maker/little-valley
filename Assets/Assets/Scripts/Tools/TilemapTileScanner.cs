using UnityEngine;
using UnityEngine.Tilemaps;
using System.Collections.Generic;

public class TilemapTileScanner : MonoBehaviour {
    void Start()
    {
        Tilemap[] tilemaps = FindObjectsOfType<Tilemap>();
        HashSet<TileBase> usedTiles = new HashSet<TileBase>();

        foreach (Tilemap tilemap in tilemaps)
        {
            BoundsInt bounds = tilemap.cellBounds;

            for (int x = bounds.xMin; x < bounds.xMax; x++)
            {
                for (int y = bounds.yMin; y < bounds.yMax; y++)
                {
                    Vector3Int pos = new Vector3Int(x, y, 0);
                    TileBase tile = tilemap.GetTile(pos);

                    if (tile != null)
                    {
                        usedTiles.Add(tile);
                    }
                }
            }
        }

        Debug.Log("Tiles Used in Scene:");
        foreach (TileBase tile in usedTiles)
        {
            Debug.Log(tile.name);
        }
    }
}
