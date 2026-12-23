using CrazyGames;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameBootstrap : MonoBehaviour
{
    private void Start()
    {
        // Load the puzzle in parallel with the SDK. A blocked CDN must never stall play.
        if (CrazySDK.IsAvailable && !CrazySDK.IsInitialized)
            CrazySDK.Init(OnSdkReady);

        ContinueGame();
    }

    private static void OnSdkReady()
    {
        if (CrazyGamesManager.Instance != null)
            CrazyGamesManager.Instance.SyncGameplay();
    }

    public static void ContinueGame()
    {
        OnboardingLog.Once("game_initialized");
        var database = Resources.Load<LevelDatabase>("Levels/LevelDatabase");
        int count = database.Levels.Count;
        var levels = SaveManager.Instance.Data.Levels;
        int index = 0;
        // Ignore stale unlocks beyond the last playable level, including old level 51 saves.
        while (index + 1 < count && index + 1 < levels.Count && levels[index + 1].Unlocked)
            index++;

        GameSession.SelectedLevel = index;
        bool finished = index == count - 1 && levels[index].Stars > 0;
        SceneManager.LoadScene(finished ? "LevelSelect" : "Game");
    }
}

// Local session diagnostics only. No player IDs or network calls.
internal static class OnboardingLog
{
    private static readonly System.Collections.Generic.HashSet<string> Seen = new();

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void Reset() => Seen.Clear();

    public static void Once(string milestone)
    {
        if (Seen.Add(milestone))
            Debug.Log($"[WildBloom] {milestone} at {Time.realtimeSinceStartup:F2}s");
    }
}
