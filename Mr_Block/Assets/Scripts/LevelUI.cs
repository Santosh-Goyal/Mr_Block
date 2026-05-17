using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class LevelUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI levelText;
    [SerializeField] private GameObject levelPanel, gameOverPanel;
    [SerializeField] private int levelNumber = 1;
    [SerializeField] private TextMeshProUGUI gameOverPanelText;

    private void Start()
    {
        gameOverPanel.SetActive(false);
        levelPanel.SetActive(true);
        levelNumber = SceneManager.GetActiveScene().buildIndex + 1;
        UpdateLevelText();
    }

    public void ShowGameWin()
    {
        GameOver();
        gameOverPanelText.text = "Congratulations! You Completed the Level";
        gameOverPanelText.color = Color.green;
    }

    public void ShowGameOver()
    {
        GameOver();
        gameOverPanelText.text = "Game Over! Try Again";
        gameOverPanelText.color = Color.red;
    }

    public void UpdateLevelText()
    {
        levelText.text = "Level: " + levelNumber;
    }

    public void GameOver()
    {
        levelPanel.SetActive(false);
        gameOverPanel.SetActive(true);
    }
}