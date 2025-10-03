using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
public class GameManager : MonoBehaviour
{
    public string nextLevel;
    public GameObject gameOverUI; 
    public GameObject winUI;
    public string mainMenuScene = "MainMenu";
    [Header("UI Elements")]
    public TextMeshProUGUI levelText;
    private int maxLevel = 15;

    void Start()
    {
        UpdateLevelText();
    }

    void Update()
    {
        CheckWinCondition();
    }

    public void CheckWinCondition()
    {
        GameObject[] targets = GameObject.FindGameObjectsWithTag("Target");
        if (targets.Length == 0)
        {
            StartCoroutine(ShowWinUIAfterDelay(0.5f));
        }
    }

    public void GameOver()
    {
        gameOverUI.SetActive(true);
        Time.timeScale = 0; 
    }

    private IEnumerator ShowWinUIAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        winUI.SetActive(true);
        if (SceneManager.GetActiveScene().name == $"Level {maxLevel}")
        {
            PlayerPrefs.SetString("CurrentLevel", "Level 1");
        }
        else
        {
            PlayerPrefs.SetString("CurrentLevel", nextLevel);
        }
        PlayerPrefs.Save();
        Time.timeScale = 0;
    }

    public void RestartGame()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void LoadNextLevel()
    {
        Time.timeScale = 1;
        if (string.IsNullOrEmpty(nextLevel))
        {
            Debug.Log("vao");
            SceneManager.LoadScene(mainMenuScene);
        }
        else
        {
            SceneManager.LoadScene(nextLevel);
        }
    }

    public void LoadMainMenu()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(mainMenuScene);
    }

    void UpdateLevelText()
    {
        if (levelText != null)
        {
            string currentLevel = SceneManager.GetActiveScene().name;
            levelText.text = currentLevel;
        }
    }

    void SaveLevelProgress(string levelName)
    {
        PlayerPrefs.SetString("CurrentLevel", levelName);
        PlayerPrefs.Save();
    }
}
