using UnityEngine;

public class ChestInventoryUIController : MonoBehaviour
{
    public static ChestInventoryUIController Instance { get; private set; }

    [SerializeField] private ChestInventoryUI chestUI;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    public void Open(ChestInventory chest)
    {
        chestUI?.OpenChest(chest);
    }

    public void Close()
    {
        chestUI?.CloseChest();
    }
}

