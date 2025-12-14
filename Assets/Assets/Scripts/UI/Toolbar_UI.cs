using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Toolbar_UI : MonoBehaviour {
    [SerializeField] private Player player;                // KÉO VÀO
    [SerializeField] private List<Slot_UI> toolbarSlots;   // KÉO 9 Slot_UI theo thứ tự 1..9

    private int selectedIndex = -1;
    
    // Public để Slot_UI có thể truy cập
    public List<Slot_UI> ToolbarSlots => toolbarSlots;

    void OnEnable() { if (player?.inventory != null) player.inventory.OnChanged += Refresh; }
    void OnDisable() { if (player?.inventory != null) player.inventory.OnChanged -= Refresh; }

    void Start()
    {
        Refresh();      // đổ icon ngay khi vào
        SelectSlot(0);  // mặc định chọn ô 1
        
        // Setup Button cho mỗi slot để xử lý click
        SetupSlotButtons();
    }
    
    void SetupSlotButtons()
    {
        Debug.Log($"[Toolbar_UI] SetupSlotButtons() được gọi. toolbarSlots: {(toolbarSlots != null ? toolbarSlots.Count.ToString() : "null")}");
        
        if (toolbarSlots == null)
        {
            Debug.LogWarning("[Toolbar_UI] toolbarSlots là null! Hãy kéo các slot vào Inspector.");
            return;
        }
        
        if (toolbarSlots.Count == 0)
        {
            Debug.LogWarning("[Toolbar_UI] toolbarSlots.Count = 0! Hãy thêm các slot vào list trong Inspector.");
            return;
        }
        
        for (int i = 0; i < toolbarSlots.Count; i++)
        {
            if (toolbarSlots[i] != null)
            {
                // Thêm Button component nếu chưa có
                var button = toolbarSlots[i].GetComponent<Button>();
                if (button == null)
                {
                    button = toolbarSlots[i].gameObject.AddComponent<Button>();
                    Debug.Log($"[Toolbar_UI] Đã thêm Button component vào slot {i} ({toolbarSlots[i].gameObject.name})");
                }
                else
                {
                    Debug.Log($"[Toolbar_UI] Slot {i} đã có Button component");
                }
                
                // Đảm bảo Button interactable
                button.interactable = true;
                
                // QUAN TRỌNG: Tắt transition để Button không chặn drag handler
                // Dùng ColorTint với màu trắng (không đổi màu) để Button vẫn hoạt động nhưng không chặn drag
                var colors = button.colors;
                colors.normalColor = Color.white;
                colors.highlightedColor = Color.white;
                colors.pressedColor = Color.white;
                colors.selectedColor = Color.white;
                colors.disabledColor = Color.white;
                button.colors = colors;
                
                // Xóa listener cũ và thêm listener mới
                button.onClick.RemoveAllListeners();
                int slotIndex = i; // Capture index để dùng trong lambda
                
                // Thêm listener bằng cách tạo method riêng để dễ debug
                button.onClick.AddListener(() => {
                    Debug.Log($"[Toolbar_UI] 🔵 Button onClick cho slot {slotIndex}");
                    SelectSlot(slotIndex);
                });
                
                // Kiểm tra Button có được setup đúng không
                // Lưu ý: GetPersistentEventCount() chỉ đếm persistent events, không đếm runtime listeners
                int runtimeListeners = button.onClick.GetPersistentEventCount();
                Debug.Log($"[Toolbar_UI] ✅ Đã setup Button cho slot {i} ({toolbarSlots[i].gameObject.name}), interactable: {button.interactable}, persistentEvents: {runtimeListeners}");
            }
            else
            {
                Debug.LogWarning($"[Toolbar_UI] toolbarSlots[{i}] là null!");
            }
        }
        
        Debug.Log($"[Toolbar_UI] SetupSlotButtons() hoàn tất. Đã setup {toolbarSlots.Count} slots");
    }

    void Update() 
    { 
        Hotkeys();
    }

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
        if (toolbarSlots == null || toolbarSlots.Count == 0)
        {
            Debug.LogWarning("[Toolbar_UI] SelectSlot: toolbarSlots null hoặc empty");
            return;
        }
        
        index = Mathf.Clamp(index, 0, toolbarSlots.Count - 1);
        
        Debug.Log($"[Toolbar_UI] SelectSlot({index}) được gọi. SelectedIndex cũ: {selectedIndex}");

        if (selectedIndex >= 0 && selectedIndex < toolbarSlots.Count)
        {
            toolbarSlots[selectedIndex].SetHighlight(false);
            Debug.Log($"[Toolbar_UI] Đã tắt highlight cho slot {selectedIndex}");
        }
        
        selectedIndex = index;
        
        if (selectedIndex >= 0 && selectedIndex < toolbarSlots.Count)
        {
            toolbarSlots[selectedIndex].SetHighlight(true);
            Debug.Log($"[Toolbar_UI] ✅ Đã chọn slot {selectedIndex} và bật highlight");
        }
        else
        {
            Debug.LogError($"[Toolbar_UI] ❌ SelectedIndex {selectedIndex} không hợp lệ! toolbarSlots.Count = {toolbarSlots.Count}");
        }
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
