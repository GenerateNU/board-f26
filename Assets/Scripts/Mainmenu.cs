using UnityEngine;

public class MainMenu : MonoBehaviour
{
    [Header("Panels")]
    [Tooltip("Optional: the 2/3 player buttons. If empty, PLAY starts with 2 players.")]
    [SerializeField] private GameObject playerSelectPanel;
    [Tooltip("Optional: placeholder How To Play panel.")]
    [SerializeField] private GameObject howToPlayPanel;
    [Tooltip("Optional: placeholder Settings panel (gear).")]
    [SerializeField] private GameObject settingsPanel;

    private void Start()
    {
        CloseAllPanels();
    }

    // PLAY button
    public void OnPlayPressed()
    {
        AudioManager.Instance?.PlayButtonClick();
        if (playerSelectPanel == null)
        {
            SelectPlayers(TurnManager.MinPlayers); // no panel set up yet: just start
            return;
        }
        ShowOnly(playerSelectPanel);
    }

    public void OnPlayAgainPressed()
    {
        AudioManager.Instance?.PlayButtonClick();
        SelectPlayers(TurnManager.Instance.PlayerCount);
    }

    public void OnMainMenuPressed()
    {
        AudioManager.Instance?.PlayButtonClick();
        LevelProgression.GoToMainMenu();
        if (InputHandler.Instance)
        {
            InputHandler.Instance.BlockAnimationSettings = false;
        }
    }

    // HOW TO PLAY button
    public void OnHowToPlayPressed()
    {
        AudioManager.Instance?.PlayButtonClick();
        ShowOnly(howToPlayPanel);
    }

    // Gear button
    public void OnSettingsPressed() 
    { 
        AudioManager.Instance?.PlayButtonClick();
        if (InputHandler.Instance)
        {
            InputHandler.Instance.BlockAnimationSettings = true;
        }
        ShowOnly(settingsPanel); 
    }

    // Back buttons on any panel
    public void CloseAllPanels() 
    {
        //kept playing on boot bc of Start()
        bool wasPanelOpen = (playerSelectPanel != null && playerSelectPanel.activeSelf)
                         || (howToPlayPanel != null && howToPlayPanel.activeSelf)
                         || (settingsPanel != null && settingsPanel.activeSelf);

        if (wasPanelOpen)
        {
            AudioManager.Instance?.PlayButtonClick2();
        }
        ShowOnly(null);
        if (InputHandler.Instance)
        {
            InputHandler.Instance.BlockAnimationSettings = false;
        }
    }

    // 2 / 3 Player
    public void SelectPlayers(int count)
    {
        //this check is here to prevent double playing
        if (playerSelectPanel != null)
        {
            AudioManager.Instance?.PlayButtonClick();
        }
        GameSettings.PlayerCount = Mathf.Clamp(count, TurnManager.MinPlayers, TurnManager.MaxPlayers);
        Debug.Log($"Starting a run with {GameSettings.PlayerCount} player(s).");
        if (InputHandler.Instance)
        {
            InputHandler.Instance.BlockAnimationSettings = false;
        }        
        LevelProgression.StartRun(); // always starts on Level 3, then random unplayed levels
    }

    private void ShowOnly(GameObject panel)
    {
        if (playerSelectPanel != null) playerSelectPanel.SetActive(panel == playerSelectPanel);
        if (howToPlayPanel != null) howToPlayPanel.SetActive(panel == howToPlayPanel);
        if (settingsPanel != null) settingsPanel.SetActive(panel == settingsPanel);
    }
}