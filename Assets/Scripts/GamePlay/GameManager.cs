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

    int level = LevelManager.Instance.CurrentLevelIndex;
    int stars = MoveManager.Instance.GetStars();
    int moves = MoveManager.Instance.CurrentMoves;

    SaveManager.Instance.SaveResult(level, stars, moves);

    SaveManager.Instance.UnlockLevel(level + 1);

    // Count EVERY completed attempt, including replays.
    if (CrazyGamesManager.Instance != null)
    {
        CrazyGamesManager.Instance.LevelAttemptCompleted();
    }

    UIManager.Instance.ShowLevelComplete();
}

    public void ResetGame()
    {
        IsGameCompleted = false;

        UIManager.Instance.HideLevelComplete();
    }
}