using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;

public class Slot_UI : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler, IDropHandler {
    public Image itemIcon;
    public TextMeshProUGUI quantityText;
    [SerializeField] private GameObject highlight;

    public string itemName;
    public int count;
    public Sprite icon;

    private Canvas canvas;          // để tính vị trí chuột đúng trong UI
    private GameObject dragIcon;    // icon tạm thời khi kéo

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
        if (dragIcon != null)
            dragIcon.transform.position = eventData.position;
    }

    // KẾT THÚC KÉO

    public void OnEndDrag(PointerEventData eventData)
    {
        if (dragIcon != null)
            Destroy(dragIcon);

        // Nếu không thả lên UI slot nào => drop item
        if (eventData.pointerEnter == null || eventData.pointerEnter.GetComponentInParent<Slot_UI>() == null)
        {
            if (!string.IsNullOrEmpty(itemName))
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
    // KHI DROP VÀO SLOT KHÁC
    public void OnDrop(PointerEventData eventData)
    {
        var draggedSlot = eventData.pointerDrag.GetComponent<Slot_UI>();
        if (draggedSlot != null && draggedSlot != this)
        {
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
            var player = FindObjectOfType<Player>();
            if (player != null && player.inventory != null)
            {
                int indexA = transform.GetSiblingIndex();            // slot hiện tại
                int indexB = draggedSlot.transform.GetSiblingIndex(); // slot bị kéo

                if (indexA < player.inventory.slots.Count && indexB < player.inventory.slots.Count)
                {
                    var tmpSlot = player.inventory.slots[indexA];
                    player.inventory.slots[indexA] = player.inventory.slots[indexB];
                    player.inventory.slots[indexB] = tmpSlot;

                    // Báo OnChanged để InventoryPersistence tự save lên Firebase
                    player.inventory.OnChanged?.Invoke();
                }
            }
        }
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
}
