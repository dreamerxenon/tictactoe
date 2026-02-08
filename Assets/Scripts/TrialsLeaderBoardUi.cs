using TMPro;
using UnityEngine;

public class TrialsLeaderBoardUi : MonoBehaviour
{
    public Transform content;
    public GameObject rowPrefab;
    public GameObject leaderBoardPanel;
    public TextMeshProUGUI emptyText;
    void OnEnable()
    {
        Populate();
    }

    void Populate()
    {
        foreach (Transform child in content)
            Destroy(child.gameObject);

        var entries = TrialsLeaderboardManager.Instance.entries;

        if (entries.Count < 1 ) emptyText.gameObject.SetActive(true);

        for (int i = 0; i < entries.Count; i++)
        {
            emptyText.gameObject.SetActive(false);
            GameObject row = Instantiate(rowPrefab, content);
            row.GetComponentInChildren<TextMeshProUGUI>().text =
                $"{i + 1}. {entries[i].playerName}  —  Level {entries[i].levelReached}";
        }
    }

    public void RemoveLeaderBoardPanel()
    {
        leaderBoardPanel.SetActive(false);
    }

    public void Reload()
    {
        Populate();
    }
}
