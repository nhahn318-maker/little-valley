using Firebase;
using Firebase.Auth;
using Firebase.Extensions;
using Newtonsoft.Json;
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

        ipLoginEmail.text = "nhan@gmail.com";
        ipLoginPassword.text = "123456";

        databaseManager = GetComponent<FirebaseDatabaseManager>();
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
                
                // Lưu thông tin người dùng vào Firebase Database
                // Lưu vào profile để khớp với cách LoadDataManager load data
                string userId = firebaseUser.UserId;
                
                // Lưu profile data (Name, Gold, Diamond)
                var profileData = new Dictionary<string, object>
                {
                    { "Name", userIngame.Name },
                    { "Gold", userIngame.Gold },
                    { "Diamond", userIngame.Diamond }
                };
                databaseManager.WriteObject($"Users/{userId}/profile", profileData);
                
                // Lưu mapInGame riêng (nếu cần)
                if (userIngame.mapInGame != null)
                {
                    string mapJson = JsonConvert.SerializeObject(userIngame.mapInGame);
                    databaseManager.WriteRawJson($"Users/{userId}/mapInGame", mapJson);
                }
                
                Debug.Log($"[FirebaseLoginManager] Đã tạo user mới với Name='{userIngame.Name}', Gold={userIngame.Gold}");

                SceneManager.LoadScene("FakeLoading");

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
