using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Inventory_UI : MonoBehaviour {
    [SerializeField] private GameObject inventoryPanel;
    [SerializeField] private Player player;

    public List<Slot_UI> slots = new List<Slot_UI>();

    private void Awake()
    {
        // Auto-wiring: nếu chưa kéo tay, lấy tất cả Slot_UI con trong panel
        if (slots == null || slots.Count == 0)
        {
            slots = inventoryPanel.GetComponentsInChildren<Slot_UI>(true).ToList();
        }
        if (player == null) player = FindObjectOfType<Player>();
        
        // Đánh dấu tất cả slot thuộc player inventory
        foreach (var slot in slots)
        {
            if (slot != null)
            {
                slot.SetSlotType(Slot_UI.SlotType.Player);
                slot.SetReadOnly(false);
            }
        }
    }

    private void OnEnable()
    {
        if (player?.inventory != null)
            player.inventory.OnChanged += Refresh;
    }
    private void OnDisable()
    {
        if (player?.inventory != null)
            player.inventory.OnChanged -= Refresh;
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Tab))
            ToggleInventory();
    }

    public void ToggleInventory()
    {
        var show = !inventoryPanel.activeSelf;
        inventoryPanel.SetActive(show);
        if (show) Refresh();
    }

    private void Refresh()
    {
        if (player == null || player.inventory == null || slots == null) return;

        int n = Mathf.Min(slots.Count, player.inventory.slots.Count);

        // Vẽ n ô đầu theo dữ liệu
        for (int i = 0; i < n; i++)
        {
            var s = player.inventory.slots[i];
            if (!string.IsNullOrEmpty(s.itemName) && s.count > 0)
                slots[i].SetItem(s);
            else
                slots[i].SetEmpty();
        }
        // Clear các ô UI thừa
        for (int i = n; i < slots.Count; i++)
            slots[i].SetEmpty();
    }

    public void Remove(int slotID)
    {
        if (player == null || player.inventory == null) return;
        if (slotID < 0 || slotID >= player.inventory.slots.Count) return;

        var name = player.inventory.slots[slotID].itemName;
        if (string.IsNullOrEmpty(name)) return;

        Item itemToDrop = GameManager.instance.itemManager.GetItemByName(name);
        if (itemToDrop != null)
        {
            player.DropItem(itemToDrop);
            player.inventory.Remove(slotID);
            // OnChanged trong Inventory sẽ tự gọi Refresh();
        }
    }
}
