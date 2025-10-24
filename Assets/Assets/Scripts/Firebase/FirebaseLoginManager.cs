using Firebase.Auth;
using Firebase.Extensions;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class FirebaseLoginManager : MonoBehaviour {
    //Đăng ký
    [Header("Register")]
    public InputField ipRegisterEmail;
    public InputField ipRegisterPassword;

    public Button buttonRegister;

    //Đăng nhập
    [Header("Sign In")]
    public InputField ipLoginEmail;
    public InputField ipLoginPassword;

    public Button buttonLogin;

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

        auth.CreateUserWithEmailAndPasswordAsync(email, password).ContinueWithOnMainThread(task =>
        {
            if (task.IsCanceled)
            {
                Debug.LogError("Register canceled.");
                return;
            }
            if (task.IsFaulted)
            {
                Debug.LogError("Register failed: " + task.Exception);
                return;
            }
            if (task.IsCompleted)
            {
                Debug.Log("User registered successfully: ");
                Map mapInGame = new Map();
                User userIngame = new User("", 100, 50, mapInGame);

                FirebaseUser firebaseUser = task.Result.User;
                //Lưu thông tin người dùng vào Firebase Database
                databaseManager.WriteDatabase("Users/" + firebaseUser.UserId, userIngame.ToString());

                SceneManager.LoadScene("FakeLoading");

            }
        });
    }

    public void SignInAccountWithFirebase()
    {
        string email = ipLoginEmail.text;
        string password = ipLoginPassword.text;
        auth.SignInWithEmailAndPasswordAsync(email, password).ContinueWithOnMainThread(task =>
        {
            if (task.IsCanceled)
            {
                Debug.LogError("Sign in canceled.");
                return;
            }
            if (task.IsFaulted)
            {
                Debug.LogError("Sign in failed: " + task.Exception);
                return;
            }
            if (task.IsCompleted)
            {
                Debug.Log("User signed in successfully: " + task.Result.User.DisplayName);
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
    }
}
