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
        if (playerSelectPanel == null)
        {
            SelectPlayers(TurnManager.MinPlayers); // no panel set up yet: just start
            return;
        }
        ShowOnly(playerSelectPanel);
    }

    public void OnPlayAgainPressed()
    {
        SelectPlayers(TurnManager.Instance.PlayerCount);
    }

    public void OnMainMenuPressed()
    {
        LevelProgression.GoToMainMenu();
        if (InputHandler.Instance)
        {
            InputHandler.Instance.BlockAnimationSettings = false;
        }
    }

    // HOW TO PLAY button
    public void OnHowToPlayPressed() => ShowOnly(howToPlayPanel);

    // Gear button
    public void OnSettingsPressed() 
    { 
        if (InputHandler.Instance)
        {
            InputHandler.Instance.BlockAnimationSettings = true;
        }
        ShowOnly(settingsPanel); 
    }

    // Back buttons on any panel
    public void CloseAllPanels() 
    {
        ShowOnly(null);
        if (InputHandler.Instance)
        {
            InputHandler.Instance.BlockAnimationSettings = false;
        }
    }

    // 2 / 3 Player
    public void SelectPlayers(int count)
    {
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