using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance; 
    public TextMeshProUGUI scoreText; 
    private int score = 0;
    private DifficultyManager difficultyManager; 

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    void Start()
    {
        difficultyManager = FindFirstObjectByType<DifficultyManager>(); 
        UpdateScoreText();
    }

    public void AddScore(int amount)
    {
        if (difficultyManager != null && difficultyManager.IsHardMode())
        {
            amount *= 2; 
        }

        score += amount;
        UpdateScoreText();
    }

    public void ResetScore()
    {
        score = 0;
        UpdateScoreText();
    }

    private void UpdateScoreText()
    {
        if (scoreText != null)
            scoreText.text = "Score: " + score;
    }
}
