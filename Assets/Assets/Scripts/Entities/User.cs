using Newtonsoft.Json;

[System.Serializable]
public class User {
    public string Name;
    public int Gold;
    public int Diamond;
    public Map mapInGame;
    /// <summary>
    /// Thời gian bắt đầu game của tài khoản (Unix timestamp - giây).
    /// Mỗi tài khoản có thời gian riêng, luôn bắt đầu từ mùa xuân (ngày 0).
    /// </summary>
    public long GameStartTime;

    public User() { }

    public User(string name, int gold, int diamond, Map mapInGame)
    {
        this.Name = name;
        this.Gold = gold;
        this.Diamond = diamond;
        this.mapInGame = mapInGame;
        // GameStartTime sẽ được set khi tạo tài khoản mới
        this.GameStartTime = 0;
    }

    public override string ToString()
    {
        return JsonConvert.SerializeObject(this);
    }
}
