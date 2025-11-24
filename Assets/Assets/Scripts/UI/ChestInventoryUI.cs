using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class ChestInventoryUI : MonoBehaviour
{
    [SerializeField] private GameObject panel;
    [SerializeField] private Button closeButton;
    [SerializeField] private List<Slot_UI> slotUIs = new List<Slot_UI>();

    private ChestInventory currentChest;
    private Inventory currentInventory;
    
    public Inventory CurrentInventory => currentInventory;

    private void Awake()
    {
        if (panel != null)
            panel.SetActive(false);

        if ((slotUIs == null || slotUIs.Count == 0) && panel != null)
            slotUIs = panel.GetComponentsInChildren<Slot_UI>(true).ToList();

        SetSlotsReadOnly(true);

        if (closeButton != null)
            closeButton.onClick.AddListener(CloseChest);
    }

    private void OnDestroy()
    {
        if (closeButton != null)
            closeButton.onClick.RemoveListener(CloseChest);
    }

    private void SetSlotsReadOnly(bool value)
    {
        if (slotUIs == null) return;
        foreach (var slot in slotUIs)
        {
            if (slot != null)
            {
                slot.SetReadOnly(value);
                // Đánh dấu slot thuộc chest và cho phép drop từ player
                slot.SetSlotType(Slot_UI.SlotType.Chest);
                slot.SetAllowDropFromOther(true);
            }
        }
    }

    public void OpenChest(ChestInventory chest)
    {
        if (chest == null) return;

        Unsubscribe();

        currentChest = chest;
        currentInventory = chest.Inventory;
        if (currentInventory != null)
            currentInventory.OnChanged += Refresh;

        if (panel != null)
            panel.SetActive(true);

        Refresh();
    }

    public void CloseChest()
    {
        Unsubscribe();
        currentChest = null;
        currentInventory = null;
        if (panel != null)
            panel.SetActive(false);
    }

    private void Unsubscribe()
    {
        if (currentInventory != null)
            currentInventory.OnChanged -= Refresh;
    }

    private void Refresh()
    {
        if (currentInventory == null || slotUIs == null) return;

        for (int i = 0; i < slotUIs.Count; i++)
        {
            if (i < currentInventory.slots.Count)
                slotUIs[i].SetItem(currentInventory.slots[i]);
            else
                slotUIs[i].SetEmpty();
        }
    }
}

