using UnityEngine;

public class PlayerProfile : MonoBehaviour
{
    public static PlayerProfile Instance;

    private const string NAME_KEY = "PlayerName";
    public string PlayerName { get; private set; }

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            LoadName();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void LoadName()
    {
        PlayerName = PlayerPrefs.GetString(NAME_KEY, "");
    }

    public bool HasName()
    {
        return !string.IsNullOrEmpty(PlayerName);
    }

    public void SetName(string name)
    {
        PlayerName = name;
        PlayerPrefs.SetString(NAME_KEY, name);
        PlayerPrefs.Save();
    }
}
