using UnityEngine;

public class ChestInventory : MonoBehaviour
{
    [SerializeField] private int slotCount = 12;
    private Inventory inventory;

    public Inventory Inventory => inventory;

    private void Awake()
    {
        inventory = new Inventory(slotCount);
    }

    public void DebugAddItem(ItemData data)
    {
        inventory?.AddByData(data);
    }
}

