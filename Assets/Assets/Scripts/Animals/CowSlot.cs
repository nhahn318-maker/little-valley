using UnityEngine;

/// <summary>
/// Đại diện cho một vị trí bò đặt sẵn trong scene.
/// CowShop sẽ bật/tắt slot này khi người chơi mua.
/// </summary>
public class CowSlot : MonoBehaviour
{
    [SerializeField] private string slotId = "cow_slot_01";
    [SerializeField] private CowAI cow;
    [SerializeField] private bool unlockedByDefault;

    public string SlotId => slotId;
    public bool IsUnlocked { get; private set; }

    private void Awake()
    {
        if (!cow) cow = GetComponentInChildren<CowAI>(true);
        if (cow == null)
        {
           //Debug.LogWarning($"[CowSlot] '{name}' could not find CowAI child. SlotId='{slotId}'");
        }
        else
        {
            //Debug.Log($"[CowSlot] Awake on '{name}' with slotId='{slotId}', unlockedByDefault={unlockedByDefault}. Cow object='{cow.gameObject.name}', activeSelf={cow.gameObject.activeSelf}");
        }
        SetUnlocked(unlockedByDefault);
    }

    public void SetUnlocked(bool unlocked)
    {
        IsUnlocked = unlocked;
        if (cow && cow.gameObject.activeSelf != unlocked)
        {
            Debug.Log($"[CowSlot] SetUnlocked({unlocked}) on slotId='{slotId}'. SetActive on '{cow.gameObject.name}'");
            cow.gameObject.SetActive(unlocked);
        }
    }
}

