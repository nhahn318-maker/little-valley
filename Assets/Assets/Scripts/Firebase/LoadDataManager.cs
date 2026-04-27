using Firebase;
using Firebase.Auth;
using Firebase.Database;
using Firebase.Extensions;
using Newtonsoft.Json;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LoadDataManager : MonoBehaviour {
    public static FirebaseUser firebaseUser;
    public static User userInGame;

    private DatabaseReference reference;

    // === Event để HUD và UI lắng nghe ===
    public static event Action<int> OnGoldChanged;
    public static event Action<string> OnNameChanged;
    public static event Action OnUserDataLoaded; // Event khi user data đã load xong



    private void Awake()
    {
        if (FindObjectsOfType<LoadDataManager>().Length > 1)
        {
            Destroy(gameObject);
            return;
        }

        DontDestroyOnLoad(gameObject);

        FirebaseApp app = FirebaseApp.DefaultInstance;
        reference = FirebaseDatabase.DefaultInstance.RootReference;

        firebaseUser = FirebaseAuth.DefaultInstance.CurrentUser;

        GetUserIngame();
    }
    
    private void OnEnable()
    {
        // Update firebaseUser khi scene mới load (quan trọng cho trường hợp đăng ký mới)
        firebaseUser = FirebaseAuth.DefaultInstance.CurrentUser;
        
        // Reload data khi scene mới load (đảm bảo có data mới nhất)
        if (firebaseUser != null)
        {
            StartCoroutine(ReloadDataOnSceneLoad());
        }
    }
    
    private IEnumerator ReloadDataOnSceneLoad()
    {
        // Đợi một frame để đảm bảo scene đã load xong
        yield return null;
        
        // Reload data từ Firebase
        GetUserIngame();
    }

    public void GetUserIngame()
    {
        if (firebaseUser == null)
        {
            Debug.LogWarning("[LoadDataManager] firebaseUser is null, không thể load data");
            return;
        }
        
        reference.Child("Users").Child(firebaseUser.UserId).Child("profile")
        .GetValueAsync().ContinueWithOnMainThread(task => {
            if (task.IsCompleted)
            {
                DataSnapshot snapshot = task.Result;
                if (snapshot.Exists)
                {
                    userInGame = JsonConvert.DeserializeObject<User>(snapshot.GetRawJsonValue());
                    
                    // Nếu tài khoản cũ chưa có GameStartTime, khởi tạo nó (bắt đầu từ mùa xuân)
                    if (userInGame.GameStartTime == 0)
                    {
                        userInGame.GameStartTime = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
                        // Lưu lại GameStartTime lên Firebase
                        reference.Child("Users").Child(firebaseUser.UserId).Child("profile").Child("GameStartTime")
                            .SetValueAsync(userInGame.GameStartTime).ContinueWithOnMainThread(saveTask =>
                            {
                                if (saveTask.IsCompleted)
                                {
                                    Debug.Log($"[LoadDataManager] Đã khởi tạo GameStartTime cho tài khoản cũ: {userInGame.GameStartTime}");
                                }
                                else
                                {
                                    Debug.LogWarning($"[LoadDataManager] Không thể lưu GameStartTime: {saveTask.Exception}");
                                }
                            });
                    }
                }
                else
                {
                    Debug.LogWarning("Profile node not found, tạo mặc định.");
                    userInGame = new User { Name = "", Gold = 0, Diamond = 0 };
                    // Set GameStartTime cho tài khoản mới
                    userInGame.GameStartTime = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
                }
                
                // Bắn event khi data đã load xong
                OnUserDataLoaded?.Invoke();
            }
            else
            {
                Debug.LogError("Failed to read data: " + task.Exception);
                // Vẫn bắn event để UI có thể xử lý
                OnUserDataLoaded?.Invoke();
            }
        });
    }
    
    /// <summary>
    /// Update firebaseUser từ FirebaseAuth (dùng khi đăng ký/đăng nhập mới)
    /// </summary>
    public static void UpdateFirebaseUser()
    {
        firebaseUser = FirebaseAuth.DefaultInstance.CurrentUser;
        if (firebaseUser != null)
        {
            LoadDataManager instance = FindObjectOfType<LoadDataManager>();
            if (instance != null)
            {
                instance.GetUserIngame();
            }
        }
    }


    // === Hàm tiện ích để thay đổi dữ liệu và bắn event ===
    public static void SetName(string newName)
    {
        if (userInGame == null) return;
        userInGame.Name = newName;
        OnNameChanged?.Invoke(userInGame.Name);
    }

    public static void AddGold(int amount)
    {
        if (userInGame == null) return;
        userInGame.Gold += amount;
        OnGoldChanged?.Invoke(userInGame.Gold);
    }

    public static void SetGold(int gold)
    {
        if (userInGame == null) return;
        userInGame.Gold = gold;
        OnGoldChanged?.Invoke(userInGame.Gold);
    }
    public static void RaiseGoldChanged()
    {
        if (userInGame != null)
        {
            OnGoldChanged?.Invoke(userInGame.Gold);
        }
    }

}
