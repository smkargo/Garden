using System.Collections;
using UnityEngine;

public class RegionAnimationManager : MonoBehaviour
{
    public static RegionAnimationManager Instance;

    private void Awake()
    {
        Instance = this;
    }

    public void PlayCompleteAnimation(Region region)
    {
        StartCoroutine(BloomRoutine(region));
    }

    private IEnumerator BloomRoutine(Region region)
    {
        AudioManager.Instance.PlayFlower();
        OnboardingLog.Once("first_region_completed");
        for (int i = 0; i < region.Tiles.Count; i++)
        {
            if (!region.IsComplete) yield break;
            region.Tiles[i].Complete(region.FlowerType);
            yield return new WaitForSeconds(0.08f);
        }

        yield return new WaitForSeconds(0.16f);
        GameManager.Instance.CheckWin();
    }
}
