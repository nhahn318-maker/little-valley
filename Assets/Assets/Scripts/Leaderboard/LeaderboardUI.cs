using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// UI Manager cho bảng xếp hạng
/// </summary>
public class LeaderboardUI : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private GameObject leaderboardPanel;
    [SerializeField] private Transform leaderboardContainer; // Container có Vertical Layout Group
    [SerializeField] private GameObject entryPrefab; // Prefab cho mỗi entry
    [SerializeField] private Button closeButton;
    [SerializeField] private Button refreshButton;

    [Header("Player Rank Display")]
    [SerializeField] private GameObject playerRankPanel;
    [SerializeField] private TextMeshProUGUI playerRankText;
    [SerializeField] private TextMeshProUGUI playerGoldText;
    [SerializeField] private TextMeshProUGUI playerNameText;

    [Header("Loading")]
    [SerializeField] private GameObject loadingPanel;
    [SerializeField] private TextMeshProUGUI loadingText;

    [Header("Empty State")]
    [SerializeField] private GameObject emptyStatePanel;
    [SerializeField] private TextMeshProUGUI emptyStateText;

    [Header("Settings")]
    [SerializeField] private int maxEntriesToShow = 50;
    [SerializeField] private bool autoRefresh = true;
    [SerializeField] private float refreshInterval = 30f; // Refresh mỗi 30 giây

    private List<LeaderboardEntryUI> entryUIs = new List<LeaderboardEntryUI>();
    private LeaderboardManager leaderboardManager;
    private Coroutine refreshCoroutine;

    private void Awake()
    {
        if (leaderboardManager == null)
            leaderboardManager = FindObjectOfType<LeaderboardManager>();

        if (closeButton != null)
            closeButton.onClick.AddListener(CloseLeaderboard);

        if (refreshButton != null)
            refreshButton.onClick.AddListener(RefreshLeaderboard);

        // Ẩn panel mặc định
        if (leaderboardPanel != null)
            leaderboardPanel.SetActive(false);
    }

    private void OnEnable()
    {
        if (autoRefresh && leaderboardPanel != null && leaderboardPanel.activeSelf)
        {
            StartAutoRefresh();
        }
    }

    private void OnDisable()
    {
        StopAutoRefresh();
    }

    /// <summary>
    /// Mở leaderboard panel và load data
    /// </summary>
    public void OpenLeaderboard()
    {
        if (leaderboardPanel != null)
        {
            leaderboardPanel.SetActive(true);
            RefreshLeaderboard();
            
            // Delay một frame để đảm bảo panel đã active trước khi start coroutine
            if (autoRefresh && gameObject.activeInHierarchy)
            {
                StartCoroutine(DelayedStartAutoRefresh());
            }
        }
    }

    /// <summary>
    /// Delay start auto refresh để đảm bảo panel đã active
    /// </summary>
    private IEnumerator DelayedStartAutoRefresh()
    {
        yield return null; // Đợi 1 frame
        StartAutoRefresh();
    }

    /// <summary>
    /// Đóng leaderboard panel
    /// </summary>
    public void CloseLeaderboard()
    {
        if (leaderboardPanel != null)
        {
            leaderboardPanel.SetActive(false);
            StopAutoRefresh();
        }
    }

    /// <summary>
    /// Toggle leaderboard panel
    /// </summary>
    public void ToggleLeaderboard()
    {
        if (leaderboardPanel != null && leaderboardPanel.activeSelf)
            CloseLeaderboard();
        else
            OpenLeaderboard();
    }

    /// <summary>
    /// Refresh leaderboard data từ Firebase
    /// </summary>
    public void RefreshLeaderboard()
    {
        if (leaderboardManager == null)
        {
            Debug.LogWarning("[LeaderboardUI] LeaderboardManager not found!");
            return;
        }

        ShowLoading(true);
        ShowEmptyState(false);

        leaderboardManager.LoadLeaderboard(maxEntriesToShow, (entries) =>
        {
            ShowLoading(false);
            UpdateLeaderboardUI(entries);
            UpdatePlayerRankDisplay();
        });
    }

    /// <summary>
    /// Cập nhật UI với danh sách entries
    /// </summary>
    private void UpdateLeaderboardUI(List<LeaderboardEntry> entries)
    {
        if (entries == null || entries.Count == 0)
        {
            ShowEmptyState(true);
            ClearEntries();
            return;
        }

        ShowEmptyState(false);

        // Đảm bảo có đủ entry UIs
        while (entryUIs.Count < entries.Count)
        {
            CreateEntryUI();
        }

        // Ẩn các entry thừa
        for (int i = entries.Count; i < entryUIs.Count; i++)
        {
            entryUIs[i].gameObject.SetActive(false);
        }

        // Cập nhật data cho mỗi entry
        string currentUserId = LoadDataManager.firebaseUser?.UserId;
        
        for (int i = 0; i < entries.Count; i++)
        {
            bool isCurrentPlayer = currentUserId != null && entries[i].userId == currentUserId;
            entryUIs[i].gameObject.SetActive(true);
            entryUIs[i].Setup(entries[i], i + 1, isCurrentPlayer);
        }
    }

    /// <summary>
    /// Tạo một entry UI mới
    /// </summary>
    private void CreateEntryUI()
    {
        if (entryPrefab == null || leaderboardContainer == null)
        {
            Debug.LogWarning("[LeaderboardUI] Entry prefab or container not assigned!");
            return;
        }

        GameObject entryObj = Instantiate(entryPrefab, leaderboardContainer);
        LeaderboardEntryUI entryUI = entryObj.GetComponent<LeaderboardEntryUI>();
        
        if (entryUI == null)
        {
            entryUI = entryObj.AddComponent<LeaderboardEntryUI>();
        }

        entryUIs.Add(entryUI);
    }

    /// <summary>
    /// Xóa tất cả entries
    /// </summary>
    private void ClearEntries()
    {
        foreach (var entryUI in entryUIs)
        {
            if (entryUI != null)
                entryUI.gameObject.SetActive(false);
        }
    }

    /// <summary>
    /// Cập nhật hiển thị rank của player hiện tại
    /// </summary>
    private void UpdatePlayerRankDisplay()
    {
        if (playerRankPanel == null || LoadDataManager.firebaseUser == null)
            return;

        leaderboardManager.GetPlayerRank((rank) =>
        {
            if (playerRankPanel != null)
                playerRankPanel.SetActive(rank > 0);

            if (playerRankText != null)
            {
                if (rank > 0)
                    playerRankText.text = $"#{rank}";
                else
                    playerRankText.text = "Unranked";
            }

            if (playerGoldText != null && LoadDataManager.userInGame != null)
                playerGoldText.text = LoadDataManager.userInGame.Gold.ToString("N0");

            if (playerNameText != null && LoadDataManager.userInGame != null)
                playerNameText.text = string.IsNullOrEmpty(LoadDataManager.userInGame.Name) 
                    ? "Player" 
                    : LoadDataManager.userInGame.Name;
        });
    }

    /// <summary>
    /// Hiển thị/ẩn loading panel
    /// </summary>
    private void ShowLoading(bool show)
    {
        if (loadingPanel != null)
            loadingPanel.SetActive(show);

        if (loadingText != null && show)
            loadingText.text = "Đang tải bảng xếp hạng...";
    }

    /// <summary>
    /// Hiển thị/ẩn empty state
    /// </summary>
    private void ShowEmptyState(bool show)
    {
        if (emptyStatePanel != null)
            emptyStatePanel.SetActive(show);

        if (emptyStateText != null && show)
            emptyStateText.text = "Chưa có dữ liệu bảng xếp hạng";
    }

    /// <summary>
    /// Bắt đầu auto refresh
    /// </summary>
    private void StartAutoRefresh()
    {
        // Đảm bảo GameObject đang active trước khi start coroutine
        if (!gameObject.activeInHierarchy)
        {
            Debug.LogWarning("[LeaderboardUI] Cannot start auto refresh - GameObject is inactive");
            return;
        }

        StopAutoRefresh();
        refreshCoroutine = StartCoroutine(AutoRefreshCoroutine());
    }

    /// <summary>
    /// Dừng auto refresh
    /// </summary>
    private void StopAutoRefresh()
    {
        if (refreshCoroutine != null)
        {
            StopCoroutine(refreshCoroutine);
            refreshCoroutine = null;
        }
    }

    /// <summary>
    /// Coroutine tự động refresh
    /// </summary>
    private IEnumerator AutoRefreshCoroutine()
    {
        while (leaderboardPanel != null && leaderboardPanel.activeSelf)
        {
            yield return new WaitForSeconds(refreshInterval);
            RefreshLeaderboard();
        }
    }
}

