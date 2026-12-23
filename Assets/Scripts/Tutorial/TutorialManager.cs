using System.Collections.Generic;
using UnityEngine;

public class TutorialManager : MonoBehaviour
{
    [SerializeField] private BoardManager boardManager;
    [SerializeField] private TutorialHand tutorialHand;
    [SerializeField] private GameObject skipButton;
    [SerializeField] private TMPro.TMP_Text hint;
    [SerializeField] private bool enableTutorial = true;

    public const string SkipKey = "WildBloom_SkipTutorial";
    private readonly List<Tile> path = new();
    private bool guiding;
    private bool dragging;
    private int attempts;
    private float nextHint;

    public void OnLevelChanged()
    {
        tutorialHand.StopDemo();
        guiding = enableTutorial && GameSession.SelectedLevel == 0 &&
                  PlayerPrefs.GetInt(SkipKey, 0) == 0 &&
                  SaveManager.Instance.GetStars(0) == 0;
        dragging = false;
        attempts = 0;
        nextHint = Time.unscaledTime + 0.25f;
        skipButton.SetActive(guiding);
        hint.text = "Drag from a number to grow flowers";
        hint.gameObject.SetActive(guiding);
    }

    private void Update()
    {
        if (!guiding || dragging || Time.unscaledTime < nextHint)
            return;

        nextHint = float.PositiveInfinity;
        skipButton.SetActive(true);
        hint.gameObject.SetActive(true);
        if (attempts >= 2)
            hint.text = "Start on a 3 and fill its row";
        // Level one has one straight path per row. Prefer an unblocked row.
        NumberTile resetCandidate = null;
        for (int y = 0; y < boardManager.Level.Board.Height; y++)
        {
            if (boardManager.GetCell(new Vector2Int(0, y))?.Tile is not NumberTile start)
                continue;

            path.Clear();
            bool ownTiles = false;
            bool blocked = false;
            for (int x = 1; x < start.TargetSize; x++)
            {
                var tile = boardManager.GetCell(new Vector2Int(x, y))?.Tile;
                if (tile == null) break;
                if (tile.RegionId == start.RegionId)
                    ownTiles = true;
                else if (tile.State != TileState.Empty)
                    blocked = true;
                else
                    path.Add(tile);
            }

            if (ownTiles && (blocked || path.Count > 0))
                resetCandidate = start;
            if (path.Count == start.TargetSize - 1)
            {
                tutorialHand.ShowDemo(start, path);
                return;
            }
        }

        // Tapping a misplaced path's number resets it.
        if (resetCandidate != null)
        {
            hint.text = "Tap the number to clear its path";
            tutorialHand.ShowUndoDemo(resetCandidate);
        }
    }

    public void OnNumberTilePressed()
    {
        if (!guiding) return;
        dragging = true;
        hint.text = "Drag from a number to grow flowers";
        hint.gameObject.SetActive(false);
        tutorialHand.StopDemo();
    }

    public void OnPlayerReleased(bool completed)
    {
        if (!guiding || !dragging) return;
        dragging = false;
        attempts = completed ? 0 : attempts + 1;
        nextHint = Time.unscaledTime + (attempts >= 2 ? 1f : 5f);
        skipButton.SetActive(!completed);
    }

    public void OnDemoFinished() => nextHint = Time.unscaledTime + 5f;

    public void StopGuidance()
    {
        guiding = false;
        hint.gameObject.SetActive(false);
        tutorialHand.StopDemo();
        skipButton.SetActive(false);
    }

    public void SkipTutorial()
    {
        PlayerPrefs.SetInt(SkipKey, 1);
        PlayerPrefs.Save();
        OnboardingLog.Once("tutorial_skipped");
        StopGuidance();
    }
}
