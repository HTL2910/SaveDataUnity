using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public enum GameType
{
    Moves,
    Time
}
[System.Serializable]
public class EndGameRequirements
{
    public GameType gameType;
    public int counterValue;
}
public class EndGameManager : MonoBehaviour
{
    public EndGameRequirements endGameRequirements;
    public GameObject timeLabel;
    public GameObject movesLabel;
    public GameObject tryAgainPanel;
    public GameObject winGamePanel;
    public TextMeshProUGUI counter;
    public int currentCounterValue;
    private float timeSeconds;
    private ScoreManager scoreManager;
    private Board board;
    private GameManager gameManager;
    private HintManager hintManager;
    private void Start()
    {
        gameManager=GameManager.instance;
        board =FindFirstObjectByType<Board>();
        hintManager = FindFirstObjectByType<HintManager>();
        scoreManager=FindFirstObjectByType<ScoreManager>();
        SetGameType();
        SetUpGame();
    }
    void SetGameType()
    {
        if (board.world != null)
        {
            if (board.level < board.world.levels.Length)
            {
                if (board.world.levels[board.level] != null)
                {
                    endGameRequirements = board.world.levels[board.level].endGameRequirements;
                }
            }
        }
    }
    void SetUpGame()
    {
        currentCounterValue=endGameRequirements.counterValue;
        if(endGameRequirements.gameType == GameType.Moves)
        {
            movesLabel.SetActive(true);
            timeLabel.SetActive(false);
        }
        else
        {
            timeSeconds = 1;
            movesLabel.SetActive(false);
            timeLabel.SetActive(true);
        }
        counter.text = "" + currentCounterValue;
    }
    public void DecreaseCounterValue()
    {
        if (board.currentStates == GameStates.Pause || board.IsGameOver)
        {
            return;
        }

        currentCounterValue--;
        counter.text = "" + currentCounterValue;
        // Chế độ Moves: chưa thua ngay, vì nước cuối vẫn có thể hoàn thành mục tiêu.
        // Board gọi OnBoardSettled() khi combo kết thúc để kiểm tra.
        if (currentCounterValue <= 0 && endGameRequirements.gameType == GameType.Time)
        {
            LoseGame();
        }
    }
    public void OnBoardSettled()
    {
        if (endGameRequirements.gameType == GameType.Moves && currentCounterValue <= 0)
        {
            LoseGame();
        }
    }
    public void LoseGame()
    {
        if (board.IsGameOver)
        {
            return;
        }
        tryAgainPanel.SetActive(true);
        board.currentStates = GameStates.Lose;
        currentCounterValue = 0;
        hintManager.autoPlayToggle.isOn = false;
        counter.text = "" + currentCounterValue;
        FadePanelAnimController fadePanel = FindFirstObjectByType<FadePanelAnimController>();
        fadePanel.GameOver();
    }
    public void WinGame()
    {
        // GoalsManager gọi WinGame cho mỗi dot bị xoá sau khi đủ mục tiêu: chỉ xử lý lần đầu
        if (board.IsGameOver)
        {
            return;
        }
        winGamePanel.SetActive(true);
        board.currentStates= GameStates.Win;
        hintManager.autoPlayToggle.isOn = false;
        currentCounterValue = 0;
        counter.text = "" + currentCounterValue;
       
        int star = scoreManager.indexLevel-1;
        if(gameManager!=null && gameManager.gameData != null)
        {
            if (board.level < gameManager.gameData.levels.Count)
            {
                if(board.level+2>= gameManager.gameData.unclockLevel)
                {
                    gameManager.gameData.unclockLevel = board.level + 2;
                }
                if (gameManager.gameData.levels[board.level] != null)
                {
                    if (gameManager.gameData.levels[board.level].score < scoreManager.score)
                    {
                        gameManager.gameData.levels[board.level].score = scoreManager.score;
                        gameManager.gameData.levels[board.level].stars = star;
                        
                    }
                }
            }
            // Chạy thẳng scene Main không có GameManager thì không lưu (trước đây bị NullReferenceException)
            gameManager.SaveGameData();
        }
    }
    private void Update()
    {
        if (endGameRequirements.gameType == GameType.Time &&currentCounterValue>0)
        {
            timeSeconds -= Time.deltaTime;
            if(timeSeconds<=0)
            {
                DecreaseCounterValue();
                timeSeconds = 1;
            }
        }
    }
    IEnumerator Delay()
    {
        yield return new WaitForSeconds(1f);
    }
}
