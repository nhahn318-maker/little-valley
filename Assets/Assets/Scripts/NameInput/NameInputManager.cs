using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Quản lý scene nhập tên - hiển thị sau khi đăng ký tài khoản mới
/// </summary>
public class NameInputManager : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private GameObject nameInputPanel;
    [SerializeField] private InputField inputUsername;
    [SerializeField] private Button buttonOK;
    [SerializeField] private TextMeshProUGUI errorText;
    [SerializeField] private TextMeshProUGUI titleText;
    
    [Header("Settings")]
    [SerializeField] private string loadingSceneName = "FakeLoading";
    [SerializeField] private int minNameLength = 2;
    [SerializeField] private int maxNameLength = 20;
    
    private FirebaseDatabaseManager databaseManager;
    
    private void Start()
    {
        // Tìm FirebaseDatabaseManager
        databaseManager = FindObjectOfType<FirebaseDatabaseManager>();
        if (databaseManager == null)
        {
            Debug.LogError("[NameInputManager] FirebaseDatabaseManager không tìm thấy!");
        }
        
        // Đảm bảo panel hiển thị
        if (nameInputPanel != null)
        {
            nameInputPanel.SetActive(true);
        }
        
        // Setup button
        if (buttonOK != null)
        {
            buttonOK.onClick.AddListener(ConfirmName);
            buttonOK.interactable = false; // Disable ban đầu
        }
        
        // Setup input field
        if (inputUsername != null)
        {
            inputUsername.onValueChanged.AddListener(OnNameChanged);
            inputUsername.characterLimit = maxNameLength;
            inputUsername.onEndEdit.AddListener(OnNameEndEdit);
        }
        
        // Clear error text
        if (errorText != null) errorText.text = "";
        
        // Setup title text
        if (titleText != null)
        {
            titleText.text = "Chào mừng!\nHãy nhập tên của bạn";
        }
        
        // Focus vào input field
        StartCoroutine(FocusInputField());
        
        // Kiểm tra xem user đã có tên chưa (nếu có thì skip)
        CheckIfNameExists();
    }
    
    private void CheckIfNameExists()
    {
        // Chờ một chút để đảm bảo LoadDataManager đã load data
        StartCoroutine(CoCheckIfNameExists());
    }
    
    private IEnumerator CoCheckIfNameExists()
    {
        // Chờ LoadDataManager load data
        yield return new WaitForSeconds(0.5f);
        
        // Nếu user đã có tên, chuyển thẳng đến loading
        if (LoadDataManager.userInGame != null && 
            !string.IsNullOrWhiteSpace(LoadDataManager.userInGame.Name) &&
            !LoadDataManager.userInGame.Name.Equals("NoName", System.StringComparison.OrdinalIgnoreCase))
        {
            Debug.Log("[NameInputManager] User đã có tên, chuyển đến loading scene");
            SceneManager.LoadScene(loadingSceneName);
        }
    }
    
    private IEnumerator FocusInputField()
    {
        yield return null;
        if (inputUsername != null && inputUsername.isActiveAndEnabled)
        {
            inputUsername.Select();
            inputUsername.ActivateInputField();
        }
    }
    
    private void OnNameChanged(string newName)
    {
        ValidateInput();
    }
    
    private void OnNameEndEdit(string text)
    {
        // Nếu nhấn Enter và input hợp lệ, confirm luôn
        if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
        {
            if (IsInputValid())
            {
                ConfirmName();
            }
        }
    }
    
    private bool IsInputValid()
    {
        if (inputUsername == null || string.IsNullOrWhiteSpace(inputUsername.text))
        {
            return false;
        }
        
        string trimmedName = inputUsername.text.Trim();
        return trimmedName.Length >= minNameLength && trimmedName.Length <= maxNameLength;
    }
    
    private void ValidateInput()
    {
        bool isValid = false;
        string error = "";
        
        if (inputUsername == null || string.IsNullOrWhiteSpace(inputUsername.text))
        {
            error = "Vui lòng nhập tên";
        }
        else
        {
            string trimmedName = inputUsername.text.Trim();
            if (trimmedName.Length < minNameLength)
            {
                error = $"Tên phải có ít nhất {minNameLength} ký tự";
            }
            else if (trimmedName.Length > maxNameLength)
            {
                error = $"Tên không được quá {maxNameLength} ký tự";
            }
            else
            {
                isValid = true;
            }
        }
        
        // Update UI
        if (buttonOK != null)
        {
            buttonOK.interactable = isValid;
        }
        
        if (errorText != null)
        {
            errorText.text = error;
            errorText.color = isValid ? Color.clear : Color.red;
        }
    }
    
    private void ConfirmName()
    {
        if (LoadDataManager.firebaseUser == null)
        {
            ShowError("Lỗi: Chưa đăng nhập. Vui lòng đăng nhập lại.");
            return;
        }
        
        string name = inputUsername.text?.Trim();
        if (string.IsNullOrWhiteSpace(name) || !IsInputValid())
        {
            ValidateInput();
            return;
        }
        
        // Disable button để tránh click nhiều lần
        if (buttonOK != null)
        {
            buttonOK.interactable = false;
        }
        
        // Lưu vào Firebase
        string uid = LoadDataManager.firebaseUser.UserId;
        
        // Update user data trong memory
        if (LoadDataManager.userInGame == null)
        {
            LoadDataManager.userInGame = new User();
        }
        
        LoadDataManager.userInGame.Name = name;
        LoadDataManager.SetName(name);
        
        // Lưu lên Firebase
        if (databaseManager != null)
        {
            databaseManager.WriteObject($"Users/{uid}/profile/Name", name);
        }
        else
        {
            // Fallback: dùng Firebase trực tiếp
            Firebase.Database.FirebaseDatabase.DefaultInstance.RootReference
                .Child("Users").Child(uid).Child("profile").Child("Name")
                .SetValueAsync(name);
        }
        
        Debug.Log($"[NameInputManager] Đã lưu tên: '{name}'");
        
        // Chuyển sang Loading scene
        StartCoroutine(LoadLoadingScene());
    }
    
    private IEnumerator LoadLoadingScene()
    {
        // Hiển thị thông báo
        if (errorText != null)
        {
            errorText.text = "Đang tải game...";
            errorText.color = Color.green;
        }
        
        // Chờ một chút để đảm bảo data đã lưu
        yield return new WaitForSeconds(0.5f);
        
        // Chuyển scene
        SceneManager.LoadScene(loadingSceneName);
    }
    
    private void ShowError(string message)
    {
        if (errorText != null)
        {
            errorText.text = message;
            errorText.color = Color.red;
        }
        Debug.LogError($"[NameInputManager] {message}");
    }
}

