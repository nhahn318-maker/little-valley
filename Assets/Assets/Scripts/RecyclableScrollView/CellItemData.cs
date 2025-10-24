using PolyAndCode.UI;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


public class CellItemData : MonoBehaviour, ICell {

    // UI
    public Text nameLabel;
    public Text desLabel;

    // Model
    private InventoryItems _inventoryItems;
    private int _cellIndex;

    // This is called from the SetCell method in DataSource
    public void ConfigureCell(InventoryItems ivenItems, int cellIndex)
    {
        _cellIndex = cellIndex;
        _inventoryItems = ivenItems;

        nameLabel.text = ivenItems.name;
        desLabel.text = ivenItems.description;
    }
}
