using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour
{
    private int currentLevelIndex, nextLevelIndex;
    private LevelUI levelUI;

    private void Start()
    {
        currentLevelIndex = SceneManager.GetActiveScene().buildIndex;
        if(currentLevelIndex < SceneManager.sceneCountInBuildSettings - 1)
        {
            nextLevelIndex = currentLevelIndex + 1;
        }
        else
        {
            nextLevelIndex = 0;
        }
        levelUI = FindFirstObjectByType<LevelUI>();
    }

    public void OnLevelComplete()
    {
        SceneManager.LoadScene(nextLevelIndex);
    }

    public void OnPlayerDeath()
    {
        SceneManager.LoadScene(currentLevelIndex);
    }

    public void MainMenu()
    {
        SceneManager.LoadScene(0);
    }

    public void StartGame()
    {
        SceneManager.LoadScene(1);
    }

    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}