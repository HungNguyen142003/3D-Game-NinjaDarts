using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class MainMenuManager : MonoBehaviour
{
    [Header("UI Elements")]
    public TextMeshProUGUI currentLevelText;
    public string maxLevelText = "Max Level";
    private int maxLevel = 15;

    void Start()
    {
        UpdateCurrentLevelText();
    }

    public void PlayGame()
    {
        string currentLevel = PlayerPrefs.GetString("CurrentLevel", "Level 1");
        SceneManager.LoadScene(currentLevel);
    }

    public void QuitGame()
    {
        Application.Quit();
    }

    void UpdateCurrentLevelText()
    {
        if (currentLevelText != null)
        {
            string currentLevel = PlayerPrefs.GetString("CurrentLevel", "Level 1");
            currentLevelText.text = currentLevel;
        }
    }
}
