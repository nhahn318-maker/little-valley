public static class InventoryExtensions {
    public static bool AddByData(this Inventory inv, ItemData data)
    {
        foreach (var s in inv.slots)
            if (s.itemName == data.itemName && s.CanAddItem()) { s.AddByData(data); return true; }
        foreach (var s in inv.slots)
            if (string.IsNullOrEmpty(s.itemName) && s.CanAddItem()) { s.AddByData(data); return true; }
        return false;
    }
}
