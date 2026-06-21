using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("UI Elements")]
    public TextMeshProUGUI scoreText;
    public GameObject gameOverPanel;
    public TextMeshProUGUI finalScoreText;

    [Header("Gameplay")]
    public Transform playerTransform;
    private bool isGameOver = false;
    private float highScore = 0f;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        gameOverPanel.SetActive(false);
    }

    void Update()
    {
        if (isGameOver) return;

        if (playerTransform != null && playerTransform.position.z > highScore)
        {
            highScore = playerTransform.position.z;
            scoreText.text = "Score: " + Mathf.FloorToInt(highScore).ToString();
        }

        if (playerTransform != null && playerTransform.position.y < -5f)
        {
            TriggerGameOver();
        }
    }

    public void TriggerGameOver()
    {
        isGameOver = true;
        gameOverPanel.SetActive(true);
        finalScoreText.text = "Final Score: " + Mathf.FloorToInt(highScore).ToString();
        Time.timeScale = 0f; 
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}