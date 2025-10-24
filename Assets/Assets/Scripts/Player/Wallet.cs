// Wallet.cs
using UnityEngine;

public class Wallet : MonoBehaviour {
    public System.Action OnChanged;
    [SerializeField] int gold = 0;
    public int Gold => gold;

    public void SetGold(int v) { gold = Mathf.Max(0, v); OnChanged?.Invoke(); } // dùng khi LOAD
    public bool CanAfford(int price) => gold >= price;
    public bool Spend(int price) { if (gold < price) return false; gold -= price; OnChanged?.Invoke(); return true; }
    public void Add(int amount) { gold += amount; OnChanged?.Invoke(); }
}
