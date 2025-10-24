using Newtonsoft.Json;

[System.Serializable]
public class User {
    public string Name;
    public int Gold;
    public int Diamond;
    public Map mapInGame;

    public User() { }

    public User(string name, int gold, int diamond, Map mapInGame)
    {
        this.Name = name;
        this.Gold = gold;
        this.Diamond = diamond;
        this.mapInGame = mapInGame;
    }

    public override string ToString()
    {
        return JsonConvert.SerializeObject(this);
    }
}
