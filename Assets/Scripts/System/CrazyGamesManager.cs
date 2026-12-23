using UnityEngine;
using CrazyGames;

public class CrazyGamesManager : MonoBehaviour
{
    public static CrazyGamesManager Instance;

    private bool gameplayStarted;
    private bool reportedGameplay;

    private float activeSeconds;

    private void Update()
    {
        if (!gameplayStarted || !Application.isFocused || Time.timeScale == 0 || activeSeconds >= 60f)
            return;
        activeSeconds += Time.deltaTime;
        if (activeSeconds >= 60f)
            OnboardingLog.Once("play_60_seconds");
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void StartGameplay()
    {
        if (gameplayStarted)
            return;

        gameplayStarted = true;

        if (GameSession.SelectedLevel < 3)
            OnboardingLog.Once(GameSession.SelectedLevel == 0 ? "level_1_ready" :
                GameSession.SelectedLevel == 1 ? "level_2_started" : "level_3_started");
        SyncGameplay();
    }

    public void StopGameplay()
    {
        if (!gameplayStarted)
            return;

        gameplayStarted = false;

        SyncGameplay();
    }

    public void SyncGameplay()
    {
        if (!CrazySDK.IsInitialized || reportedGameplay == gameplayStarted)
            return;

        if (gameplayStarted)
            CrazySDK.Game.GameplayStart();
        else
            CrazySDK.Game.GameplayStop();

        reportedGameplay = gameplayStarted;
    }
}
