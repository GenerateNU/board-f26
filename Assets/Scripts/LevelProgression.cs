using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class LevelProgression
{
    // Scene names in level order: index 0 = Level 1, index 1 = Level 2, ...
    // Must match the scene names exactly and all be in Build Settings.
    public static readonly string[] LevelScenes =
    {
        "Level_01",
        "Level_02",
        "Level_03",
        "Level_04",
        "Level_06",
    };

    // Every run starts here (Level 3).
    public const int FirstLevelIndex = 2;

    public const string MainMenuScene = "MainMenu";

    // Levels not played yet this run (indexes into LevelScenes).
    private static readonly List<int> _remaining = new List<int>();
    private static int _currentLevelIndex = -1;
    private static bool _runStarted;

    public static int CurrentLevelNumber => _currentLevelIndex + 1;      // 1-based, for UI
    public static int LevelsLeft => _remaining.Count;
    public static bool IsLastLevel => _runStarted && _remaining.Count == 0;

    // Clears the run when entering Play mode (in case domain reload is turned off).
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics()
    {
        _remaining.Clear();
        _currentLevelIndex = -1;
        _runStarted = false;
        GameSettings.ResetScores();
    }

    public static void StartRun()
    {
        if (SceneFader.IsFading) return; // already starting (e.g. button pressed twice)

        GameSettings.ResetScores(); // a new run starts everyone at 0
        _remaining.Clear();
        for (int i = 0; i < LevelScenes.Length; i++)
        {
            if (i != FirstLevelIndex) _remaining.Add(i);
        }

        _runStarted = true;
        LoadLevel(FirstLevelIndex);
    }

    public static bool LoadNextLevel()
    {
        // A fade is already taking us somewhere (e.g. Next Level double-clicked):
        // don't take another level out of the pool.
        if (SceneFader.IsFading) return true;

        EnsureRunFromCurrentScene();

        if (_remaining.Count == 0)
        {
            Debug.Log("All levels complete!");
            return false;
        }

        int pick = Random.Range(0, _remaining.Count);
        int nextIndex = _remaining[pick];
        _remaining.RemoveAt(pick); // taken out of the pool so it can't come up again

        LoadLevel(nextIndex);
        return true;
    }

    /// <summary>Reloads the level being played. Doesn't change the pool.</summary>
    public static void RestartLevel()
    {
        SceneFader.LoadScene(SceneManager.GetActiveScene().name);
    }

    /// <summary>Ends the run and goes back to the Main Menu.</summary>
    public static void GoToMainMenu(string sceneName = MainMenuScene)
    {
        if (SceneFader.IsFading) return;
        ResetStatics();
        SceneFader.LoadScene(sceneName);
    }

    private static void LoadLevel(int index)
    {
        _currentLevelIndex = index;
        Debug.Log($"Loading Level {index + 1} ({LevelScenes[index]}). Levels left after this: {_remaining.Count}");
        SceneFader.LoadScene(LevelScenes[index]);
    }

    // If you pressed Play directly in a level (no Main Menu), build the pool from
    // whatever level is open so "Next Level" still works while testing.
    private static void EnsureRunFromCurrentScene()
    {
        if (_runStarted) return;

        string active = SceneManager.GetActiveScene().name;
        _currentLevelIndex = System.Array.IndexOf(LevelScenes, active);

        _remaining.Clear();
        for (int i = 0; i < LevelScenes.Length; i++)
        {
            if (i != _currentLevelIndex) _remaining.Add(i);
        }
        _runStarted = true;
    }
}