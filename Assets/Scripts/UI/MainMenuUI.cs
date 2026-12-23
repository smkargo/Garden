using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuUI : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private GameObject settingsPanel;

    private void Start()
    {
        if (settingsPanel != null)
            settingsPanel.SetActive(false);
    }

    public void Play()
    {
        int levelToPlay = 0;

        // Find the highest continuously unlocked level.
        if (SaveManager.Instance != null)
        {
            for (int i = 0; i < 100; i++)
            {
                if (SaveManager.Instance.IsUnlocked(i))
                {
                    levelToPlay = i;
                }
                else
                {
                    break;
                }
            }
        }

        GameSession.SelectedLevel = levelToPlay;

        // Go directly to the Game scene.
        SceneManager.LoadScene("Game");
    }

    public void Settings()
    {
        if (settingsPanel != null)
            settingsPanel.SetActive(true);
    }

    public void CloseSettings()
    {
        if (settingsPanel != null)
            settingsPanel.SetActive(false);
    }
}