using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Thu thập tất cả CowSlot trong scene và cung cấp API kích hoạt.
/// </summary>
public class CowSpawner : MonoBehaviour
{
    private readonly Dictionary<string, CowSlot> slots = new Dictionary<string, CowSlot>();

    private void Awake()
    {
        slots.Clear();
        var found = GetComponentsInChildren<CowSlot>(true);
        foreach (var slot in found)
        {
            if (slot == null || string.IsNullOrEmpty(slot.SlotId)) continue;
            slots[slot.SlotId] = slot;
        }
    }

    public void ApplyUnlocked(IEnumerable<string> unlockedIds)
    {
        if (unlockedIds == null) return;

        var unlockedSet = new HashSet<string>(unlockedIds);
        Debug.Log($"[CowSpawner] ApplyUnlocked: {unlockedSet.Count} ids");
        foreach (var kvp in slots)
        {
            bool shouldUnlock = unlockedSet.Contains(kvp.Key);
            Debug.Log($"[CowSpawner]  - Slot '{kvp.Key}' => {(shouldUnlock ? "UNLOCK" : "LOCK")}");
            kvp.Value.SetUnlocked(shouldUnlock);
        }
    }

    public bool ActivateSlot(string slotId)
    {
        if (string.IsNullOrEmpty(slotId)) return false;
        if (!slots.TryGetValue(slotId, out var slot))
        {
            Debug.LogWarning($"[CowSpawner] ActivateSlot: slotId '{slotId}' not found in dictionary.");
            return false;
        }

        Debug.Log($"[CowSpawner] ActivateSlot: enabling slot '{slotId}'");
        slot.SetUnlocked(true);
        return true;
    }

    public IEnumerable<string> AllSlotIds => slots.Keys;
}

