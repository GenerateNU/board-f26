using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using System;
using System.Collections;
public class GameOverScreen : MonoBehaviour
{
    [SerializeField] private TMP_Text resultText;
    [SerializeField] private string wonMessage = "You Won!";
    [SerializeField] private string lostMessage = "You Died";
    [SerializeField] private string allLevelsDoneMessage = "You beat every level!";

    [Tooltip("Used by the optional Main Menu button.")]
    [SerializeField] private string mainMenuSceneName = "MainMenu";

    [Tooltip("Shown only after a win, while there are levels left.")]
    [SerializeField] private GameObject nextLevelButton;

    [Header("Auto Advance")]
    [Tooltip("After a win, go to the next level by itself (no button press needed).")]
    [SerializeField] private bool autoAdvanceOnWin = true;
    [Tooltip("Seconds to show the win screen before moving on.")]
    [SerializeField] private float autoAdvanceDelay = 2f;

    private bool _leaving; // a button was already pressed; ignore more presses

    public void Show(bool won)
    {
        bool finishedEverything = won && LevelProgression.IsLastLevel;

        if (resultText != null)
            resultText.text = finishedEverything ? allLevelsDoneMessage : (won ? wonMessage : lostMessage);

        if (nextLevelButton != null)
            nextLevelButton.SetActive(won && !finishedEverything);

        gameObject.SetActive(true);

        //if (won && !finishedEverything && autoAdvanceOnWin)
        //    StartCoroutine(AutoAdvance());
    }

    private IEnumerator AutoAdvance()
    {
        // Real time, so it still counts down if the game is paused.
        yield return new WaitForSecondsRealtime(autoAdvanceDelay);
        NextLevel(); // still waits for hops / the "eaten" video, and ignores a second press
    }

    // Hook to the Next Level button: goes to a random level that hasn't been played yet.
    public void NextLevel()
    {
        Leave(() =>
        {
            if (!LevelProgression.LoadNextLevel())
            {
                // Nothing left: every level has been played.
                _leaving = false;
                if (resultText != null) resultText.text = allLevelsDoneMessage;
                if (nextLevelButton != null) nextLevelButton.SetActive(false);
            }
        });
    }

    // Hook to the Restart Level button. Reloads the current level from the start
    // (the player count and the level pool are kept).
    public void RestartLevel()
    {
        Leave(LevelProgression.RestartLevel);
    }

    // Hook to the Main Menu button. Ends the run.
    public void GoToMainMenu()
    {
        Leave(() => LevelProgression.GoToMainMenu(mainMenuSceneName));
    }

    // Waits for hops/enemy moves and the "eaten" video to finish, then runs the action.
    private void Leave(Action action)
    {
        if (_leaving) return;
        _leaving = true;
        StartCoroutine(WaitForAnimations(action));
    }

    private IEnumerator WaitForAnimations(Action action)
    {
        yield return new WaitForEndOfFrame();
        while ((InputHandler.Instance != null && InputHandler.Instance.InAnimation)
            || (VideoPlayer.Instance != null && VideoPlayer.Instance.isVideoOpen))
        {
            yield return null;
        }
        action();
    }
}