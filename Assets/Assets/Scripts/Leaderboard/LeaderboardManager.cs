using Firebase;
using Firebase.Database;
using Firebase.Extensions;
using Newtonsoft.Json;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

/// <summary>
/// Quản lý bảng xếp hạng dựa trên Gold (coin) của players
/// </summary>
public class LeaderboardManager : MonoBehaviour
{
    public static LeaderboardManager Instance { get; private set; }

    private DatabaseReference reference;
    private const string LEADERBOARD_PATH = "Leaderboard";
    private const int MAX_LEADERBOARD_ENTRIES = 100; // Giới hạn số lượng entries

    // Event khi leaderboard được load
    public static event Action<List<LeaderboardEntry>> OnLeaderboardLoaded;
    public static event Action OnLeaderboardUpdated;

    // Cache leaderboard data
    private List<LeaderboardEntry> cachedLeaderboard = new List<LeaderboardEntry>();
    private bool isInitialized = false;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        FirebaseApp app = FirebaseApp.DefaultInstance;
        reference = FirebaseDatabase.DefaultInstance.RootReference;
    }

    private void Start()
    {
        StartCoroutine(WaitForFirebaseUser());
    }

    private IEnumerator WaitForFirebaseUser()
    {
        yield return new WaitUntil(() => LoadDataManager.firebaseUser != null);
        isInitialized = true;
    }

    /// <summary>
    /// Cập nhật entry của player hiện tại vào leaderboard
    /// </summary>
    public void UpdatePlayerEntry(int gold, string playerName = null)
    {
        if (!isInitialized || LoadDataManager.firebaseUser == null)
        {
            Debug.LogWarning("[LeaderboardManager] Chưa sẵn sàng để update leaderboard");
            return;
        }

        string userId = LoadDataManager.firebaseUser.UserId;
        string name = playerName ?? LoadDataManager.userInGame?.Name ?? "Player";

        LeaderboardEntry entry = new LeaderboardEntry(userId, name, gold);

        // Convert LeaderboardEntry to Dictionary for Firebase (Firebase can't serialize custom objects directly)
        Dictionary<string, object> entryDict = new Dictionary<string, object>
        {
            { "userId", entry.userId },
            { "playerName", entry.playerName },
            { "gold", entry.gold },
            { "timestamp", entry.timestamp }
        };

        // Lưu vào Firebase
        reference.Child(LEADERBOARD_PATH).Child(userId)
            .SetValueAsync(entryDict)
            .ContinueWithOnMainThread(task =>
            {
                if (task.IsCompleted)
                {
                    OnLeaderboardUpdated?.Invoke();
                }
                else
                {
                    Debug.LogError($"[LeaderboardManager] Failed to update entry: {task.Exception}");
                }
            });
    }

    /// <summary>
    /// Load leaderboard từ Firebase và sort theo Gold giảm dần
    /// </summary>
    public void LoadLeaderboard(int limit = 50, Action<List<LeaderboardEntry>> callback = null)
    {
        if (!isInitialized)
        {
            Debug.LogWarning("[LeaderboardManager] Chưa sẵn sàng");
            callback?.Invoke(new List<LeaderboardEntry>());
            return;
        }

        // Lấy tất cả entries trước, sau đó sort trong code để đảm bảo lấy đủ dữ liệu
        reference.Child(LEADERBOARD_PATH)
            .GetValueAsync()
            .ContinueWithOnMainThread(task =>
            {
                if (!task.IsCompleted)
                {
                    Debug.LogError($"[LeaderboardManager] Failed to load leaderboard: {task.Exception}");
                    callback?.Invoke(new List<LeaderboardEntry>());
                    return;
                }

                DataSnapshot snapshot = task.Result;
                List<LeaderboardEntry> entries = new List<LeaderboardEntry>();

                if (snapshot.Exists && snapshot.ChildrenCount > 0)
                {
                    foreach (DataSnapshot child in snapshot.Children)
                    {
                        try
                        {
                            string json = child.GetRawJsonValue();
                            LeaderboardEntry entry = JsonConvert.DeserializeObject<LeaderboardEntry>(json);
                            if (entry != null)
                            {
                                entries.Add(entry);
                            }
                        }
                        catch (Exception e)
                        {
                            Debug.LogWarning($"[LeaderboardManager] Failed to parse entry: {e.Message}");
                        }
                    }

                    // Sort theo Gold giảm dần và giới hạn số lượng
                    entries = entries.OrderByDescending(e => e.gold).Take(limit).ToList();

                    // Thêm rank cho mỗi entry (optional, có thể dùng index + 1)
                    cachedLeaderboard = entries;
                    OnLeaderboardLoaded?.Invoke(entries);
                    callback?.Invoke(entries);
                }
                else
                {
                    callback?.Invoke(new List<LeaderboardEntry>());
                }
            });
    }

    /// <summary>
    /// Lấy rank của player hiện tại
    /// </summary>
    public void GetPlayerRank(Action<int> callback)
    {
        if (!isInitialized || LoadDataManager.firebaseUser == null)
        {
            callback?.Invoke(-1);
            return;
        }

        string userId = LoadDataManager.firebaseUser.UserId;

        LoadLeaderboard(MAX_LEADERBOARD_ENTRIES, (entries) =>
        {
            int rank = -1;
            for (int i = 0; i < entries.Count; i++)
            {
                if (entries[i].userId == userId)
                {
                    rank = i + 1; // Rank bắt đầu từ 1
                    break;
                }
            }
            callback?.Invoke(rank);
        });
    }

    /// <summary>
    /// Lấy cached leaderboard (nếu đã load trước đó)
    /// </summary>
    public List<LeaderboardEntry> GetCachedLeaderboard()
    {
        return new List<LeaderboardEntry>(cachedLeaderboard);
    }

    /// <summary>
    /// Subscribe để tự động cập nhật leaderboard khi có thay đổi realtime
    /// </summary>
    public void SubscribeToRealtimeUpdates(Action<List<LeaderboardEntry>> onUpdate)
    {
        if (!isInitialized) return;

        reference.Child(LEADERBOARD_PATH)
            .ValueChanged += (object sender, ValueChangedEventArgs args) =>
            {
                if (args.DatabaseError != null)
                {
                    Debug.LogError($"[LeaderboardManager] Realtime update error: {args.DatabaseError}");
                    return;
                }

                DataSnapshot snapshot = args.Snapshot;
                List<LeaderboardEntry> entries = new List<LeaderboardEntry>();

                if (snapshot.Exists && snapshot.ChildrenCount > 0)
                {
                    foreach (DataSnapshot child in snapshot.Children)
                    {
                        try
                        {
                            string json = child.GetRawJsonValue();
                            LeaderboardEntry entry = JsonConvert.DeserializeObject<LeaderboardEntry>(json);
                            if (entry != null)
                            {
                                entries.Add(entry);
                            }
                        }
                        catch (Exception e)
                        {
                            Debug.LogWarning($"[LeaderboardManager] Failed to parse entry: {e.Message}");
                        }
                    }

                    // Sort theo Gold giảm dần và giới hạn số lượng
                    entries = entries.OrderByDescending(e => e.gold).Take(50).ToList();
                    cachedLeaderboard = entries;
                    onUpdate?.Invoke(entries);
                }
            };
    }
}

