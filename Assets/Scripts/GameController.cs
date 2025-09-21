using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class GameController : MonoBehaviour
{
    public static GameController Instance { get; private set; }

    [Header("UI")]
    public TMP_Text scoreText;
    public TMP_Text livesText;
    public TMP_Text roundText;
    public GameObject startPanel;
    public GameObject gameOverPanel;

    [Header("Gameplay")]
    public AppleSpawner appleSpawner; // assign in Inspector
    public int score = 0;
    public int lives = 4;            // requirement: 4 baskets
    public int round = 1;
    public int maxRounds = 4;
    public int applesPerRound = 10;  // change to tune how many apples per round

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        InitializeGame();
    }

    void InitializeGame()
    {
        score = 0;
        lives = 4;
        round = 1;
        UpdateUI();
        if (gameOverPanel) gameOverPanel.SetActive(false);
        if (startPanel) startPanel.SetActive(true);
        Time.timeScale = 0f; // pause until Start button is pressed
        if (appleSpawner) appleSpawner.SetRound(round);
        UpdateRoundText();
    }

    public void StartGame()
    {
        if (startPanel) startPanel.SetActive(false);
        Time.timeScale = 1f;
    }

    public void AddScore(int amount)
    {
        score += amount;
        UpdateUI();

        // progress rounds when player reaches required score
        if (round < maxRounds && score >= round * applesPerRound)
        {
            NextRound();
        }
        else if (round == maxRounds && score >= maxRounds * applesPerRound)
        {
            // finished last round -> end game (success)
            GameOver();
        }
    }

    public void LoseLife()
    {
        lives--;
        UpdateUI();
        if (lives <= 0) GameOver();
    }

    void UpdateUI()
    {
        if (scoreText) scoreText.text = "Score: " + score;
        if (livesText) livesText.text = "Lives: " + lives;
    }

    void UpdateRoundText()
    {
        if (roundText) roundText.text = "Round " + round;
    }

    public void NextRound()
    {
        round++;
        if (round <= maxRounds)
        {
            UpdateRoundText();
            if (appleSpawner) appleSpawner.SetRound(round);
        }
        else
        {
            GameOver();
        }
    }

    public void GameOver()
    {
        if (roundText) roundText.text = "Game Over";
        if (gameOverPanel) gameOverPanel.SetActive(true);
        Time.timeScale = 0f;
    }

    // Hook to Retry/Restart button
    public void Restart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
