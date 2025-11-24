using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;

public class Slot_UI : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler, IDropHandler {
    public Image itemIcon;
    public TextMeshProUGUI quantityText;
    [SerializeField] private GameObject highlight;
    [SerializeField] private bool readOnly;
    [SerializeField] private bool allowDropFromOther = true; // Cho phép drop từ inventory khác

    public string itemName;
    public int count;
    public Sprite icon;

    private Canvas canvas;          // để tính vị trí chuột đúng trong UI
    private GameObject dragIcon;    // icon tạm thời khi kéo
    
    // Để biết slot này thuộc inventory nào
    public enum SlotType { Player, Chest }
    [SerializeField] private SlotType slotType = SlotType.Player;

    void Awake()
    {
        if (highlight == null)
        {
            var t = transform.Find("Highlight");
            if (t) highlight = t.gameObject;
        }

        // tìm canvas root
        canvas = GetComponentInParent<Canvas>();
    }

    public void SetItem(Inventory.Slot slot)
    {
        if (slot != null && !string.IsNullOrEmpty(slot.itemName) && slot.count > 0)
        {
            itemName = slot.itemName;
            count = slot.count;
            icon = slot.icon;

            itemIcon.sprite = icon;
            itemIcon.color = Color.white;
            quantityText.text = count > 1 ? count.ToString() : "";
        }
        else SetEmpty();
    }

    public void SetEmpty()
    {
        itemName = "";
        count = 0;
        icon = null;

        itemIcon.sprite = null;
        itemIcon.color = new Color(1, 1, 1, 0);
        quantityText.text = "";
    }

    public void SetHighlight(bool isOn)
    {
        if (highlight) highlight.SetActive(isOn);
    }

    // BẮT ĐẦU KÉO
    public void OnBeginDrag(PointerEventData eventData)
    {
        // Cho phép drag từ chest slot (để lấy item ra) nhưng không cho swap nội bộ
        if (readOnly && slotType == SlotType.Chest)
        {
            // Cho phép drag từ chest để chuyển sang player
            if (string.IsNullOrEmpty(itemName) || icon == null) return;
        }
        else if (readOnly)
        {
            return;
        }
        
        if (string.IsNullOrEmpty(itemName) || icon == null) return;

        // tạo ghost icon
        dragIcon = new GameObject("DragIcon");
        dragIcon.transform.SetParent(canvas.transform, false);
        dragIcon.transform.SetAsLastSibling();

        var img = dragIcon.AddComponent<Image>();
        img.sprite = icon;
        img.raycastTarget = false; // không cản raycast

        var cg = dragIcon.AddComponent<CanvasGroup>();
        cg.blocksRaycasts = false;
    }

    // ĐANG KÉO
    public void OnDrag(PointerEventData eventData)
    {
        // Cho phép drag từ chest slot
        if (readOnly && slotType != SlotType.Chest) return;
        if (dragIcon != null)
            dragIcon.transform.position = eventData.position;
    }

    // KẾT THÚC KÉO

    public void OnEndDrag(PointerEventData eventData)
    {
        if (dragIcon != null)
            Destroy(dragIcon);

        // Nếu drag từ chest slot và không drop vào slot nào, không làm gì (không drop ra world)
        if (readOnly && slotType == SlotType.Chest)
        {
            // Chỉ cho phép drop vào player inventory, không drop ra world
            return;
        }

        if (readOnly)
        {
            return;
        }

        // Nếu không thả lên UI slot nào => drop item (chỉ cho player inventory)
        if (eventData.pointerEnter == null || eventData.pointerEnter.GetComponentInParent<Slot_UI>() == null)
        {
            if (!string.IsNullOrEmpty(itemName) && slotType == SlotType.Player)
            {
                var player = FindObjectOfType<Player>();
                var invUI = FindObjectOfType<Inventory_UI>();
                if (player != null && invUI != null && player.inventory != null)
                {
                    int slotIndex = transform.GetSiblingIndex(); // lấy index slot này
                    invUI.Remove(slotIndex); // gọi hàm drop ra world
                }
            }
        }
    }


    // KHI DROP VÀO SLOT KHÁC
    public void OnDrop(PointerEventData eventData)
    {
        var draggedSlot = eventData.pointerDrag.GetComponent<Slot_UI>();
        if (draggedSlot == null || draggedSlot == this) return;
        if (string.IsNullOrEmpty(draggedSlot.itemName)) return;

        // Nếu drop từ player vào chest hoặc ngược lại
        if (draggedSlot.slotType != slotType)
        {
            // Cho phép drop từ chest vào player hoặc từ player vào chest
            TransferItemBetweenInventories(draggedSlot);
            return;
        }

        // Nếu cùng loại inventory (player -> player hoặc chest -> chest)
        if (readOnly) return; // Chest slot không cho swap nội bộ nếu readOnly

        // --- Hoán đổi UI ---
        string tmpName = itemName;
        int tmpCount = count;
        Sprite tmpIcon = icon;

        itemName = draggedSlot.itemName;
        count = draggedSlot.count;
        icon = draggedSlot.icon;

        draggedSlot.itemName = tmpName;
        draggedSlot.count = tmpCount;
        draggedSlot.icon = tmpIcon;

        RefreshUI();
        draggedSlot.RefreshUI();

        // --- Hoán đổi dữ liệu inventory backend ---
        if (slotType == SlotType.Player)
        {
            var player = FindObjectOfType<Player>();
            if (player != null && player.inventory != null)
            {
                int indexA = transform.GetSiblingIndex();
                int indexB = draggedSlot.transform.GetSiblingIndex();

                if (indexA < player.inventory.slots.Count && indexB < player.inventory.slots.Count)
                {
                    var tmpSlot = player.inventory.slots[indexA];
                    player.inventory.slots[indexA] = player.inventory.slots[indexB];
                    player.inventory.slots[indexB] = tmpSlot;
                    player.inventory.OnChanged?.Invoke();
                }
            }
        }
        else if (slotType == SlotType.Chest)
        {
            var chestUI = GetComponentInParent<ChestInventoryUI>();
            if (chestUI != null && chestUI.CurrentInventory != null)
            {
                int indexA = transform.GetSiblingIndex();
                int indexB = draggedSlot.transform.GetSiblingIndex();
                var inv = chestUI.CurrentInventory;

                if (indexA < inv.slots.Count && indexB < inv.slots.Count)
                {
                    var tmpSlot = inv.slots[indexA];
                    inv.slots[indexA] = inv.slots[indexB];
                    inv.slots[indexB] = tmpSlot;
                    inv.OnChanged?.Invoke();
                }
            }
        }
    }

    private void TransferItemBetweenInventories(Slot_UI sourceSlot)
    {
        var player = FindObjectOfType<Player>();
        var chestUI = FindObjectOfType<ChestInventoryUI>();
        
        if (player == null || player.inventory == null) return;
        if (chestUI == null || chestUI.CurrentInventory == null) return;

        Inventory sourceInv, targetInv;
        int sourceIndex, targetIndex;

        if (sourceSlot.slotType == SlotType.Player)
        {
            sourceInv = player.inventory;
            targetInv = chestUI.CurrentInventory;
            sourceIndex = sourceSlot.transform.GetSiblingIndex();
            targetIndex = transform.GetSiblingIndex();
        }
        else
        {
            sourceInv = chestUI.CurrentInventory;
            targetInv = player.inventory;
            sourceIndex = sourceSlot.transform.GetSiblingIndex();
            targetIndex = transform.GetSiblingIndex();
        }

        if (sourceIndex >= sourceInv.slots.Count || targetIndex >= targetInv.slots.Count)
            return;

        var sourceSlotData = sourceInv.slots[sourceIndex];
        if (string.IsNullOrEmpty(sourceSlotData.itemName)) return;

        var targetSlotData = targetInv.slots[targetIndex];

        // Nếu target slot trống hoặc cùng item type và còn chỗ
        if (string.IsNullOrEmpty(targetSlotData.itemName))
        {
            // Chuyển toàn bộ
            targetInv.slots[targetIndex] = new Inventory.Slot
            {
                itemName = sourceSlotData.itemName,
                count = sourceSlotData.count,
                icon = sourceSlotData.icon,
                maxAllowed = targetSlotData.maxAllowed
            };
            sourceInv.slots[sourceIndex] = new Inventory.Slot();
        }
        else if (targetSlotData.itemName == sourceSlotData.itemName && targetSlotData.count < targetSlotData.maxAllowed)
        {
            // Stack cùng loại
            int canAdd = targetSlotData.maxAllowed - targetSlotData.count;
            int transfer = Mathf.Min(canAdd, sourceSlotData.count);
            
            targetInv.slots[targetIndex].count += transfer;
            sourceInv.slots[sourceIndex].count -= transfer;
            
            if (sourceInv.slots[sourceIndex].count <= 0)
                sourceInv.slots[sourceIndex] = new Inventory.Slot();
        }
        else
        {
            // Swap
            var tmp = targetInv.slots[targetIndex];
            targetInv.slots[targetIndex] = sourceInv.slots[sourceIndex];
            sourceInv.slots[sourceIndex] = tmp;
        }

        sourceInv.OnChanged?.Invoke();
        targetInv.OnChanged?.Invoke();
    }


    private void RefreshUI()
    {
        if (!string.IsNullOrEmpty(itemName) && count > 0 && icon != null)
        {
            itemIcon.sprite = icon;
            itemIcon.color = Color.white;
            quantityText.text = count > 1 ? count.ToString() : "";
        }
        else SetEmpty();
    }

    public void SetReadOnly(bool value)
    {
        readOnly = value;
    }

    public void SetSlotType(SlotType type)
    {
        slotType = type;
    }

    public void SetAllowDropFromOther(bool value)
    {
        allowDropFromOther = value;
    }
}
