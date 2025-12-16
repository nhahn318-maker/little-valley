using Newtonsoft.Json;

/// <summary>
/// Class đại diện cho một entry trong bảng xếp hạng
/// </summary>
[System.Serializable]
public class LeaderboardEntry
{
    public string userId;
    public string playerName;
    public int gold;
    public long timestamp; // Thời gian cập nhật lần cuối

    public LeaderboardEntry() { }

    public LeaderboardEntry(string userId, string playerName, int gold)
    {
        this.userId = userId;
        this.playerName = playerName;
        this.gold = gold;
        this.timestamp = System.DateTimeOffset.UtcNow.ToUnixTimeSeconds();
    }

    public override string ToString()
    {
        return JsonConvert.SerializeObject(this);
    }
}

