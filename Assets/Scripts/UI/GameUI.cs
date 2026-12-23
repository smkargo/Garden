using UnityEngine;
using UnityEngine.SceneManagement;

public class GameUI : MonoBehaviour
{
    [SerializeField] private UnityEngine.UI.Image soundButton;

    private void Start() => RefreshSoundButton();

    private void RefreshSoundButton()
    {
        if (soundButton != null && AudioManager.Instance != null)
            soundButton.color = AudioManager.Instance.Muted ? Color.gray : Color.white;
    }

    public void Home()
    {
        if (CrazyGamesManager.Instance != null)
            CrazyGamesManager.Instance.StopGameplay();

        SceneManager.LoadScene("MainMenu");
    }

    public void Restart()
    {
        LevelManager.Instance.RestartLevel();
    }

    public void Levels()
    {
        if (CrazyGamesManager.Instance != null)
            CrazyGamesManager.Instance.StopGameplay();

        SceneManager.LoadScene("LevelSelect");
    }

    public void ToggleSound()
    {
        if (AudioManager.Instance != null)
            AudioManager.Instance.ToggleMute();
        RefreshSoundButton();
    }
}
