using UnityEngine;
using UnityEngine.UI;

public class ManualSaveButton : MonoBehaviour
{
    [SerializeField] private TileMapManager tileMapManager;
    [SerializeField] private Button button;

    private void Awake()
    {
        if (button == null)
            button = GetComponent<Button>();

        if (button != null)
            button.onClick.AddListener(OnSaveClicked);
        else
            Debug.LogWarning("[ManualSaveButton] Không tìm thấy Button để đăng ký sự kiện.");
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
        if (tileMapManager == null)
        {
            tileMapManager = FindObjectOfType<TileMapManager>();
            if (tileMapManager == null)
            {
                Debug.LogWarning("[ManualSaveButton] Không tìm thấy TileMapManager để lưu dữ liệu.");
                return;
            }
        }

        tileMapManager.ForceSaveMapNow();
        Debug.Log("[ManualSaveButton] Save triggered.");
    }
}

