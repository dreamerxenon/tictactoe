using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CellButton : MonoBehaviour
{
    public int index;
    public GameManager gm;
    public AiGameManager aiGm;
    public TextMeshProUGUI text;
    public TrialsGameManager trialsGm;
    public void PvPOnClick()
    {
        if (gm.board[index] != "" || gm.gameOver) return;

        string symbol = gm.currentPlayer == Player.X ? "X" : "O";
        gm.board[index] = symbol;
        if (symbol == "X")
        {
            text.color = Color.white;
        }
        else
        {
            text.color = Color.yellow;
        }
        
            text.text = symbol;
            gm.ButtonTap();
        
        if (gm != null)
        {
            gm.CheckWin();
            gm.SwitchTurn();
        }
    }

    public void AiOnClick()
    {
        if (aiGm.board[index] != "" || aiGm.gameOver) return;

        string symbol = aiGm.currentPlayer == Player.X ? "X" : "O";
        aiGm.board[index] = symbol;
        if (symbol == "X")
        {
            text.color = Color.white;
        }
        
        
            text.text = symbol;
            aiGm.ButtonTap();

            aiGm.CheckWin();
            aiGm.SwitchTurn();
        
      
    }

    public void TrialsOnClick()
    {
        if (trialsGm.board[index] != "") return;
        if (!trialsGm.playerTurn) return;

        trialsGm.PlayerMove(index);
        text.color = Color.white;
    }

    public void TrialsAiMove()
    {
        text.color = Color.yellow;
    }
}
