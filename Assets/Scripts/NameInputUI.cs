using TMPro;
using UnityEngine;

public class NameInputUI : MonoBehaviour
{
    public TMP_InputField nameInput;
    public TMP_Text errorText;
    public GameObject panel;

    void Start()
    {
    }

    public void ConfirmName()
    {
        string name = nameInput.text.Trim();

        if (IsValidName(name))
        {
            PlayerProfile.Instance.SetName(name);
            panel.SetActive(false);
            FindFirstObjectByType<TrialsGameManager>().StartGame();
        } else if (!IsValidName(name))
        {
            errorText.gameObject.SetActive(true);
        }
        else if (string.IsNullOrEmpty(name))
        {
            name = "Player";
            PlayerProfile.Instance.SetName(name);
            panel.SetActive(false);
            FindFirstObjectByType<TrialsGameManager>().StartGame();
        }
    }

    bool IsValidName(string name)
    {
        return name.Length >= 3 && name.Length <= 12;
    }
}
