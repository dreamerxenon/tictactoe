using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class AiGameManager : MonoBehaviour
{
    public string[] board = new string[9]; // "", "X", "O"
    public Player currentPlayer = Player.X;
    public bool gameOver = false;
    public Player startingPlayer = Player.X; // who starts the FIRST game
    private Player lastStarter;
    public Animator whiteTurn, yellowTurn;
    public GameObject gameOverPanel;
    public TextMeshProUGUI whiteWinsText, yellowWinsText, drawText,difficultyText;
    public CellButton[] cells;
    public Animator[] winHighlighters;
    public GameObject blockButtonTapPanel;
    public AudioSource buttonTap, winAudio, failAudio;
    private string winningString;
    int[,] winPatterns = new int[,]
{
    {0,1,2},{3,4,5},{6,7,8},
    {0,3,6},{1,4,7},{2,5,8},
    {0,4,8},{2,4,6}
};

    private string difficulty;
    void Start()
    {
        lastStarter = startingPlayer;
        ResetBoardData();
        CheckPlayerTurn();
        difficulty = PlayerPrefs.GetString("AIDifficulty", "Easy");
        difficultyText.text = difficulty;
    }

    private void CheckPlayerTurn()
    {
       
        if (gameOver) return;
        if (currentPlayer == Player.X)
        {
            whiteTurn.SetTrigger("showText");
            Invoke("RemoveBlockButton", 1f);
        }
        else
        {
            blockButtonTapPanel.SetActive(true);
            yellowTurn.SetTrigger("showText1");
           
        }
       // 
    }

    private void RemoveBlockButton()
    {
        blockButtonTapPanel.SetActive(false);
    }
   
    public void ButtonTap()
    {
        buttonTap.Play();
    }

    void ResetBoardData()
    {
        for (int i = 0; i < 9; i++)
            board[i] = "";

        gameOver = false;
    }

    public void SwitchTurn()
    {
        currentPlayer = (currentPlayer == Player.X) ? Player.O : Player.X;
        CheckPlayerTurn();
        if ( currentPlayer == Player.O && !gameOver)
        {
            
            Invoke("BotMove", 1.5f);
           
        }
    }


    void BotMove()
    {
        if (difficulty == "Easy")
            EasyMove();
        else if (difficulty == "Medium")
            MediumMove();
        else
            HardMove();

       
    }

    void EasyMove()
    {
        List<int> empty = new List<int>();
        for (int i = 0; i < 9; i++)
            if (board[i] == "") empty.Add(i);

        int rand = empty[Random.Range(0, empty.Count)];
        MakeMove(rand);
    }

    void MediumMove()
    {
        int move = FindWinningMove("O"); // bot win
        if (move == -1)
            move = FindWinningMove("X"); // block player

        if (move == -1)
            EasyMove();
        else
            MakeMove(move);
    }

    int FindWinningMove(string symbol)
    {
        for (int i = 0; i < 8; i++)
        {
            int a = winPatterns[i, 0];
            int b = winPatterns[i, 1];
            int c = winPatterns[i, 2];

            int count = 0;
            int empty = -1;

            if (board[a] == symbol) count++; else if (board[a] == "") empty = a;
            if (board[b] == symbol) count++; else if (board[b] == "") empty = b;
            if (board[c] == symbol) count++; else if (board[c] == "") empty = c;

            if (count == 2 && empty != -1)
                return empty;
        }
        return -1;
    }

    void HardMove()
    {
        int bestScore = int.MinValue;
        int move = -1;

        for (int i = 0; i < 9; i++)
        {
            if (board[i] == "")
            {
                board[i] = "O";
                int score = Minimax(false);
                board[i] = "";

                if (score > bestScore)
                {
                    bestScore = score;
                    move = i;
                }
            }
        }

        MakeMove(move);
    }

    int Minimax(bool isMax)
    {
        string result = CheckWinnerForAI();
        if (result != null)
        {
            if (result == "O") return 10;
            if (result == "X") return -10;
            return 0;
        }

        if (isMax)
        {
            int best = int.MinValue;
            for (int i = 0; i < 9; i++)
            {
                if (board[i] == "")
                {
                    board[i] = "O";
                    best = Mathf.Max(best, Minimax(false));
                    board[i] = "";
                }
            }
            return best;
        }
        else
        {
            int best = int.MaxValue;
            for (int i = 0; i < 9; i++)
            {
                if (board[i] == "")
                {
                    board[i] = "X";
                    best = Mathf.Min(best, Minimax(true));
                    board[i] = "";
                }
            }
            return best;
        }
    }

    void MakeMove(int index)
    {
       
        board[index] = "O";
        cells[index].text.color = Color.yellow;
        cells[index].text.text = "o";
       
        // update button text visually
        CheckWin();
        Invoke("SwitchTurn", .5f);
       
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
            winAudio.Play();
        }
        else if (winningString == "O")
        {
            yellowWinsText.gameObject.SetActive(true);
            whiteWinsText.gameObject.SetActive(false);
            drawText.gameObject.SetActive(false);
            failAudio.Play();
        }
        else if (winningString == "D")
        {
            drawText.gameObject.SetActive(true);
            whiteWinsText.gameObject.SetActive(false);
            yellowWinsText.gameObject.SetActive(false);
        }

    }
    string CheckWinnerForAI()
    {
        for (int i = 0; i < 8; i++)
        {
            int a = winPatterns[i, 0];
            int b = winPatterns[i, 1];
            int c = winPatterns[i, 2];

            if (board[a] != "" && board[a] == board[b] && board[b] == board[c])
            {
                return board[a]; // "X" or "O"
            }
        }

        // Check draw
        bool draw = true;
        for (int i = 0; i < 9; i++)
        {
            if (board[i] == "")
            {
                draw = false;
                break;
            }
        }

        if (draw) return "Draw";

        return null; // Game still going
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
        foreach (Animator anim in winHighlighters)
        {
            anim.gameObject.SetActive(false);
        }
        CheckPlayerTurn();

        if(currentPlayer == Player.O)
        Invoke("BotMove", 0.5f);
      
        
    }
    public void GoHome()
    {
        SceneManager.LoadScene("home");
    }

}

