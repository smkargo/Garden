using UnityEngine;

public class MainMenuUI : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private GameObject settingsPanel;

    private void Start()
    {
        if (settingsPanel != null)
            settingsPanel.SetActive(false);
    }

    public void Play() => GameBootstrap.ContinueGame();

    public void PlayButtonClick() => AudioManager.Instance?.PlayButtonClick();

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