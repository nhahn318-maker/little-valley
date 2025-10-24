using PolyAndCode.UI;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class RecyclabeInventoryManager : MonoBehaviour, IRecyclableScrollRectDataSource {

    [SerializeField] RecyclableScrollRect _recyclableScrollRect;
    [SerializeField] private int _dataLength;
    [SerializeField] private GameObject inventoryGameObject;

    private List<InventoryItems> _inventoryItems = new List<InventoryItems>();

    


    private void Awake()
    {
        _recyclableScrollRect.DataSource = this;

    }

    private void Start()
    {

        //List ảo dùng de test
        List<InventoryItems> lstItem = new List<InventoryItems> ();
        for (int i = 0; i < 50; i++)
        {
            InventoryItems ivenItem = new InventoryItems ();
            ivenItem.name = "Name_" + i.ToString ();
            ivenItem.description = "Des_" + i.ToString();

            lstItem.Add (ivenItem);
        }
        SetLstItem(lstItem);
        _recyclableScrollRect.ReloadData();

    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            // inventoryGameObject.SetActive(!inventoryGameObject.activeSelf);
            Vector3 crrPosInven = inventoryGameObject.GetComponent<RectTransform>().anchoredPosition;
            inventoryGameObject.GetComponent<RectTransform>().anchoredPosition = crrPosInven.y == 1000 ? Vector3.zero : new Vector3(0, 1000, 0);
        }
    }

    public int GetItemCount()
    {
        return _inventoryItems.Count;
    }

    public void SetCell(ICell cell, int index)
    {
        var item = cell as CellItemData; 
        item.ConfigureCell(_inventoryItems[index], index);

    }


    public void SetLstItem(List<InventoryItems> lst)
    {
        _inventoryItems = lst;
    }    

    public void AddInventoryItem(InventoryItems item)
    {
        _inventoryItems.Add(item);
        _recyclableScrollRect.ReloadData();
    }    

}
