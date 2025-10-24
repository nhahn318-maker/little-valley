using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UsernameWizard : MonoBehaviour {
    [SerializeField] private GameObject wizardPanel;
    [SerializeField] private Text inputUsername;
    [SerializeField] private Button buttonOK;
    [SerializeField] private FirebaseDatabaseManager databaseManager;

    void Start()
    {
        wizardPanel.SetActive(string.IsNullOrEmpty(LoadDataManager.userInGame.Name));
        buttonOK.onClick.AddListener(SetNewUsername);
    }

    public void SetNewUsername()
    {
        var name = inputUsername.text?.Trim();
        if (string.IsNullOrEmpty(name)) return;

        var uid = LoadDataManager.firebaseUser.UserId;
        LoadDataManager.userInGame.Name = name;
        databaseManager.WriteObject($"Users/{uid}/profile/Name", name);

        wizardPanel.SetActive(false);
    }
}
