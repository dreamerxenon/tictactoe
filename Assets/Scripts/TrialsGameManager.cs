using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class TrialsGameManager : MonoBehaviour
{
    public string[] board = new string[9];
    public int level = 1;
    public int movesAllowed;
    public int movesUsed;
    public TMP_Text levelText;
    public TMP_Text movesText;
    public bool playerTurn = true;
    public CellButton[] cells;
    private bool gameOver;
    private string[] originalBoard;
    public Animator whiteTurn, yellowTurn;
    public GameObject gameOverPanel;
    public GameObject gameWonPanel;
    private int winningIndex;
    public Animator[] winHighlighters;
    public TextMeshProUGUI natureOflossText;
    public GameObject leaderBoardPanel;
    public TMP_Text HighScoreText;
    public AudioSource buttonTap, winAudio, failAudio,highScoreAudio;
    public GameObject blockButtonTapPanel;
    int[,] winPatterns = new int[,]
{
    {0,1,2},{3,4,5},{6,7,8},
    {0,3,6},{1,4,7},{2,5,8},
    {0,4,8},{2,4,6}
};
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
       
    }

    public void StartGame()
    {
        gameOver = false;
        SetMovesForLevel();
        GenerateRealPuzzle();
        UpdateBoardUI();
        UpdateUI();
        playerTurn = true;
       
        whiteTurn.SetTrigger("showText");
        blockButtonTapPanel.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void UpdateUI()
    {
        if (!gameOver)
        {
            levelText.text = level.ToString();
            movesText.text = (movesAllowed - movesUsed).ToString();
        }
    }

    public void PlayerMove(int index)
    {
        board[index] = "X";
        UpdateBoardUI();
        buttonTap.Play();
        movesUsed++;
        UpdateUI();

        OnPlayerMove();

        playerTurn = false;
        if (gameOver) return;


        yellowTurn.SetTrigger("showText1");
        Invoke(nameof(AIMove), 1.3f);
    }

    void AIMove()
    {
        blockButtonTapPanel.SetActive(true);
        if (gameOver) return;
        int move = GetBestMoveForO(board);

        if (move == -1)
        {
            GameOver();
            return;
        }

        board[move] = "O";
        UpdateBoardUI();

        string result = CheckWinner(board);

        if (result == "O")
        {
            winHighlighters[winningIndex].gameObject.SetActive(true);
            natureOflossText.text = "Bot wins";
            Invoke("GameOver", 1f);
            
            return;
        }
        if (gameOver) return;

        whiteTurn.SetTrigger("showText");
        Invoke("RemoveBlockButton", 1f);
        playerTurn = true;
    }


    private void RemoveBlockButton()
    {
        blockButtonTapPanel.SetActive(false);
    }

    void UpdateBoardUI()
    {
        for (int i = 0; i < 9; i++)
        {
            cells[i].text.text = board[i];
        }

        foreach (CellButton cell in cells)
        {
            if (cell.text.text == "X")
                cell.text.color = Color.white;
            else if (cell.text.text == "O")
                cell.text.color = Color.yellow;
            else
                cell.text.color = Color.clear;
        }


        foreach(Animator anim in winHighlighters)
        {
            anim.gameObject.SetActive(false);
        }
    }

    void SetMovesForLevel()
    {
        if (level < 5) movesAllowed = 3;
        else if (level < 12) movesAllowed = 2;
        else movesAllowed = 2;

        movesUsed = 0;
    }

    void GenerateRealPuzzle()
    {
        bool valid = false;

        while (!valid)
        {
            ResetBoard();

            // simulate 2–4 random legal moves
            int steps = Random.Range(2, 5);
            string turn = "X";

            for (int i = 0; i < steps; i++)
            {
                List<int> empty = GetEmptyCells();
                int move = empty[Random.Range(0, empty.Count)];
                board[move] = turn;
                turn = (turn == "X") ? "O" : "X";
            }

            // now test if puzzle is solvable in X moves
            valid = CanPlayerWinInMoves(movesAllowed);
        }
        UpdateBoardUI();
        originalBoard = (string[])board.Clone();

    }


    bool CanPlayerWinInMoves(int maxMoves)
    {
        string[] clone = (string[])board.Clone();
        return Solve(clone, true, maxMoves);
    }


    bool Solve(string[] state, bool playerTurn, int movesLeft)
    {
        string result = CheckWinner(state);

        if (result == "X") return true;   // player wins
        if (result == "O") return false;  // bot wins
        if (result == "Draw") return false;

        if (movesLeft == 0) return false;

        if (playerTurn)
        {
            foreach (int i in GetEmptyCells(state))
            {
                state[i] = "X";
                if (Solve(state, false, movesLeft - 1))
                {
                    state[i] = "";
                    return true;
                }
                state[i] = "";
            }
            return false;
        }
        else
        {
            

            // bot plays optimally (minimax)
            int bestMove = GetBestMoveForO(state);
            if (bestMove == -1) return false;
            state[bestMove] = "O";
            bool resultSolve = Solve(state, true, movesLeft);
            state[bestMove] = "";
            return resultSolve;
        }
    }

    int GetBestMoveForO(string[] state)
    {
        int bestScore = int.MaxValue; // O is minimizing player
        int bestMove = -1;

        foreach (int i in GetEmptyCells(state))
        {
            state[i] = "O";
            int score = MiniScore(state, true); // next turn is X
            state[i] = "";

            if (score < bestScore)
            {
                bestScore = score;
                bestMove = i;
            }
        }

        return bestMove;
    }


    public void OnPlayerMove()
    {
        
        UpdateUI();
        if (CheckWinner(board) == "X")
        {
            ShowGameWonPanel(); gameOver = true;
        }
        else if (movesUsed >= movesAllowed)
        {
            natureOflossText.text = "you have no moves remaining";
            GameOver();
        }
    }

    void ShowGameWonPanel()
    {
        winHighlighters[winningIndex].gameObject.SetActive(true);
        Invoke("GameWonPanel", 1f);
    }

    private void GameWonPanel()
    {
        gameWonPanel.SetActive(true);
        winAudio.Play();
        
        
        Invoke("NextLevel", 3f);
    }
    void NextLevel()
    {
        gameOver = false;
        
        movesUsed = 0;
        level++;
        SetMovesForLevel();
        GenerateRealPuzzle();
        UpdateBoardUI();
        UpdateUI();
        gameWonPanel.SetActive(false);
        HighScoreText.gameObject.SetActive(false);
        playerTurn = true;
        whiteTurn.SetTrigger("showText");
        
    }


    void ResetBoard()
    {
        for (int i = 0; i < 9; i++)
            board[i] = "";
    }

    List<int> GetEmptyCells()
    {
        List<int> empty = new List<int>();
        for (int i = 0; i < 9; i++)
            if (board[i] == "") empty.Add(i);
        return empty;
    }

    List<int> GetEmptyCells(string[] state)
    {
        List<int> empty = new List<int>();
        for (int i = 0; i < 9; i++)
            if (state[i] == "") empty.Add(i);
        return empty;
    }

    string CheckWinner(string[] state)
    {
        
        for (int i = 0; i < 8; i++)
        {
            int a = winPatterns[i, 0];
            int b = winPatterns[i, 1];
            int c = winPatterns[i, 2];

            if (state[a] != "" &&
                state[a] == state[b] &&
                state[b] == state[c])
            {
                winningIndex = i;
                return state[a]; // "X" or "O"
            }
        }

        foreach (string s in state)
            if (s == "") return null;

        return "Draw";
    }

    int MiniScore(string[] state, bool xTurn)
    {
        string result = CheckWinner(state);

        if (result == "X") return 1;   // good for player
        if (result == "O") return -1;  // good for bot
        if (result == "Draw") return 0;

        if (xTurn)
        {
            int best = int.MinValue;
            foreach (int i in GetEmptyCells(state))
            {
                state[i] = "X";
                best = Mathf.Max(best, MiniScore(state, false));
                state[i] = "";
            }
            return best;
        }
        else
        {
            int best = int.MaxValue;
            foreach (int i in GetEmptyCells(state))
            {
                state[i] = "O";
                best = Mathf.Min(best, MiniScore(state, true));
                state[i] = "";
            }
            return best;
        }
    }



    void GameOver()
    {
        int levelReached = level - 1;
        gameOver = true;
        SaveHighScore(levelReached,true);
        gameOverPanel.SetActive(true);
        failAudio.Play();
    }

    void SaveHighScore(int levelReached,bool canShowHighScore)
    {
        
            string playerName = PlayerProfile.Instance.PlayerName;

            bool isHighScore =
                TrialsLeaderboardManager.Instance.AddScore(playerName, levelReached);
        Debug.Log(isHighScore);

        if (isHighScore && canShowHighScore)
        {
            ShowNewHighScoreEffect();

        }
    }

    private void ShowNewHighScoreEffect()
    {
        HighScoreText.gameObject.SetActive(true);
        highScoreAudio.Play();
    }

    public void RetryLevel()
    {
        
        HighScoreText.gameObject.SetActive(false);
        gameOverPanel.SetActive(false);
        level = 1;
        movesUsed = 0;
        StartGame();
        blockButtonTapPanel.SetActive(false);
    }

    public void GoHome()
    {
        SceneManager.LoadScene("home");
        
    }

    public void ShoWLeaderBoardPanel()
    { 
        leaderBoardPanel.SetActive(true);
    }


}
