using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UsernameWizard : MonoBehaviour {
    [SerializeField] private GameObject wizardPanel;
    [SerializeField] private InputField inputUsername; // InputField để nhập tên
    [SerializeField] private Button buttonOK;
    [SerializeField] private FirebaseDatabaseManager databaseManager;
    
    // Lưu trạng thái raycast của các UI element khác để restore sau
    private List<CanvasGroup> disabledCanvasGroups = new List<CanvasGroup>();
    // Lưu trạng thái raycast của wizard panel background để restore sau
    private CanvasGroup wizardPanelCanvasGroup;
    private bool wizardPanelBlocksRaycastsOriginal = true;

    private void Awake()
    {
        // Đảm bảo wizardPanel ẩn ban đầu
        if (wizardPanel != null)
            wizardPanel.SetActive(false);
        
        // Chuẩn bị CanvasGroup cho wizard panel để có thể control raycast
        if (wizardPanel != null)
        {
            wizardPanelCanvasGroup = wizardPanel.GetComponent<CanvasGroup>();
            if (wizardPanelCanvasGroup == null)
            {
                wizardPanelCanvasGroup = wizardPanel.AddComponent<CanvasGroup>();
            }
            wizardPanelBlocksRaycastsOriginal = wizardPanelCanvasGroup.blocksRaycasts;
        }
    }

    void Start()
    {
        buttonOK.onClick.AddListener(SetNewUsername);
        
        // Check ngay nếu data đã load sẵn
        CheckAndShowWizard();
        
        // Subscribe event để check khi data load xong
        LoadDataManager.OnUserDataLoaded += CheckAndShowWizard;
    }

    private void OnDestroy()
    {
        // Unsubscribe event
        LoadDataManager.OnUserDataLoaded -= CheckAndShowWizard;
    }

    /// <summary>
    /// Kiểm tra và hiển thị wizard nếu user chưa có tên
    /// </summary>
    private void CheckAndShowWizard()
    {
        if (wizardPanel == null)
        {
            Debug.LogWarning("[UsernameWizard] wizardPanel chưa được gán!");
            return;
        }
        
        // Kiểm tra nếu user chưa có tên, tên rỗng, hoặc tên là "NoName" (tên mặc định)
        string currentName = LoadDataManager.userInGame?.Name ?? "null";
        bool shouldShow = LoadDataManager.userInGame == null || 
                         string.IsNullOrEmpty(LoadDataManager.userInGame.Name) ||
                         LoadDataManager.userInGame.Name.Equals("NoName", System.StringComparison.OrdinalIgnoreCase);
        
        if (shouldShow)
        {
            // Đảm bảo tất cả parent đều active
            Transform parent = wizardPanel.transform.parent;
            while (parent != null)
            {
                if (!parent.gameObject.activeSelf)
                {
                    parent.gameObject.SetActive(true);
                }
                parent = parent.parent;
            }
            
            // Kiểm tra Canvas
            Canvas canvas = wizardPanel.GetComponentInParent<Canvas>();
            if (canvas != null && !canvas.gameObject.activeSelf)
            {
                canvas.gameObject.SetActive(true);
            }
            
            // Di chuyển WizardPanel lên trên cùng trong hierarchy để hiển thị trên các UI khác
            wizardPanel.transform.SetAsLastSibling();
            
            // Tạm thời disable raycast của Toolbar và UI HUD để không block click
            DisableRaycastForOtherUI();
            
            // Disable raycast cho wizard panel background để cho phép click đi qua để di chuyển player
            // Chỉ các element tương tác bên trong (InputField, Button) mới chặn raycast
            if (wizardPanelCanvasGroup != null)
            {
                wizardPanelCanvasGroup.blocksRaycasts = false;
            }
            
            // Mở panel
            wizardPanel.SetActive(true);
            
            // Đảm bảo InputField có thể tương tác
            if (inputUsername != null)
            {
                inputUsername.interactable = true;
                inputUsername.enabled = true;
                
                // Focus vào InputField sau một frame
                StartCoroutine(FocusInputField());
            }
            else
            {
                Debug.LogError("[UsernameWizard] inputUsername is NULL!");
            }
        }
        else
        {
            wizardPanel.SetActive(false);
            // Restore raycast của các UI element khác
            RestoreRaycastForOtherUI();
            // Restore raycast của wizard panel
            RestoreWizardPanelRaycast();
        }
    }
    
    /// <summary>
    /// Tạm thời disable raycast của Toolbar và UI HUD để không block click vào wizardPanel
    /// </summary>
    private void DisableRaycastForOtherUI()
    {
        disabledCanvasGroups.Clear();
        
        // Tìm Toolbar và UI HUD trong cùng parent (UI Player)
        Transform uiPlayer = wizardPanel.transform.parent;
        if (uiPlayer != null)
        {
            // Tìm Toolbar
            Transform toolbar = uiPlayer.Find("Toolbar");
            if (toolbar != null)
            {
                DisableRaycastForGameObject(toolbar.gameObject);
            }
            
            // Tìm UI HUD
            Transform uiHUD = uiPlayer.Find("UI HUD");
            if (uiHUD != null)
            {
                DisableRaycastForGameObject(uiHUD.gameObject);
            }
        }
    }
    
    /// <summary>
    /// Disable raycast cho một GameObject và tất cả children
    /// </summary>
    private void DisableRaycastForGameObject(GameObject obj)
    {
        if (obj == null) return;
        
        // Tìm hoặc tạo CanvasGroup
        CanvasGroup canvasGroup = obj.GetComponent<CanvasGroup>();
        if (canvasGroup == null)
        {
            canvasGroup = obj.AddComponent<CanvasGroup>();
        }
        
        // Lưu trạng thái và disable raycast
        if (canvasGroup.blocksRaycasts)
        {
            canvasGroup.blocksRaycasts = false;
            disabledCanvasGroups.Add(canvasGroup);
        }
    }
    
    /// <summary>
    /// Restore raycast của các UI element đã disable
    /// </summary>
    private void RestoreRaycastForOtherUI()
    {
        foreach (var canvasGroup in disabledCanvasGroups)
        {
            if (canvasGroup != null)
            {
                canvasGroup.blocksRaycasts = true;
            }
        }
        
        disabledCanvasGroups.Clear();
    }
    
    /// <summary>
    /// Restore raycast của wizard panel về trạng thái ban đầu
    /// </summary>
    private void RestoreWizardPanelRaycast()
    {
        if (wizardPanelCanvasGroup != null)
        {
            wizardPanelCanvasGroup.blocksRaycasts = wizardPanelBlocksRaycastsOriginal;
        }
    }
    
    private IEnumerator FocusInputField()
    {
        // Đợi một frame để UI được render
        yield return null;
        
        if (inputUsername != null && inputUsername.isActiveAndEnabled)
        {
            inputUsername.Select();
            inputUsername.ActivateInputField();
        }
    }

    public void SetNewUsername()
    {
        var name = inputUsername.text?.Trim();
        if (string.IsNullOrEmpty(name))
        {
            Debug.LogWarning("[UsernameWizard] Tên không được để trống");
            return;
        }

        var uid = LoadDataManager.firebaseUser?.UserId;
        if (string.IsNullOrEmpty(uid))
        {
            Debug.LogError("[UsernameWizard] FirebaseUser chưa sẵn sàng");
            return;
        }

        if (LoadDataManager.userInGame == null)
        {
            Debug.LogError("[UsernameWizard] userInGame chưa được load");
            return;
        }

        // Lưu vào Firebase
        databaseManager.WriteObject($"Users/{uid}/profile/Name", name);
        
        // Cập nhật trong memory và bắn event (sử dụng method có sẵn)
        LoadDataManager.SetName(name);

        wizardPanel.SetActive(false);
        
        // Restore raycast của các UI element khác
        RestoreRaycastForOtherUI();
        // Restore raycast của wizard panel
        RestoreWizardPanelRaycast();
        
        // Hiển thị thư chào mừng sau khi nhập tên xong
        StartCoroutine(ShowWelcomeLetterAfterNameInput());
    }
    
    /// <summary>
    /// Hiển thị thư chào mừng sau khi người dùng đã nhập tên
    /// </summary>
    private IEnumerator ShowWelcomeLetterAfterNameInput()
    {
        // Chờ một chút để đảm bảo UI đã đóng hoàn toàn
        yield return new WaitForSeconds(0.5f);
        
        // Kiểm tra và hiển thị thư chào mừng nếu chưa đọc
        if (WelcomeLetterManager.Instance != null)
        {
            Debug.Log("[UsernameWizard] Đã nhập tên xong, kiểm tra thư chào mừng...");
            yield return StartCoroutine(WelcomeLetterManager.Instance.CoCheckAndShowWelcomeLetter());
        }
        else
        {
            Debug.LogWarning("[UsernameWizard] WelcomeLetterManager.Instance is null!");
        }
    }
}
