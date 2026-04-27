using Firebase;
using Firebase.Auth;
using Firebase.Extensions;
using Newtonsoft.Json;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class FirebaseLoginManager : MonoBehaviour {
    //Đăng ký
    [Header("Register")]
    public InputField ipRegisterEmail;
    public InputField ipRegisterPassword;
    public Button buttonRegister;
    [Tooltip("Text hiển thị lỗi đăng ký")]
    public TextMeshProUGUI registerErrorText;

    //Đăng nhập
    [Header("Sign In")]
    public InputField ipLoginEmail;
    public InputField ipLoginPassword;
    public Button buttonLogin;
    [Tooltip("Text hiển thị lỗi đăng nhập")]
    public TextMeshProUGUI loginErrorText;

    //Chuyển qua lại giữa register và login
    [Header("Switch form")]
    public Button buttonMoveToSignIn;
    public Button buttonMoveToRegister;

    public GameObject loginForm;
    public GameObject registerForm;
    
    //Wizard panel để nhập tên sau khi đăng ký
    [Header("Name Input Wizard")]
    public GameObject wizardPanel;
    public InputField wizardInputUsername;
    public Button wizardButtonOK;
    public TextMeshProUGUI wizardErrorText;

    //Google Sign In
    [Header("Google Sign In")]
    public Button buttonGoogleSignIn;
    [Tooltip("Text hiển thị lỗi Google Sign In")]
    public TextMeshProUGUI googleErrorText;

    //Firebase Authentication --> đăng ký, đăng nhập
    private FirebaseAuth auth;

    private FirebaseDatabaseManager databaseManager;


    private void Start()
    {
        auth = FirebaseAuth.DefaultInstance;
        buttonRegister.onClick.AddListener(RegisterAccountWithFirebase);
        buttonLogin.onClick.AddListener(SignInAccountWithFirebase);

        buttonMoveToSignIn.onClick.AddListener(SwitchForm);
        buttonMoveToRegister.onClick.AddListener(SwitchForm);

        // Kết nối button Google Sign In
        if (buttonGoogleSignIn != null)
        {
            buttonGoogleSignIn.onClick.AddListener(SignInWithGoogle);
        }

        ipLoginEmail.text = "nhan@gmail.com";
        ipLoginPassword.text = "123456";

        databaseManager = GetComponent<FirebaseDatabaseManager>();
        
        // Setup wizard panel
        SetupWizardPanel();
    }
    
    /// <summary>
    /// Setup wizard panel để nhập tên
    /// </summary>
    private void SetupWizardPanel()
    {
        // Ẩn wizard panel ban đầu
        if (wizardPanel != null)
        {
            wizardPanel.SetActive(false);
        }
        
        // Setup button OK
        if (wizardButtonOK != null)
        {
            wizardButtonOK.onClick.AddListener(ConfirmNameInput);
            wizardButtonOK.interactable = false; // Disable ban đầu
        }
        
        // Setup input field
        if (wizardInputUsername != null)
        {
            wizardInputUsername.onValueChanged.AddListener(OnWizardNameChanged);
            wizardInputUsername.characterLimit = 20;
            wizardInputUsername.onEndEdit.AddListener(OnWizardNameEndEdit);
        }
        
        // Clear error text
        if (wizardErrorText != null)
        {
            wizardErrorText.text = "";
        }
    }
    
    /// <summary>
    /// Hiển thị wizard panel để nhập tên sau khi đăng ký
    /// </summary>
    private void ShowNameInputWizard()
    {
        // Ẩn login và register form
        if (loginForm != null)
        {
            loginForm.SetActive(false);
        }
        if (registerForm != null)
        {
            registerForm.SetActive(false);
        }
        
        // Hiển thị wizard panel
        if (wizardPanel != null)
        {
            wizardPanel.SetActive(true);
            
            // Focus vào input field
            StartCoroutine(FocusWizardInputField());
        }
        else
        {
            Debug.LogError("[FirebaseLoginManager] wizardPanel chưa được gán! Chuyển đến FakeLoading");
            SceneManager.LoadScene("FakeLoading");
        }
    }
    
    private IEnumerator FocusWizardInputField()
    {
        yield return null;
        if (wizardInputUsername != null && wizardInputUsername.isActiveAndEnabled)
        {
            wizardInputUsername.Select();
            wizardInputUsername.ActivateInputField();
        }
    }
    
    private void OnWizardNameChanged(string newName)
    {
        ValidateWizardInput();
    }
    
    private void OnWizardNameEndEdit(string text)
    {
        // Nếu nhấn Enter và input hợp lệ, confirm luôn
        if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
        {
            if (IsWizardInputValid())
            {
                ConfirmNameInput();
            }
        }
    }
    
    private bool IsWizardInputValid()
    {
        if (wizardInputUsername == null || string.IsNullOrWhiteSpace(wizardInputUsername.text))
        {
            return false;
        }
        
        string trimmedName = wizardInputUsername.text.Trim();
        return trimmedName.Length >= 2 && trimmedName.Length <= 20;
    }
    
    private void ValidateWizardInput()
    {
        bool isValid = false;
        string error = "";
        
        if (wizardInputUsername == null || string.IsNullOrWhiteSpace(wizardInputUsername.text))
        {
            error = "Vui lòng nhập tên";
        }
        else
        {
            string trimmedName = wizardInputUsername.text.Trim();
            if (trimmedName.Length < 2)
            {
                error = "Tên phải có ít nhất 2 ký tự";
            }
            else if (trimmedName.Length > 20)
            {
                error = "Tên không được quá 20 ký tự";
            }
            else
            {
                isValid = true;
            }
        }
        
        // Update UI
        if (wizardButtonOK != null)
        {
            wizardButtonOK.interactable = isValid;
        }
        
        if (wizardErrorText != null)
        {
            wizardErrorText.text = error;
            wizardErrorText.color = isValid ? Color.clear : Color.red;
        }
    }
    
    /// <summary>
    /// Xác nhận và lưu tên sau khi nhập
    /// </summary>
    private void ConfirmNameInput()
    {
        if (LoadDataManager.firebaseUser == null)
        {
            ShowWizardError("Lỗi: Chưa đăng nhập. Vui lòng đăng nhập lại.");
            return;
        }
        
        string name = wizardInputUsername.text?.Trim();
        if (string.IsNullOrWhiteSpace(name) || !IsWizardInputValid())
        {
            ValidateWizardInput();
            return;
        }
        
        // Disable button để tránh click nhiều lần
        if (wizardButtonOK != null)
        {
            wizardButtonOK.interactable = false;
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
        
        Debug.Log($"[FirebaseLoginManager] Đã lưu tên: '{name}'");
        
        // Chuyển sang Loading scene
        StartCoroutine(LoadLoadingScene());
    }
    
    private IEnumerator LoadLoadingScene()
    {
        // Hiển thị thông báo
        if (wizardErrorText != null)
        {
            wizardErrorText.text = "Đang tải game...";
            wizardErrorText.color = Color.green;
        }
        
        // Chờ một chút để đảm bảo data đã lưu
        yield return new WaitForSeconds(0.5f);
        
        // Chuyển scene
        SceneManager.LoadScene("FakeLoading");
    }
    
    private void ShowWizardError(string message)
    {
        if (wizardErrorText != null)
        {
            wizardErrorText.text = message;
            wizardErrorText.color = Color.red;
        }
        Debug.LogError($"[FirebaseLoginManager] {message}");
    }

    public void RegisterAccountWithFirebase()
    {
        string email = ipRegisterEmail.text;
        string password = ipRegisterPassword.text;

        // Clear error text trước
        if (registerErrorText != null)
            registerErrorText.text = "";

        // Validate input
        if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
        {
            ShowRegisterError("Vui lòng nhập đầy đủ email và mật khẩu");
            return;
        }

        auth.CreateUserWithEmailAndPasswordAsync(email, password).ContinueWithOnMainThread(task =>
        {
            if (task.IsCanceled)
            {
                string errorMsg = "Đăng ký bị hủy. Vui lòng thử lại";
                Debug.LogError("Register canceled.");
                ShowRegisterError(errorMsg);
                return;
            }
            if (task.IsFaulted)
            {
                string errorMsg = GetFirebaseErrorMessage(task.Exception);
                Debug.LogError("Register failed: " + task.Exception);
                ShowRegisterError(errorMsg);
                return;
            }
            if (task.IsCompleted)
            {
                Debug.Log("User registered successfully: ");
                
                // Clear error text khi thành công
                if (registerErrorText != null)
                    registerErrorText.text = "";
                
                Map mapInGame = new Map();
                User userIngame = new User("", 100, 50, mapInGame);

                FirebaseUser firebaseUser = task.Result.User;
                
                // QUAN TRỌNG: Update LoadDataManager.firebaseUser ngay sau khi đăng ký
                LoadDataManager.firebaseUser = firebaseUser;
                
                // Set thời gian bắt đầu game cho tài khoản mới (luôn bắt đầu từ mùa xuân)
                userIngame.GameStartTime = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
                
                // Lưu thông tin người dùng vào Firebase Database
                // Lưu vào profile để khớp với cách LoadDataManager load data
                string userId = firebaseUser.UserId;
                
                // Lưu profile data (Name, Gold, Diamond, GameStartTime)
                var profileData = new Dictionary<string, object>
                {
                    { "Name", userIngame.Name },
                    { "Gold", userIngame.Gold },
                    { "Diamond", userIngame.Diamond },
                    { "GameStartTime", userIngame.GameStartTime }
                };
                databaseManager.WriteObject($"Users/{userId}/profile", profileData);
                
                // Lưu mapInGame riêng (nếu cần)
                if (userIngame.mapInGame != null)
                {
                    string mapJson = JsonConvert.SerializeObject(userIngame.mapInGame);
                    databaseManager.WriteRawJson($"Users/{userId}/mapInGame", mapJson);
                }
                
                // Đảm bảo LoadDataManager có instance và load user data
                LoadDataManager loadDataManager = FindObjectOfType<LoadDataManager>();
                if (loadDataManager != null)
                {
                    loadDataManager.GetUserIngame();
                }
                else
                {
                    Debug.LogWarning("[FirebaseLoginManager] LoadDataManager instance không tìm thấy, sẽ được tạo khi load scene");
                }
                
                Debug.Log($"[FirebaseLoginManager] Đã tạo user mới với Name='{userIngame.Name}', Gold={userIngame.Gold}");

                // Hiển thị wizard panel để nhập tên, ẩn login và register form
                ShowNameInputWizard();

            }
        });
    }

    public void SignInAccountWithFirebase()
    {
        string email = ipLoginEmail.text;
        string password = ipLoginPassword.text;
        
        // Clear error text trước
        if (loginErrorText != null)
            loginErrorText.text = "";

        // Validate input
        if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
        {
            ShowLoginError("Vui lòng nhập đầy đủ email và mật khẩu");
            return;
        }

        auth.SignInWithEmailAndPasswordAsync(email, password).ContinueWithOnMainThread(task =>
        {
            if (task.IsCanceled)
            {
                string errorMsg = "Đăng nhập bị hủy. Vui lòng thử lại";
                Debug.LogError("Sign in canceled.");
                ShowLoginError(errorMsg);
                return;
            }
            if (task.IsFaulted)
            {
                string errorMsg = GetFirebaseErrorMessage(task.Exception);
                Debug.LogError("Sign in failed: " + task.Exception);
                ShowLoginError(errorMsg);
                return;
            }
            if (task.IsCompleted)
            {
                Debug.Log("User signed in successfully: " + task.Result.User.DisplayName);
                
                // Clear error text khi thành công
                if (loginErrorText != null)
                    loginErrorText.text = "";
                
                FirebaseUser user = task.Result.User;
                
                // QUAN TRỌNG: Update LoadDataManager.firebaseUser ngay sau khi đăng nhập
                LoadDataManager.firebaseUser = user;
                
                // Đảm bảo LoadDataManager có instance và load user data
                LoadDataManager loadDataManager = FindObjectOfType<LoadDataManager>();
                if (loadDataManager != null)
                {
                    loadDataManager.GetUserIngame();
                }
                else
                {
                    Debug.LogWarning("[FirebaseLoginManager] LoadDataManager instance không tìm thấy, sẽ được tạo khi load scene");
                }

                //Chuyển scene sau khi login
                SceneManager.LoadScene("FakeLoading");
            }
        });
    }

    public void SwitchForm()
    {
        loginForm.SetActive(!loginForm.activeSelf);
        registerForm.SetActive(!registerForm.activeSelf);
        
        // Clear error text khi chuyển form
        if (registerErrorText != null)
            registerErrorText.text = "";
        if (loginErrorText != null)
            loginErrorText.text = "";
        if (googleErrorText != null)
            googleErrorText.text = "";
    }

    /// <summary>
    /// Đăng nhập bằng Google
    /// </summary>
    public void SignInWithGoogle()
    {
        // Clear error text trước
        if (googleErrorText != null)
            googleErrorText.text = "";

        Debug.Log("[FirebaseLoginManager] Bắt đầu đăng nhập bằng Google...");

#if UNITY_ANDROID
        SignInWithGoogleAndroid();
#elif UNITY_IOS
        SignInWithGoogleIOS();
#else
        // Web hoặc Editor - dùng OAuth token (cần setup thêm)
        ShowGoogleError("Google Sign-In chỉ hỗ trợ trên Android và iOS. Vui lòng dùng email/password.");
        Debug.LogWarning("[FirebaseLoginManager] Google Sign-In chưa được setup cho platform này");
#endif
    }

#if UNITY_ANDROID
    /// <summary>
    /// Đăng nhập Google trên Android
    /// </summary>
    private void SignInWithGoogleAndroid()
    {
        // Firebase Auth với Google Provider trên Android
        // Cần Google Sign-In SDK hoặc tự implement OAuth
        
        // Cách 1: Dùng Google Sign-In SDK (khuyến nghị)
        // Cài đặt: https://github.com/googlesamples/unity-jar-resolver
        // Hoặc dùng Firebase Unity SDK với Google Sign-In plugin
        
        // Cách 2: Dùng Firebase Auth với Google Provider ID token
        // Cần lấy ID token từ Google Sign-In trước
        
        // Tạm thời: Hiển thị hướng dẫn
        ShowGoogleError("Google Sign-In đang được phát triển. Vui lòng dùng email/password tạm thời.");
        Debug.LogWarning("[FirebaseLoginManager] Google Sign-In Android cần thêm Google Sign-In SDK");
        
        // TODO: Implement Google Sign-In với Firebase Auth
        // Ví dụ code khi có Google Sign-In SDK:
        /*
        GoogleSignIn.Configuration = new GoogleSignInConfiguration
        {
            RequestIdToken = true,
            WebClientId = "YOUR_WEB_CLIENT_ID" // Lấy từ Firebase Console
        };
        
        GoogleSignIn.DefaultInstance.SignIn().ContinueWithOnMainThread(task =>
        {
            if (task.IsFaulted)
            {
                HandleGoogleSignInError(task.Exception);
                return;
            }
            
            string idToken = task.Result.IdToken;
            Credential credential = GoogleAuthProvider.GetCredential(idToken, null);
            
            auth.SignInWithCredentialAsync(credential).ContinueWithOnMainThread(signInTask =>
            {
                if (signInTask.IsFaulted)
                {
                    HandleGoogleSignInError(signInTask.Exception);
                    return;
                }
                
                HandleGoogleSignInSuccess(signInTask.Result.User);
            });
        });
        */
    }
#elif UNITY_IOS
    /// <summary>
    /// Đăng nhập Google trên iOS
    /// </summary>
    private void SignInWithGoogleIOS()
    {
        // Tương tự Android, cần Google Sign-In SDK
        ShowGoogleError("Google Sign-In đang được phát triển. Vui lòng dùng email/password tạm thời.");
        Debug.LogWarning("[FirebaseLoginManager] Google Sign-In iOS cần thêm Google Sign-In SDK");
        
        // TODO: Implement Google Sign-In với Firebase Auth cho iOS
    }
#endif

    /// <summary>
    /// Xử lý sau khi đăng nhập Google thành công (dùng chung cho tất cả platform)
    /// </summary>
    private void HandleGoogleSignInSuccess(FirebaseUser user)
    {
        Debug.Log($"[FirebaseLoginManager] Đăng nhập Google thành công: {user.DisplayName} ({user.Email})");
        
        // Clear error text khi thành công
        if (googleErrorText != null)
            googleErrorText.text = "";

        // QUAN TRỌNG: Update LoadDataManager.firebaseUser
        LoadDataManager.firebaseUser = user;

        // Kiểm tra xem user đã có data trong database chưa
        string userId = user.UserId;
        
        // Check xem user có profile data chưa bằng GetValueAsync
        Firebase.Database.DatabaseReference profileRef = Firebase.Database.FirebaseDatabase.DefaultInstance
            .GetReference($"Users/{userId}/profile");
        
        profileRef.GetValueAsync().ContinueWithOnMainThread(task =>
        {
            if (task.IsFaulted)
            {
                Debug.LogError($"[FirebaseLoginManager] Lỗi khi check profile data: {task.Exception}");
                // Tiếp tục load data dù có lỗi
            }
            else if (task.IsCompleted)
            {
                var snapshot = task.Result;
                if (!snapshot.Exists)
                {
                    // User mới - tạo data mặc định
                    Debug.Log("[FirebaseLoginManager] User mới đăng nhập bằng Google, tạo data mặc định...");
                    
                    Map mapInGame = new Map();
                    User userIngame = new User(user.DisplayName ?? "", 100, 50, mapInGame);

                    // Set thời gian bắt đầu game cho tài khoản mới (luôn bắt đầu từ mùa xuân)
                    userIngame.GameStartTime = DateTimeOffset.UtcNow.ToUnixTimeSeconds();

                    // Lưu profile data
                    var profileData = new Dictionary<string, object>
                    {
                        { "Name", userIngame.Name },
                        { "Gold", userIngame.Gold },
                        { "Diamond", userIngame.Diamond },
                        { "GameStartTime", userIngame.GameStartTime }
                    };
                    databaseManager.WriteObject($"Users/{userId}/profile", profileData);
                    
                    // Lưu mapInGame
                    if (userIngame.mapInGame != null)
                    {
                        string mapJson = JsonConvert.SerializeObject(userIngame.mapInGame);
                        databaseManager.WriteRawJson($"Users/{userId}/mapInGame", mapJson);
                    }
                    
                    Debug.Log($"[FirebaseLoginManager] Đã tạo user mới với Name='{userIngame.Name}', Gold={userIngame.Gold}");
                }
                else
                {
                    Debug.Log("[FirebaseLoginManager] User đã có data, không cần tạo mới");
                }
            }

            // Load user data
            LoadDataManager loadDataManager = FindObjectOfType<LoadDataManager>();
            if (loadDataManager != null)
            {
                loadDataManager.GetUserIngame();
            }
            else
            {
                Debug.LogWarning("[FirebaseLoginManager] LoadDataManager instance không tìm thấy, sẽ được tạo khi load scene");
            }

            // Chuyển scene sau khi login
            SceneManager.LoadScene("FakeLoading");
        });
    }

    /// <summary>
    /// Xử lý lỗi đăng nhập Google
    /// </summary>
    private void HandleGoogleSignInError(System.Exception exception)
    {
        string errorMsg = GetFirebaseErrorMessage(exception);
        Debug.LogError($"[FirebaseLoginManager] Google Sign-In failed: {exception}");
        ShowGoogleError(errorMsg);
    }

    /// <summary>
    /// Hiển thị lỗi Google Sign In trên UI
    /// </summary>
    private void ShowGoogleError(string message)
    {
        if (googleErrorText != null)
        {
            googleErrorText.text = message;
            googleErrorText.color = Color.red;
        }
        else if (loginErrorText != null)
        {
            // Fallback: dùng loginErrorText nếu googleErrorText chưa được gán
            loginErrorText.text = message;
            loginErrorText.color = Color.red;
        }
        else
        {
            Debug.LogWarning("[FirebaseLoginManager] GoogleErrorText và LoginErrorText chưa được gán!");
        }
    }
    
    /// <summary>
    /// Hiển thị lỗi đăng ký trên UI
    /// </summary>
    private void ShowRegisterError(string message)
    {
        if (registerErrorText != null)
        {
            registerErrorText.text = message;
            registerErrorText.color = Color.red;
        }
        else
        {
            Debug.LogWarning("[FirebaseLoginManager] RegisterErrorText chưa được gán!");
        }
    }
    
    /// <summary>
    /// Hiển thị lỗi đăng nhập trên UI
    /// </summary>
    private void ShowLoginError(string message)
    {
        if (loginErrorText != null)
        {
            loginErrorText.text = message;
            loginErrorText.color = Color.red;
        }
        else
        {
            Debug.LogWarning("[FirebaseLoginManager] LoginErrorText chưa được gán!");
        }
    }
    
    /// <summary>
    /// Chuyển đổi lỗi Firebase thành thông báo tiếng Việt dễ hiểu
    /// </summary>
    private string GetFirebaseErrorMessage(System.Exception exception)
    {
        if (exception == null) return "Đã xảy ra lỗi. Vui lòng thử lại";
        
        // Xử lý AggregateException - lấy InnerException
        System.Exception actualException = exception;
        if (exception is System.AggregateException aggregateEx && aggregateEx.InnerExceptions.Count > 0)
        {
            actualException = aggregateEx.InnerExceptions[0];
        }
        
        string errorCode = "";
        FirebaseException firebaseEx = null;
        
        if (actualException is FirebaseException fbEx)
        {
            firebaseEx = fbEx;
            errorCode = fbEx.ErrorCode.ToString();
        }
        
        // Parse error message - lấy từ cả exception và inner exception
        string errorMessage = actualException.Message ?? "";
        if (string.IsNullOrEmpty(errorMessage))
        {
            errorMessage = exception.Message ?? "";
        }
        
        // Chuyển đổi sang chữ thường để so sánh dễ hơn
        string errorMessageLower = errorMessage.ToLower();
        
        // Chuyển đổi các lỗi phổ biến sang tiếng Việt (ngắn gọn, dễ hiểu)
        if (errorMessageLower.Contains("email") && (errorMessageLower.Contains("already in use") || 
            errorMessageLower.Contains("already-in-use") || 
            errorMessageLower.Contains("email_exists") ||
            errorCode == "EmailAlreadyInUse"))
        {
            return "Tài khoản đã tồn tại";
        }
        else if (errorMessageLower.Contains("invalid") && errorMessageLower.Contains("email") ||
                 errorCode == "InvalidEmail")
        {
            return "Email không đúng định dạng";
        }
        else if (errorMessageLower.Contains("weak") && errorMessageLower.Contains("password") ||
                 errorCode == "WeakPassword")
        {
            return "Mật khẩu phải có ít nhất 6 ký tự";
        }
        else if (errorMessageLower.Contains("user") && errorMessageLower.Contains("not found") ||
                 errorCode == "UserNotFound")
        {
            return "Tài khoản không tồn tại";
        }
        else if (errorMessageLower.Contains("wrong") && errorMessageLower.Contains("password") ||
                 errorCode == "WrongPassword")
        {
            return "Mật khẩu không đúng";
        }
        else if (errorMessageLower.Contains("invalid") && errorMessageLower.Contains("credential") ||
                 errorCode == "InvalidCredential")
        {
            return "Email hoặc mật khẩu không đúng";
        }
        else if (errorMessageLower.Contains("too many") || errorMessageLower.Contains("too-many") ||
                 errorCode == "TooManyRequests")
        {
            return "Quá nhiều lần thử. Vui lòng đợi một lúc";
        }
        else if (errorMessageLower.Contains("network") || errorMessageLower.Contains("connection"))
        {
            return "Lỗi kết nối mạng";
        }
        else if (errorMessageLower.Contains("missing") && errorMessageLower.Contains("password") ||
                 errorCode == "MissingPassword")
        {
            return "Vui lòng nhập mật khẩu";
        }
        else if (errorMessageLower.Contains("missing") && errorMessageLower.Contains("email") ||
                 errorCode == "MissingEmail")
        {
            return "Vui lòng nhập email";
        }
        else
        {
            // Trả về thông báo lỗi ngắn gọn
            return "Đã xảy ra lỗi. Vui lòng thử lại";
        }
    }
}
