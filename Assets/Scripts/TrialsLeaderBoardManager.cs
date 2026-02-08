using System.Collections.Generic;
using UnityEngine;

public class TrialsLeaderboardManager : MonoBehaviour
{
    public static TrialsLeaderboardManager Instance;

    private const int MAX_ENTRIES = 10;
    private const string SAVE_KEY = "TrialsLeaderboard";

    public List<LeaderboardEntry> entries = new List<LeaderboardEntry>();

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            Load();
        }
        else
        {
            Destroy(gameObject);
        }
        
    }

    public bool AddScore(string playerName, int level)
    {
        playerName = playerName.Trim().ToLower();

        // Determine current highest score BEFORE changes
        int currentHighest =
            entries.Count > 0 ? entries[0].levelReached : -1;

        bool isNewGlobalHighScore = level > currentHighest;

        // Find existing entry
        LeaderboardEntry entry =
            entries.Find(e => e.playerName == playerName);

        // Update or add only if better personal score
        if (entry != null)
        {
            if (level <= entry.levelReached)
                return false;

            entry.levelReached = level;
        }
        else
        {
            entries.Add(new LeaderboardEntry
            {
                playerName = playerName,
                levelReached = level
            });
        }

        // Sort descending
        entries.Sort((a, b) => b.levelReached.CompareTo(a.levelReached));

        // Trim leaderboard
        if (entries.Count > MAX_ENTRIES)
            entries.RemoveRange(MAX_ENTRIES, entries.Count - MAX_ENTRIES);

        Save();
        return isNewGlobalHighScore;
    }





    void Save()
    {
        string json = JsonUtility.ToJson(new Wrapper { list = entries });
        PlayerPrefs.SetString(SAVE_KEY, json);
        PlayerPrefs.Save();
    }

    void Load()
    {
        if (!PlayerPrefs.HasKey(SAVE_KEY)) return;

        string json = PlayerPrefs.GetString(SAVE_KEY);
        entries = JsonUtility.FromJson<Wrapper>(json).list;
    }

    [System.Serializable]
    private class Wrapper
    {
        public List<LeaderboardEntry> list;
    }
}
[System.Serializable]
public class LeaderboardEntry
{
    public string playerName;
    public int levelReached;
}
