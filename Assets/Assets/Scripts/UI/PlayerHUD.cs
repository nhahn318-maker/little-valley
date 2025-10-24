using TMPro;
using UnityEngine;

public class PlayerHUD : MonoBehaviour {
    [SerializeField] private TMP_Text usernameText;
    [SerializeField] private TMP_Text goldText;

    void OnEnable()
    {
        LoadDataManager.OnGoldChanged += UpdateGold;
        LoadDataManager.OnNameChanged += UpdateName;

        RefreshUI(); // ép hiển thị cả khi userInGame còn null
    }

    void OnDisable()
    {
        LoadDataManager.OnGoldChanged -= UpdateGold;
        LoadDataManager.OnNameChanged -= UpdateName;
    }

    void UpdateName(string newName)
    {
        usernameText.text = string.IsNullOrEmpty(newName) ? "NoName" : newName;
    }

    void UpdateGold(int newGold)
    {
        goldText.text = newGold.ToString("N0");
    }
    void RefreshUI()
    {
        if (LoadDataManager.userInGame != null)
        {
            UpdateName(LoadDataManager.userInGame.Name);
            UpdateGold(LoadDataManager.userInGame.Gold);
        }
        else
        {
            Debug.Log("[HUD] userInGame chưa load xong");
        }
    }

}
