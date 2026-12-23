using System.Collections.Generic;
using UnityEngine;

public class SaveManager : MonoBehaviour
{
    public static SaveManager Instance;

    private const string SAVE_KEY = "WildBloom_SaveData";

    private SaveData saveData;

    public SaveData Data => saveData;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        Load();
    }

    public void Save()
    {
        if (saveData == null)
            saveData = new SaveData();

        string json = JsonUtility.ToJson(saveData);

        PlayerPrefs.SetString(SAVE_KEY, json);
        PlayerPrefs.Save();
    }

    public void Load()
    {
        if (PlayerPrefs.HasKey(SAVE_KEY))
        {
            string json = PlayerPrefs.GetString(SAVE_KEY);

            if (!string.IsNullOrEmpty(json))
            {
                try
                {
                    saveData = JsonUtility.FromJson<SaveData>(json);
                }
                catch (System.Exception e)
                {
                    Debug.LogWarning(
                        "Could not load save data: " + e.Message
                    );

                    saveData = null;
                }
            }
        }

        if (saveData == null)
            saveData = new SaveData();

        if (saveData.Levels == null)
            saveData.Levels = new List<LevelProgress>();

        for (int i = 0; i < saveData.Levels.Count; i++)
            saveData.Levels[i] ??= new LevelProgress();

        if (saveData.Levels.Count > 0)
            saveData.Levels[0].Unlocked = true;

        if (saveData.Levels.Count == 0)
        {
            saveData.Levels.Add(
                new LevelProgress
                {
                    Unlocked = true
                }
            );

            Save();
        }
    }

    [ContextMenu("Delete Save")]
    public void DeleteSave()
    {
        PlayerPrefs.DeleteKey(SAVE_KEY);
        PlayerPrefs.DeleteKey(TutorialManager.SkipKey);
        PlayerPrefs.Save();

        saveData = new SaveData();

        saveData.Levels.Add(
            new LevelProgress
            {
                Unlocked = true
            }
        );

        Save();

        Debug.Log("WildBloom save deleted.");
    }

    private void EnsureLevelExists(int levelIndex)
    {
        if (levelIndex < 0)
            return;

        while (saveData.Levels.Count <= levelIndex)
        {
            saveData.Levels.Add(new LevelProgress());
        }
    }

    public bool IsUnlocked(int levelIndex)
    {
        if (levelIndex < 0 || levelIndex >= saveData.Levels.Count)
            return false;

        return saveData.Levels[levelIndex].Unlocked;
    }

    public void UnlockLevel(int levelIndex)
    {
        if (levelIndex < 0)
            return;

        EnsureLevelExists(levelIndex);

        saveData.Levels[levelIndex].Unlocked = true;

        Save();
    }

    public int GetStars(int levelIndex)
    {
        if (levelIndex < 0)
            return 0;

        EnsureLevelExists(levelIndex);

        return saveData.Levels[levelIndex].Stars;
    }

    public int GetBestMoves(int levelIndex)
    {
        if (levelIndex < 0)
            return 0;

        EnsureLevelExists(levelIndex);

        return saveData.Levels[levelIndex].BestMoves;
    }

    public void SaveResult(
        int levelIndex,
        int stars,
        int moves
    )
    {
        if (levelIndex < 0)
            return;

        EnsureLevelExists(levelIndex);

        LevelProgress progress =
            saveData.Levels[levelIndex];

        progress.Stars =
            Mathf.Max(progress.Stars, stars);

        if (
            progress.BestMoves == 0 ||
            moves < progress.BestMoves
        )
        {
            progress.BestMoves = moves;
        }

        Save();
    }
}