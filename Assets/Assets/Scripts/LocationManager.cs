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

        foreach (var l in locations)
        {
            bool shouldBeActive = l.id == id || HasExtra(l.id);
            l.root.SetActive(shouldBeActive);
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
