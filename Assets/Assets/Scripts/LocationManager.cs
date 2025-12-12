using UnityEngine;

public class LocationManager : MonoBehaviour {
    [System.Serializable]
    public class Loc { public string id; public GameObject root; }

    public Loc[] locations;  // ví dụ: [("Outside", Map_Outside), ("Inside", Map_Inside)]
    public string currentId = "Outside";

    public void SetActive(string id, params string[] alsoKeepActiveIds)
    {
        bool HasExtra(string checkId)
        {
            if (alsoKeepActiveIds == null) return false;
            for (int i = 0; i < alsoKeepActiveIds.Length; i++)
                if (!string.IsNullOrEmpty(alsoKeepActiveIds[i]) && alsoKeepActiveIds[i] == checkId)
                    return true;
            return false;
        }

        // Debug: Kiểm tra location có tồn tại không
        bool foundTarget = false;
        foreach (var l in locations)
        {
            if (l.id == id)
            {
                foundTarget = true;
                break;
            }
        }
        
        if (!foundTarget)
        {
            // Thử fallback: Nếu location không tìm thấy, thử tìm location tương tự
            // Ví dụ: "CoopOutside" -> "Outside", "BarnOutside" -> "Outside"
            string fallbackId = null;
            if (id.Contains("Outside"))
            {
                fallbackId = "Outside";
            }
            else if (id.Contains("Inside") && !id.Contains("Coop") && !id.Contains("Barn"))
            {
                fallbackId = "Inside";
            }
            
            if (!string.IsNullOrEmpty(fallbackId))
            {
                // Kiểm tra xem fallback location có tồn tại không
                foreach (var l in locations)
                {
                    if (l.id == fallbackId)
                    {
                        Debug.LogWarning($"[LocationManager] Không tìm thấy location '{id}', đang dùng fallback location '{fallbackId}'");
                        id = fallbackId; // Thay đổi id để dùng fallback
                        foundTarget = true;
                        break;
                    }
                }
            }
            
            if (!foundTarget)
            {
                Debug.LogError($"[LocationManager] Không tìm thấy location '{id}' trong danh sách locations!\n" +
                    $"Danh sách locations hiện có: {string.Join(", ", System.Array.ConvertAll(locations, l => l.id))}\n" +
                    $"Vui lòng kiểm tra:\n" +
                    $"1. Location '{id}' đã được add vào LocationManager.locations chưa?\n" +
                    $"2. Location ID có đúng chính xác không? (phân biệt hoa thường)\n" +
                    $"3. Location root có được assign không?");
                return;
            }
        }

        Debug.Log($"[LocationManager] Bật location '{id}' (giữ nguyên các maps khác)");
        
        // Chỉ bật map đích, không tắt các maps khác
        foreach (var l in locations)
        {
            bool shouldBeActive = l.id == id || HasExtra(l.id);
            
            // Nếu location đã active, giữ nguyên (không tắt)
            // Chỉ bật location đích nếu chưa active
            if (shouldBeActive)
            {
                if (l.root == null)
                {
                    Debug.LogError($"[LocationManager] Location '{l.id}' có root = null!");
                    continue;
                }
                
                if (!l.root.activeSelf)
                {
                    l.root.SetActive(true);
                    Debug.Log($"[LocationManager] Bật location '{l.id}' - GameObject: {l.root.name}");
                }
                else
                {
                    Debug.Log($"[LocationManager] Location '{l.id}' đã active, giữ nguyên");
                }
            }
            // Không tắt các locations khác - giữ nguyên trạng thái hiện tại
        }
        currentId = id;
    }

    public Transform FindSpawn(string spawnName)
    {
        // Tìm Transform theo tên ở location đang bật (đặt một Empty làm spawn)
        var active = System.Array.Find(locations, l => l.id == currentId)?.root;
        return active ? active.transform.Find(spawnName) : null;
    }

    public GameObject GetRoot(string id)
    {
        foreach (var l in locations)
            if (l.id == id) return l.root;
        return null;
    }
}
