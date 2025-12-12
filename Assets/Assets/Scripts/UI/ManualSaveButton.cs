using UnityEngine;
using UnityEngine.UI;

public class ManualSaveButton : MonoBehaviour
{
    [SerializeField] private SaveManager saveManager;
    [SerializeField] private Button button;

    private void Awake()
    {
        if (button == null)
            button = GetComponent<Button>();

        if (button != null)
            button.onClick.AddListener(OnSaveClicked);
        else
            Debug.LogWarning("[ManualSaveButton] Không tìm thấy Button để đăng ký sự kiện.");
        
        // Tự động tìm SaveManager
        if (saveManager == null)
            saveManager = FindObjectOfType<SaveManager>();
    }

    private void OnDestroy()
    {
        if (button != null)
            button.onClick.RemoveListener(OnSaveClicked);
    }

    public void TriggerSave()
    {
        OnSaveClicked();
    }

    private void OnSaveClicked()
    {
        if (saveManager == null)
        {
            saveManager = FindObjectOfType<SaveManager>();
            if (saveManager == null)
            {
                Debug.LogWarning("[ManualSaveButton] Không tìm thấy SaveManager để lưu dữ liệu.");
                return;
            }
        }

        // Lưu tất cả dữ liệu lên Firebase
        saveManager.SaveAll();
        Debug.Log("[ManualSaveButton] Save all data triggered.");
    }
}

