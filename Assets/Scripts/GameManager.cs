using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    public GameObject keyIcon;
    public bool isGamePaused = false;

    [Header("Game State")]
    public bool hasKey = false;

    [Header("UI - Finish")]
    public GameObject finishPanel;
    public Text infoText;

    [Header("UI - Game Over")]
    public GameObject gameOverPanel;
    public Text gameOverText;

    [Header("Game Objects")]
    public GameObject player;
    public Transform respawnPoint;

    private PlayerHealth playerHealth;
    private PlayerRespawn playerRespawn;

    private void Awake()
    {
        if (instance == null)
            instance = this;
        else
            Destroy(gameObject);
    }

    private void Start()
    {
        if (player != null)
        {
            playerHealth = player.GetComponent<PlayerHealth>();
            playerRespawn = player.GetComponent<PlayerRespawn>();
        }

        if (playerRespawn != null && respawnPoint != null)
        {
            playerRespawn.respawnPoint = respawnPoint;
        }

        if (keyIcon != null)
            keyIcon.SetActive(false);

        if (finishPanel != null)
            finishPanel.SetActive(false);

        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);

        if (infoText != null)
            infoText.text = "";
    }

    public void CollectKey()
    {
        hasKey = true;

        if (keyIcon != null)
            keyIcon.SetActive(true);

        if (infoText != null)
            infoText.text = "Kunci berhasil diambil!";
    }

    public void FinishLevel()
    {
        if (finishPanel != null)
            finishPanel.SetActive(true);

        if (infoText != null)
            infoText.text = "Level Selesai!";

        Time.timeScale = 0f; 
        isGamePaused = true; 
    }

    public void GameOver()
    {
        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);

        if (gameOverText != null)
            gameOverText.text = "Game Over";

        if (infoText != null)
            infoText.text = "";

        Time.timeScale = 0f;
        isGamePaused = true;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f; 

        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
