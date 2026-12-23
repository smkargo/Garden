using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance;

    [SerializeField] private BoardManager boardManager;
    [SerializeField] private LevelDatabase levelDatabase;

    public int CurrentLevelIndex { get; private set; }
    public bool HasNextLevel => CurrentLevelIndex + 1 < levelDatabase.Levels.Count;

    private void Awake() => Instance = this;

    private void Start() => LoadLevel(GameSession.SelectedLevel);

    public void LoadLevel(int index)
    {
        if (index < 0 || index >= levelDatabase.Levels.Count)
            return;

        CurrentLevelIndex = index;
        GameSession.SelectedLevel = index;
        CrazyGamesManager.Instance?.StopGameplay();
        RegionAnimationManager.Instance.StopAllCoroutines();
        GameManager.Instance.ResetGame();
        boardManager.LoadLevel(levelDatabase.Levels[index]);
        FindAnyObjectByType<TutorialManager>()?.OnLevelChanged();
    }

    public void RestartLevel() => LoadLevel(CurrentLevelIndex);

    public void LoadNextLevel()
    {
        if (HasNextLevel)
            LoadLevel(CurrentLevelIndex + 1);
        else
            SceneManager.LoadScene("LevelSelect");
    }
}
