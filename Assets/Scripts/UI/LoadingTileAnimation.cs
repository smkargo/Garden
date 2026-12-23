using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class LoadingTileAnimation : MonoBehaviour
{
    [Header("Tiles")]
    [SerializeField] private Image[] tiles;

    [Header("Sprites")]
    [SerializeField] private Sprite grassSprite;
    [SerializeField] private Sprite flowerSprite;

    [Header("Animation")]
    [SerializeField] private float delayBetweenTiles = 0.18f;
    [SerializeField] private float delayAfterComplete = 0.35f;

    private Coroutine animationCoroutine;

    private void Start()
    {
        ResetTiles();

        animationCoroutine =
            StartCoroutine(LoadingAnimation());
    }

    private IEnumerator LoadingAnimation()
    {
        while (true)
        {
            // Start with all grass.
            ResetTiles();

            // Change grass → flower from left to right.
            for (int i = 0; i < tiles.Length; i++)
            {
                if (tiles[i] == null)
                    continue;

                tiles[i].sprite = flowerSprite;

                yield return new WaitForSecondsRealtime(
                    delayBetweenTiles
                );
            }

            // Keep all flowers visible briefly.
            yield return new WaitForSecondsRealtime(
                delayAfterComplete
            );
        }
    }

    private void ResetTiles()
    {
        if (tiles == null)
            return;

        foreach (Image tile in tiles)
        {
            if (tile == null)
                continue;

            tile.sprite = grassSprite;
        }
    }

    private void OnDisable()
    {
        if (animationCoroutine != null)
        {
            StopCoroutine(animationCoroutine);
            animationCoroutine = null;
        }
    }
}