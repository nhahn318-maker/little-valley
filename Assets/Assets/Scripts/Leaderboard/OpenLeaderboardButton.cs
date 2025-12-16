using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Script đơn giản để mở leaderboard từ button
/// </summary>
public class OpenLeaderboardButton : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private LeaderboardUI leaderboardUI;
    [SerializeField] private Button button;

    private void Awake()
    {
        if (button == null)
            button = GetComponent<Button>();

        if (button != null)
        {
            button.onClick.AddListener(OnButtonClicked);
        }
    }

    private void Start()
    {
        // Tự động tìm LeaderboardUI nếu chưa được gán
        if (leaderboardUI == null)
            leaderboardUI = FindObjectOfType<LeaderboardUI>();
    }

    private void OnButtonClicked()
    {
        if (leaderboardUI != null)
        {
            leaderboardUI.OpenLeaderboard();
        }
        else
        {
            Debug.LogWarning("[OpenLeaderboardButton] LeaderboardUI not found!");
        }
    }
}

