using UnityEngine;
using CrazyGames;

public class CrazyGamesManager : MonoBehaviour
{
    public static CrazyGamesManager Instance;

    private bool gameplayStarted;

    private int completedAttempts = 0;
    private const int ATTEMPTS_PER_AD = 4;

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

        CrazySDK.Game.GameplayStart();
    }

    public void StopGameplay()
    {
        if (!gameplayStarted)
            return;

        gameplayStarted = false;

        CrazySDK.Game.GameplayStop();
    }

    public void LevelAttemptCompleted()
    {
        completedAttempts++;

        Debug.Log(
            "Completed attempts: " +
            completedAttempts +
            "/" +
            ATTEMPTS_PER_AD
        );

        if (completedAttempts >= ATTEMPTS_PER_AD)
        {
            completedAttempts = 0;
            ShowMidgameAd();
        }
    }

    private void ShowMidgameAd()
    {
        Debug.Log("Requesting midgame ad...");

        CrazySDK.Ad.RequestAd(
            CrazyAdType.Midgame,
            OnAdStarted,
            OnAdError,
            OnAdFinished
        );
    }

    private void OnAdStarted()
    {
        Debug.Log("Midgame ad started.");
    }

    private void OnAdError(CrazyGames.SdkError error)
    {
        Debug.Log("Midgame ad error: " + error);
    }

    private void OnAdFinished()
    {
        Debug.Log("Midgame ad finished.");
    }
}