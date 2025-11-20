using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager instance;
    public Text scoreText;
    public Text highScoreText;

    private int score = 0;
    private int highScore = 0;
    private int baseScore = 0;
    private int sceneStartScore = 0;


    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    private void Start()
    {
        highScore = PlayerPrefs.GetInt("HighScore", 0);
        UpdateUI();
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        scoreText = GameObject.Find("Score")?.GetComponent<Text>();
        highScoreText = GameObject.Find("HighScore")?.GetComponent<Text>();

        sceneStartScore = baseScore;
        score = 0;

        UpdateUI();
    }

    public void AddScore(int amount)
    {
        score += amount;
        UpdateHighScore();

        UpdateUI();
    }

    public void SaveBaseScore()
    {
        baseScore += score;  
        score = 0;           
        sceneStartScore = baseScore;
        UpdateUI();
    }

    public void RestoreSceneStartScore()
    {
        score = 0;
        baseScore = sceneStartScore; 
        UpdateUI();
    }

    public void ResetScore()
    {
        baseScore = 0;
        score = 0;
        sceneStartScore = 0;
        UpdateUI();
    }

    private void UpdateHighScore()
    {
        int totalScore = baseScore + score;
        if (totalScore > highScore)
        {
            highScore = totalScore;
            PlayerPrefs.SetInt("HighScore", highScore);
        }
    }

    private void UpdateUI()
    {
        int displayScore = baseScore + score;
        if (scoreText != null) scoreText.text = "Score: " + displayScore;
        if (highScoreText != null) highScoreText.text = "High Score: " + highScore;
    }

    public int GetTotalScore()
    {
        return baseScore + score;
    }
}