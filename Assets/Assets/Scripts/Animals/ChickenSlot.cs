using UnityEngine;

/// <summary>
/// Đại diện cho một vị trí gà đặt sẵn trong scene.
/// ChickenShop sẽ bật/tắt slot này khi người chơi mua.
/// </summary>
public class ChickenSlot : MonoBehaviour
{
    [SerializeField] private string slotId = "chicken_slot_01";
    [SerializeField] private ChickenAI chicken;
    [SerializeField] private bool unlockedByDefault;

    public string SlotId => slotId;
    public bool IsUnlocked { get; private set; }

    private void Awake()
    {
        if (!chicken) chicken = GetComponentInChildren<ChickenAI>(true);
        if (chicken == null)
        {
            //Debug.LogWarning($"[ChickenSlot] '{name}' could not find ChickenAI child. SlotId='{slotId}'");
        }
        else
        {
            //Debug.Log($"[ChickenSlot] Awake on '{name}' with slotId='{slotId}', unlockedByDefault={unlockedByDefault}. Chicken object='{chicken.gameObject.name}', activeSelf={chicken.gameObject.activeSelf}");
        }
        SetUnlocked(unlockedByDefault);
    }

    public void SetUnlocked(bool unlocked)
    {
        IsUnlocked = unlocked;
        if (chicken && chicken.gameObject.activeSelf != unlocked)
        {
            //Debug.Log($"[ChickenSlot] SetUnlocked({unlocked}) on slotId='{slotId}'. SetActive on '{chicken.gameObject.name}'");
            chicken.gameObject.SetActive(unlocked);
        }
    }
}

