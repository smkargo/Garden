using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelCompleteButton : MonoBehaviour
{
    public void RetryLevel()
    {
        LevelManager.Instance.RestartLevel();
    }

    public void NextLevel()
    {
        LevelManager.Instance.LoadNextLevel();
    }
    public void LevelSelect()
    {
        if (CrazyGamesManager.Instance != null)
            CrazyGamesManager.Instance.StopGameplay();

        SceneManager.LoadScene("LevelSelect");
    }
}