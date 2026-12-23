using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [SerializeField] private BoardManager boardManager;
    [SerializeField] private RegionManager regionManager;

    public bool IsGameCompleted { get; private set; }

    private void Awake()
    {
        Instance = this;
    }

    public void InitializeGame()
    {
        regionManager.Build(boardManager);

        MoveManager.Instance.Initialize(regionManager.Regions);

        IsGameCompleted = false;

        // Gameplay is now actually ready for the player.
        if (CrazyGamesManager.Instance != null)
        {
            CrazyGamesManager.Instance.StartGameplay();
        }
    }

    public void CheckWin()
    {
        if (IsGameCompleted)
            return;

        if (!regionManager.AreAllRegionsCompleted())
            return;

        IsGameCompleted = true;
        FindAnyObjectByType<TutorialManager>()?.StopGuidance();
        if (GameSession.SelectedLevel == 0)
            OnboardingLog.Once("level_1_completed");

        int level = LevelManager.Instance.CurrentLevelIndex;
        int stars = MoveManager.Instance.GetStars();
        int moves = MoveManager.Instance.CurrentMoves;

        SaveManager.Instance.SaveResult(level, stars, moves);

        if (LevelManager.Instance.HasNextLevel)
            SaveManager.Instance.UnlockLevel(level + 1);

        CrazyGamesManager.Instance?.StopGameplay();

        UIManager.Instance.ShowLevelComplete();
    }

    public void ResetGame()
    {
        IsGameCompleted = false;

        UIManager.Instance.HideLevelComplete();
    }
}