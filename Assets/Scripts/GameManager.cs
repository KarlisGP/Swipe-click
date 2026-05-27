using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public List<GameObject> targets;

    private float spawnRate = 1f;
    private int score;
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI gameOverText;
    public Button restartButton;
    public bool isGameActive;
    public TextMeshProUGUI livesText;
    private int lives;
    
    public GameObject pauseScreen;
    private bool paused;

    public GameObject titleScreen;

    // Update is called once per frame
    void Update()
    {
        // Check if the user has pressed the P key AND the game is running
        if (Input.GetKeyDown(KeyCode.P) && isGameActive)
        {
            ChangePaused();
        }
    }

    public void StartGame(int difficulty)
    {
        spawnRate /= difficulty;
        titleScreen.SetActive(false);
        isGameActive = true;
        
        score = 0;
        lives = 3; // Initialize lives
        UpdateScore(0);
        UpdateLives(0); // Set initial text
        
        StartCoroutine(SpawnTarget());
    }

    // This method handles the pause logic
    void ChangePaused()
    {
        if (!paused)
        {
            paused = true;
            pauseScreen.SetActive(true);
            Time.timeScale = 0; // Freezes the game
        }
        else
        {
            paused = false;
            pauseScreen.SetActive(false);
            Time.timeScale = 1; // Unfreezes the game
        }
    }

    public void UpdateLives(int livesToChange)
    {
        lives += livesToChange;
        livesText.text = "Lives: " + lives;
        if (lives <= 0)
        {
            GameOver();
        }
    }

    public void GameOver()
    {
        isGameActive = false;
        gameOverText.gameObject.SetActive(true);
        restartButton.gameObject.SetActive(true);
    }

    public void RestartGame()
    {
        // Make sure time is flowing normally before restarting
        Time.timeScale = 1;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void UpdateScore(int scoreToAdd)
    {
        score += scoreToAdd;
        scoreText.text = "Score: " + score;
    }

    IEnumerator SpawnTarget()
    {
        while (isGameActive)
        {
            yield return new WaitForSeconds(spawnRate);
            int index = Random.Range(0, targets.Count);
            Instantiate(targets[index]);
        }
    }
}