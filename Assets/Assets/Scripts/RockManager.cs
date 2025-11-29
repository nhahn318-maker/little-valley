using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

[System.Serializable]
public class RockMineTileMapping
{
    [Tooltip("Tile đá gốc (tile bình thường)")]
    public TileBase originalTile;
    [Tooltip("Animated tile khi đá bị đập")]
    public TileBase mineAnimatedTile;
    [Tooltip("Thời gian animation chạy (giây), sau đó quay về tile gốc")]
    public float animationDuration = 0.5f;
    [Tooltip("Số lần đập để phá đá")]
    public int hitsRequired = 3;
    [Tooltip("Item drop khi phá đá (optional)")]
    public ItemData dropItem;
    [Tooltip("Số lượng item drop")]
    public int dropAmount = 1;
}

public class RockManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Tilemap rockTilemap;
    [SerializeField] private ItemManager itemManager;
    [SerializeField] private Animator playerAnimator;
    
    [Header("Rock Settings")]
    [SerializeField, Tooltip("Duration của pickaxe animation (giây). Nếu = 0 sẽ tự động lấy từ Animator. Mặc định 0.75s (6 keyframes / 8 samples = 6/8 = 0.75s)")]
    private float pickaxeAnimationDuration = 0.75f;
    [Tooltip("Map từ tile gốc sang animated tile khi đập")]
    [SerializeField] private List<RockMineTileMapping> rockMineMappings = new List<RockMineTileMapping>();

    // Rock mining - lưu số lần đập và coroutine cho mỗi cell
    private Dictionary<Vector3Int, int> rockHitCounts = new Dictionary<Vector3Int, int>();
    private Dictionary<Vector3Int, Coroutine> activeRockAnimations = new Dictionary<Vector3Int, Coroutine>();

    private void Start()
    {
        // Tự động tìm references nếu chưa được gán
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
    }

    /// <summary>
    /// Xử lý khi player đập đá
    /// </summary>
    public void HandleRockMining(Vector3Int cell, TileBase currentTile)
    {
        if (rockTilemap == null) return;

        // Tìm mapping cho tile này
        RockMineTileMapping mapping = null;
        foreach (var m in rockMineMappings)
        {
            if (m.originalTile == currentTile ||
                (m.originalTile != null && m.originalTile.name == currentTile.name) ||
                m.mineAnimatedTile == currentTile ||
                (m.mineAnimatedTile != null && m.mineAnimatedTile.name == currentTile.name))
            {
                mapping = m;
                break;
            }
        }

        if (mapping == null)
        {
            Debug.Log($"[RockManager] Không tìm thấy mapping cho rock tile {currentTile.name}");
            return;
        }

        // Tăng số lần đập
        if (!rockHitCounts.ContainsKey(cell))
        {
            rockHitCounts[cell] = 0;
        }
        rockHitCounts[cell]++;

        int currentHits = rockHitCounts[cell];
        Debug.Log($"[RockManager] Đập đá tại {cell}: {currentHits}/{mapping.hitsRequired}");

        // Play animation tile (nếu có)
        if (mapping.mineAnimatedTile != null)
        {
            PlayRockMineAnimation(cell, mapping);
        }

        // Kiểm tra đã đập đủ số lần chưa
        if (currentHits >= mapping.hitsRequired)
        {
            DestroyRock(cell, mapping);
        }
    }

    private void PlayRockMineAnimation(Vector3Int cell, RockMineTileMapping mapping)
    {
        if (rockTilemap == null || mapping.mineAnimatedTile == null) return;

        // Cancel coroutine cũ nếu đang chạy (reset animation)
        if (activeRockAnimations.TryGetValue(cell, out Coroutine oldCoroutine))
        {
            if (oldCoroutine != null)
                StopCoroutine(oldCoroutine);
            activeRockAnimations.Remove(cell);
        }

        // Swap sang animated tile
        rockTilemap.SetTile(cell, mapping.mineAnimatedTile);
        // Không cần RefreshTile - Unity sẽ tự động refresh
        Debug.Log($"[RockManager] Swap rock tile -> {mapping.mineAnimatedTile.name} tại {cell}");

        // Lấy duration của pickaxe animation để đồng bộ
        float animationDuration = GetPickaxeAnimationDuration();

        // Sau khi animation xong, quay về tile gốc (nếu chưa bị phá)
        var newCoroutine = StartCoroutine(RevertRockTileAfterDelay(cell, mapping.originalTile, animationDuration));
        activeRockAnimations[cell] = newCoroutine;
    }

    private System.Collections.IEnumerator RevertRockTileAfterDelay(Vector3Int cell, TileBase originalTile, float delay)
    {
        yield return new WaitForSeconds(delay);

        // Chỉ revert nếu đá vẫn còn (chưa bị phá)
        if (rockTilemap != null && originalTile != null && rockHitCounts.ContainsKey(cell))
        {
            rockTilemap.SetTile(cell, originalTile);
            Debug.Log($"[RockManager] Revert rock tile về {originalTile.name} tại {cell}");
        }

        activeRockAnimations.Remove(cell);
    }

    private void DestroyRock(Vector3Int cell, RockMineTileMapping mapping)
    {
        Debug.Log($"[RockManager] Phá đá tại {cell}!");

        // Xóa tile đá
        rockTilemap.SetTile(cell, null);

        // Reset hit count
        rockHitCounts.Remove(cell);

        // Cancel animation coroutine nếu đang chạy
        if (activeRockAnimations.TryGetValue(cell, out Coroutine coroutine))
        {
            if (coroutine != null)
                StopCoroutine(coroutine);
            activeRockAnimations.Remove(cell);
        }

        // Spawn item trong scene để player nhặt
        if (mapping.dropItem != null)
        {
            if (itemManager == null)
            {
                Debug.LogWarning("[RockManager] Không tìm thấy ItemManager trong scene, không thể spawn item!");
                return;
            }

            // Lấy item prefab từ ItemManager
            Item itemPrefab = itemManager.GetItemByName(mapping.dropItem.itemName);
            if (itemPrefab == null)
            {
                Debug.LogWarning($"[RockManager] Không tìm thấy Item prefab cho '{mapping.dropItem.itemName}' trong ItemManager!");
                return;
            }

            // Kiểm tra item prefab có Collectable component không
            if (itemPrefab.GetComponent<Collectable>() == null)
            {
                Debug.LogWarning($"[RockManager] Item prefab '{mapping.dropItem.itemName}' không có Collectable component, player sẽ không nhặt được!");
            }

            // Lấy vị trí world của cell
            Vector3 cellWorldPos = rockTilemap.GetCellCenterWorld(cell);

            // Spawn từng item
            for (int i = 0; i < mapping.dropAmount; i++)
            {
                // Tạo offset ngẫu nhiên để item không spawn chồng lên nhau
                Vector3 spawnOffset = Random.insideUnitCircle * 0.2f;
                Vector3 spawnPosition = cellWorldPos + spawnOffset;

                // Instantiate item
                Item spawnedItem = Instantiate(itemPrefab, spawnPosition, Quaternion.identity);

                // Giảm kích thước item khi drop
                spawnedItem.transform.localScale = Vector3.one * 0.7f;

                // Thêm lực để item bay ra xung quanh
                if (spawnedItem.rb != null)
                {
                    Vector2 forceDirection = spawnOffset.normalized;
                    spawnedItem.rb.AddForce(forceDirection * 0.5f, ForceMode2D.Impulse);
                }

                Debug.Log($"[RockManager] Đã spawn {mapping.dropItem.itemName} tại {spawnPosition}");
            }
        }
    }

    /// <summary>
    /// Lấy duration của pickaxe animation để đồng bộ với rock tile animation
    /// </summary>
    private float GetPickaxeAnimationDuration()
    {
        // Nếu đã set manual duration thì dùng nó
        if (pickaxeAnimationDuration > 0f)
        {
            return pickaxeAnimationDuration;
        }

        // Nếu không, thử lấy từ Animator
        if (playerAnimator != null)
        {
            // Lấy clip "PickaxeBlend" hoặc clip có chứa "Pickaxe" từ Animator
            RuntimeAnimatorController ac = playerAnimator.runtimeAnimatorController;
            if (ac != null)
            {
                foreach (AnimationClip clip in ac.animationClips)
                {
                    if (clip != null && clip.name.Contains("Pickaxe"))
                    {
                        float duration = clip.length;
                        Debug.Log($"[RockManager] Tìm thấy pickaxe animation clip '{clip.name}' với duration {duration}s");
                        return duration;
                    }
                }
            }
        }

        // Fallback về giá trị mặc định
        Debug.LogWarning("[RockManager] Không tìm thấy pickaxe animation duration, dùng giá trị mặc định 0.75s");
        return 0.75f;
    }
}

