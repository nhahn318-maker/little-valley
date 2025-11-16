using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Lưu trạng thái slot gà đã mua bằng PlayerPrefs (tạm thời).
/// Có thể thay thế bằng hệ thống save hiện có sau này.
/// </summary>
public class ChickenUnlockStorage : MonoBehaviour
{
    private const string PlayerPrefsKey = "CHICKEN_UNLOCKED";
    private readonly HashSet<string> unlocked = new HashSet<string>();

    public IEnumerable<string> UnlockedIds => unlocked;

    private void Awake()
    {
        Load();
    }

    public bool IsUnlocked(string slotId) => unlocked.Contains(slotId);

    public void Unlock(string slotId)
    {
        if (string.IsNullOrEmpty(slotId)) return;
        if (unlocked.Add(slotId))
        {
            Save();
        }
    }

    private void Load()
    {
        unlocked.Clear();
        var raw = PlayerPrefs.GetString(PlayerPrefsKey, string.Empty);
        if (string.IsNullOrEmpty(raw)) return;
        var ids = raw.Split('|');
        foreach (var id in ids)
        {
            if (!string.IsNullOrEmpty(id))
                unlocked.Add(id);
        }
    }

    private void Save()
    {
        string raw = string.Join("|", unlocked);
        PlayerPrefs.SetString(PlayerPrefsKey, raw);
        PlayerPrefs.Save();
    }
}

