using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Component để gắn vào button mở inventory
/// Khi click sẽ toggle inventory panel
/// </summary>
[RequireComponent(typeof(Button))]
public class InventoryButton : MonoBehaviour
{
    [Header("References")]
    [Tooltip("Kéo Inventory_UI vào đây (hoặc để trống để tự tìm)")]
    [SerializeField] private Inventory_UI inventoryUI;
    
    private Button button;
    
    private void Awake()
    {
        button = GetComponent<Button>();
        
        // Tự tìm Inventory_UI nếu chưa gán
        if (inventoryUI == null)
        {
            inventoryUI = FindObjectOfType<Inventory_UI>();
        }
        
        // Đăng ký sự kiện click
        if (button != null)
        {
            button.onClick.AddListener(OnButtonClick);
        }
    }
    
    private void OnButtonClick()
    {
        if (inventoryUI != null)
        {
            inventoryUI.ToggleInventory();
        }
        else
        {
            Debug.LogWarning("[InventoryButton] Không tìm thấy Inventory_UI!");
        }
    }
    
    private void OnDestroy()
    {
        // Hủy đăng ký sự kiện khi destroy
        if (button != null)
        {
            button.onClick.RemoveListener(OnButtonClick);
        }
    }
}

