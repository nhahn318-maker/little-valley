using System.Collections;
using Firebase.Database;
using UnityEngine;

public class WalletPersistence : MonoBehaviour {
    [SerializeField] private Wallet wallet;
    [SerializeField] private FirebaseDatabaseManager databaseManager;

    const float SAVE_COOLDOWN = 0.3f;
    float nextSaveTime;
    bool pending;

    void Awake()
    {
        if (wallet == null) wallet = FindObjectOfType<Wallet>();
        if (databaseManager == null) databaseManager = FindObjectOfType<FirebaseDatabaseManager>();
    }

    IEnumerator Start()
    {
        yield return new WaitUntil(() => LoadDataManager.firebaseUser != null);
        Hook();
        yield return LoadGoldFromFirebase();
    }

    void OnEnable() { Hook(); }
    void OnDisable() { Unhook(); if (pending) SaveGoldNow(); }
    void OnApplicationPause(bool pause) { if (pause && pending) SaveGoldNow(); }
    void OnApplicationQuit() { if (pending) SaveGoldNow(); }

    void Hook() { if (wallet != null) wallet.OnChanged += SaveDebounced; }
    void Unhook() { if (wallet != null) wallet.OnChanged -= SaveDebounced; }

    void Update()
    {
        if (pending && Time.time >= nextSaveTime)
        {
            pending = false;
            SaveGoldNow();
        }
    }
    void SaveDebounced() { pending = true; nextSaveTime = Time.time + SAVE_COOLDOWN; }

    public void SaveGoldNow()
    {
        var uid = LoadDataManager.firebaseUser?.UserId;
        if (string.IsNullOrEmpty(uid) || wallet == null) return;

        databaseManager.WriteObject($"Users/{uid}/profile/Gold", wallet.Gold);

        // Tự động cập nhật leaderboard khi Gold thay đổi
        if (LeaderboardManager.Instance != null)
        {
            string playerName = LoadDataManager.userInGame?.Name ?? "Player";
            LeaderboardManager.Instance.UpdatePlayerEntry(wallet.Gold, playerName);
        }
    }

    IEnumerator LoadGoldFromFirebase()
    {
        var uid = LoadDataManager.firebaseUser.UserId;
        var task = FirebaseDatabase.DefaultInstance.RootReference
                     .Child("Users").Child(uid).Child("profile").Child("Gold")
                     .GetValueAsync();
        yield return new WaitUntil(() => task.IsCompleted);

        if (task.Exception != null)
        {
            Debug.LogError("[WalletPersistence] Read Gold failed: " + task.Exception);
            yield break;
        }

        var snap = task.Result;
        if (snap != null && snap.Exists && wallet != null)
        {
            int goldVal = 0;
            if (snap.Value is long L) goldVal = (int)L;
            else int.TryParse(snap.Value.ToString(), out goldVal);
            wallet.SetGold(goldVal);
        }
    }
}
