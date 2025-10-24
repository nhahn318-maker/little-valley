using System.Collections.Generic;
using UnityEngine;

public class Toolbar_UI : MonoBehaviour {
    [SerializeField] private Player player;                // KÉO VÀO
    [SerializeField] private List<Slot_UI> toolbarSlots;   // KÉO 9 Slot_UI theo thứ tự 1..9

    private int selectedIndex = -1;

    void OnEnable() { if (player?.inventory != null) player.inventory.OnChanged += Refresh; }
    void OnDisable() { if (player?.inventory != null) player.inventory.OnChanged -= Refresh; }

    void Start()
    {
        Refresh();      // đổ icon ngay khi vào
        SelectSlot(0);  // mặc định chọn ô 1
    }

    void Update() { Hotkeys(); }

    public void Refresh()
    {
        if (player?.inventory == null || toolbarSlots == null) return;

        var inv = player.inventory.slots;
        for (int i = 0; i < toolbarSlots.Count; i++)
        {
            if (i < inv.Count && !string.IsNullOrEmpty(inv[i].itemName) && inv[i].count > 0)
                toolbarSlots[i].SetItem(inv[i]);     // icon + số lượng giống inventory
            else
                toolbarSlots[i].SetEmpty();
        }
    }

    public void SelectSlot(int index)
    {
        if (toolbarSlots == null || toolbarSlots.Count == 0) return;
        index = Mathf.Clamp(index, 0, toolbarSlots.Count - 1);

        if (selectedIndex >= 0) toolbarSlots[selectedIndex].SetHighlight(false);
        selectedIndex = index;
        toolbarSlots[selectedIndex].SetHighlight(true);
    }

    void Hotkeys()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1)) SelectSlot(0);
        if (Input.GetKeyDown(KeyCode.Alpha2)) SelectSlot(1);
        if (Input.GetKeyDown(KeyCode.Alpha3)) SelectSlot(2);
        if (Input.GetKeyDown(KeyCode.Alpha4)) SelectSlot(3);
        if (Input.GetKeyDown(KeyCode.Alpha5)) SelectSlot(4);
        if (Input.GetKeyDown(KeyCode.Alpha6)) SelectSlot(5);
        if (Input.GetKeyDown(KeyCode.Alpha7)) SelectSlot(6);
        if (Input.GetKeyDown(KeyCode.Alpha8)) SelectSlot(7);
        if (Input.GetKeyDown(KeyCode.Alpha9)) SelectSlot(8);
    }

    // Tiện ích nếu bạn cần lấy item đang chọn cho hành động:
    public Inventory.Slot GetSelectedSlot()
    {
        if (player?.inventory == null) return null;
        if (selectedIndex < 0 || selectedIndex >= player.inventory.slots.Count) return null;
        return player.inventory.slots[selectedIndex];
    }

    public string GetSelectedItemName()
    {
        var s = GetSelectedSlot();
        return s != null ? s.itemName : "";
    }
}
