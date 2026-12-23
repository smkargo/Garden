using System.Collections.Generic;
using UnityEngine;

public class MoveManager : MonoBehaviour
{
    public static MoveManager Instance;

    public int PerfectMoves { get; private set; }
    public int CurrentMoves { get; private set; }

    private void Awake()
    {
        Instance = this;
    }

    public void Initialize(IReadOnlyList<Region> regions)
    {
        CurrentMoves = 0;
        PerfectMoves = CalculatePerfectMoves(regions);
    }

    private int CalculatePerfectMoves(IReadOnlyList<Region> regions)
    {
        int moves = 0;

        foreach (Region region in regions)
        {
            moves += region.TargetSize - 1;
        }

        return moves;
    }

    public void AddMove()
    {
        CurrentMoves++;
    }

    public void ResetMoves()
    {
        CurrentMoves = 0;
    }

  public int GetStars()
{
    // A completed level always receives at least 1 star.
    if (PerfectMoves <= 0)
        return 3;

    float ratio = (float)CurrentMoves / PerfectMoves;

    // Excellent
    if (ratio <= 3f)
        return 3;

    // Good
    if (ratio <= 6f)
        return 2;

    // Completed, but not very efficient
    return 1;
}
}