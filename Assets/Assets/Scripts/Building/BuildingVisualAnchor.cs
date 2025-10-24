using UnityEngine;

public class BuildingVisualAnchor : MonoBehaviour {
    public Transform visualRoot; // kéo child 'Visual' vào

    // Gọi khi spawn (runtime) hoặc tạm gọi bằng ContextMenu để preview trong editor
    public void Align(Vector2Int size, Vector3 cellSize)
    {
        if (!visualRoot) return;

        float cx = cellSize.x, cy = cellSize.y;

        // Dịch visual vào giữa footprint
        visualRoot.localPosition = new Vector3(
            (size.x - 1) * cx * 0.5f,
            (size.y - 1) * cy * 0.5f,
            0f
        );

        // Cập nhật collider nếu có
        var box = GetComponent<BoxCollider2D>();
        if (box)
        {
            box.size = new Vector2(size.x * cx, size.y * cy);
            box.offset = new Vector2(
                size.x * cx * 0.5f - cx * 0.5f,
                size.y * cy * 0.5f - cy * 0.5f
            );
        }
    }

    // Cho phép preview nhanh trong Editor: Right-click component → Preview Align
    [ContextMenu("Preview Align (1x1 cell)")]
    void PreviewAlign()
    {
        Align(new Vector2Int(4, 3), Vector3.one); // đổi 4x3 theo prefab này để xem thử
    }
}
