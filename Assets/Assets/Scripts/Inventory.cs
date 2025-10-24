using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class Inventory {
    [System.Serializable]
    public class Slot {
        public string itemName;
        public int count;
        public int maxAllowed;
        public Sprite icon;

        public Slot()
        {
            itemName = "";
            count = 0;
            maxAllowed = 99;
        }
        public bool CanAddItem() => count < maxAllowed;

        // Thêm overload cho Add theo ItemData
        public void AddByData(ItemData data)
        {
            this.itemName = data.itemName;
            this.icon = data.icon;
            count++;
        }

        public void AddItem(Item item)
        {
            this.itemName = item.data.itemName;
            this.icon = item.data.icon;
            count++;
        }

        public void RemoveItem()
        {
            if (count > 0)
            {
                count--;
                if (count == 0)
                {
                    icon = null;
                    itemName = "";
                }
            }
        }
    }

    public List<Slot> slots = new List<Slot>();

    // === Thêm event để UI + Firebase nghe thay đổi ===
    public System.Action OnChanged;

    public Inventory(int numSlots)
    {
        for (int i = 0; i < numSlots; i++) slots.Add(new Slot());
    }

    // Thêm nhanh theo ItemData

    public void AddByData(ItemData data)
    {
        foreach (var slot in slots)
        {
            if (slot.itemName == data.itemName && slot.CanAddItem())
            {
                slot.itemName = data.itemName;
                slot.icon = data.icon;
                slot.count++;
                OnChanged?.Invoke();
                return;
            }
        }
        foreach (var slot in slots)
        {
            if (string.IsNullOrEmpty(slot.itemName))
            {
                slot.itemName = data.itemName;
                slot.icon = data.icon;
                slot.count = 1;
                OnChanged?.Invoke();
                return;
            }
        }
    }

    // (giữ nguyên Add theo Item nếu bạn dùng nhặt ngoài map)
    public void Add(Item item)
    {
        foreach (var slot in slots)
        {
            if (slot.itemName == item.data.itemName && slot.CanAddItem())
            {
                slot.AddItem(item);
                OnChanged?.Invoke();
                return;
            }
        }
        foreach (var slot in slots)
        {
            if (slot.itemName == "")
            {
                slot.AddItem(item);
                OnChanged?.Invoke();
                return;
            }
        }
    }

    public void Remove(int index)
    {
        slots[index].RemoveItem();
        OnChanged?.Invoke();
    }
}
