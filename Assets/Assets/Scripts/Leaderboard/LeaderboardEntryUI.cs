using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Component hiển thị thông tin của một entry trong leaderboard
/// </summary>
public class LeaderboardEntryUI : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private TextMeshProUGUI rankText;
    [SerializeField] private TextMeshProUGUI playerNameText;
    [SerializeField] private TextMeshProUGUI goldText;
    
    [Header("Visual")]
    [SerializeField] private Image backgroundImage;
    [SerializeField] private Color currentPlayerColor = new Color(1f, 0.9f, 0.5f, 0.3f); // Vàng nhạt cho player hiện tại
    [SerializeField] private Color normalColor = Color.white;
    
    [Header("Rank Icons (Optional)")]
    [SerializeField] private GameObject rank1Icon; // 🥇
    [SerializeField] private GameObject rank2Icon; // 🥈
    [SerializeField] private GameObject rank3Icon; // 🥉

    private LeaderboardEntry entry;
    private int rank;

    /// <summary>
    /// Setup UI cho một entry
    /// </summary>
    public void Setup(LeaderboardEntry entryData, int rankIndex, bool isCurrentPlayer = false)
    {
        entry = entryData;
        rank = rankIndex;

        // Hiển thị rank
        if (rankText != null)
        {
            rankText.text = rankIndex.ToString();
        }

        // Hiển thị tên player
        if (playerNameText != null)
        {
            string displayName = string.IsNullOrEmpty(entry.playerName) ? "Unknown" : entry.playerName;
            playerNameText.text = displayName;
        }

        // Hiển thị gold
        if (goldText != null)
        {
            goldText.text = entry.gold.ToString("N0"); // Format với dấu phẩy
        }

        // Highlight nếu là player hiện tại
        if (backgroundImage != null)
        {
            backgroundImage.color = isCurrentPlayer ? currentPlayerColor : normalColor;
        }

        // Hiển thị icon cho top 3
        if (rank1Icon != null) rank1Icon.SetActive(rankIndex == 1);
        if (rank2Icon != null) rank2Icon.SetActive(rankIndex == 2);
        if (rank3Icon != null) rank3Icon.SetActive(rankIndex == 3);
    }

    /// <summary>
    /// Refresh UI với data mới
    /// </summary>
    public void Refresh()
    {
        if (entry != null)
        {
            bool isCurrentPlayer = LoadDataManager.firebaseUser != null && 
                                   entry.userId == LoadDataManager.firebaseUser.UserId;
            Setup(entry, rank, isCurrentPlayer);
        }
    }
}

