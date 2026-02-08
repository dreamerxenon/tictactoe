using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public enum Player { X, O }

public class GameManager : MonoBehaviour
{
    public string[] board = new string[9]; // "", "X", "O"
    public Player currentPlayer = Player.X;
    public bool gameOver = false;
    public Animator whiteTurn, yellowTurn;
    public GameObject gameOverPanel;
    public TextMeshProUGUI whiteWinsText, yellowWinsText,drawText;
    public Player startingPlayer = Player.X; // who starts the FIRST game
    private Player lastStarter;              // who started previous round
    public Animator[] winHighlighters;
    private string winningString;
    public bool canClickOnButton;
    public GameObject buttonBlockPanel;
    public AudioSource buttonTap,winningAudio;
    int[,] winPatterns = new int[,]
{
    {0,1,2},{3,4,5},{6,7,8},
    {0,3,6},{1,4,7},{2,5,8},
    {0,4,8},{2,4,6}
};
    void Start()
    {
        lastStarter = startingPlayer;
        ResetBoardData();
        CheckPlayerTurn();

    }

    void ResetBoardData()
    {
        for (int i = 0; i < 9; i++)
            board[i] = "";

        gameOver = false;
    }

    private void CheckPlayerTurn()
    {
        if(gameOver) return;
        buttonBlockPanel.SetActive(true);
        if (currentPlayer == Player.X)
        {
            whiteTurn.SetTrigger("showText");
            Invoke("RemoveButtonBlockPanel", 1.5f);
        }
        else
        {
            yellowTurn.SetTrigger("showText1");
            Invoke("RemoveButtonBlockPanel", 1.5f);
        }
        
    }

    private void RemoveButtonBlockPanel()
    {
        buttonBlockPanel.SetActive(false);
    }
    public void ButtonTap()
    {
        buttonTap.Play();
    }

    public void SwitchTurn()
    {
        currentPlayer = (currentPlayer == Player.X) ? Player.O : Player.X;
        CheckPlayerTurn();
        
    }

    public void CheckWin()
    {
        int winningIndex;
        for (int i = 0; i < 8; i++)
        {
            int a = winPatterns[i, 0];
            int b = winPatterns[i, 1];
            int c = winPatterns[i, 2];

            if (board[a] != "" && board[a] == board[b] && board[b] == board[c])
            {
                winningIndex = i;
                winningString = board[a];
                HandleOnWinEvents(winningIndex);
              
                gameOver = true;
                return;
            }
        }

        // Draw
        bool draw = true;
        foreach (string s in board)
            if (s == "") draw = false;

        if (draw)
        {
            Debug.Log("Draw!");
            gameOver = true;
            winningString = "D";
            GameOver();
        }
    }


    private void HandleOnWinEvents(int index)
    {
        winHighlighters[index].gameObject.SetActive(true);
        Invoke("GameOver", 0.5f);
    }

    private void GameOver()
    {
        gameOverPanel.SetActive(true);
        
        if (winningString == "X")
        {
            whiteWinsText.gameObject.SetActive(true);
            yellowWinsText.gameObject.SetActive(false);
            drawText.gameObject.SetActive(false);
            winningAudio.Play();
        }
        else if (winningString == "O")
        {
            yellowWinsText.gameObject.SetActive(true);
            whiteWinsText.gameObject.SetActive(false);
            drawText.gameObject.SetActive(false);
            winningAudio.Play();
        }
        else if(winningString == "D")
        {
            drawText.gameObject.SetActive(true);
            whiteWinsText.gameObject.SetActive(false);
            yellowWinsText.gameObject.SetActive(false);
        }

    }

    public void GoHome()
    {
        SceneManager.LoadScene("home");
    }

    public void PlayAgain()
    {
        gameOverPanel.SetActive(false);
        // Flip starting player
        lastStarter = (lastStarter == Player.X) ? Player.O : Player.X;
        currentPlayer = lastStarter;

        // Clear board data
        ResetBoardData();

        // Clear UI texts
        foreach (CellButton cell in FindObjectsOfType<CellButton>())
        {
            cell.text.text = "";
        }

        foreach(Animator anim in winHighlighters)
        {
            anim.gameObject.SetActive(false);
        }
        CheckPlayerTurn();
    }

}

