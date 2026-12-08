using UnityEngine;
using System.Collections.Generic;
using TMPro;

public class ResultsScreen : MonoBehaviour
{
    [SerializeField]
    private TextMeshProUGUI[] playerNames;
    [SerializeField]
    private TextMeshProUGUI[] playerScores;

    public void ShowResults(List<TurnManager.PlayerSlot> players)
    {
        for (int i = 0; i < players.Count; i++)
        {
            playerNames[i].text = players[i].Name;
            playerScores[i].text = $"{players[i].Score}";
        }

        if (players.Count == 2)
        {
            playerNames[2].text = "";
            playerScores[2].text = "";
        }
    }
}
