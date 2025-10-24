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

    public void GetUserIngame()
    {
        reference.Child("Users").Child(firebaseUser.UserId).Child("profile")
        .GetValueAsync().ContinueWithOnMainThread(task => {
            if (task.IsCompleted)
            {
                DataSnapshot snapshot = task.Result;
                if (snapshot.Exists)
                {
                    userInGame = JsonConvert.DeserializeObject<User>(snapshot.GetRawJsonValue());
                    Debug.Log($"[LoadDataManager] Loaded Name={userInGame.Name}, Gold={userInGame.Gold}, Diamond={userInGame.Diamond}");
                }
                else
                {
                    Debug.LogWarning("Profile node not found, tạo mặc định.");
                    userInGame = new User { Name = "", Gold = 0, Diamond = 0 };
                }
            }
            else
            {
                Debug.LogError("Failed to read data: " + task.Exception);
            }
        });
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
