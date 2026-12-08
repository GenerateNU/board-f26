using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;
using System;
using System.Linq;

public class TurnManager : MonoBehaviour
{
    public enum TurnPhase { Player, Enemy }

    [System.Serializable]
    public class PlayerSlot
    {
        public int Number;   // 1-based: Player 1, Player 2, ...
        public string Name;

        public float Score;

        public PlayerSlot(int number)
        {
            Number = number;
            Name = "Player " + number;

            // Carry over the score from earlier levels this run (0 on the first level).
            Score = GameSettings.GetSavedScore(number);
        }
    }

    public const int MinPlayers = 2;
    public const int MaxPlayers = 3;
    private static TurnManager _instance;
    public static TurnManager Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindFirstObjectByType<TurnManager>();

            }
            return _instance;
        }

    }


    [Header("Players")]
    [Tooltip("Players to use when the level is played directly in the editor. " +
    "When started from the Main Menu, the menu's choice is used instead.")]
    [SerializeField, Range(MinPlayers, MaxPlayers)] private int startingPlayers = MinPlayers;

    [Header("UI")]
    [SerializeField] private EndTurnButton turnIndicator;
    [Tooltip("Optional: the Add Player button. It greys out once the game is full.")]
    [SerializeField] private Button addPlayerButton;

    [Header("Game Over")]
    [Tooltip("The GameOver_Canvas prefab (with the GameOverScreen script on its root).")]
    [SerializeField] private GameOverScreen gameOverScreenPrefab;
    // GameOverScreen canvas not properly set up and it seems like it'd be more work to fix it
    // Going to do a bad design thing here since showcase is tomorrow and add extra field
    [SerializeField] private ResultsScreen resultsScreen;

    private readonly List<PlayerSlot> _players = new List<PlayerSlot>();
    private readonly Dictionary<int, FrogUnit> _frogs = new Dictionary<int, FrogUnit>(); // player number -> frog
    private int _currentPlayerIndex;
    private int _startingPlayerIndex;
    private int _frogsSucceeded;
    private bool _started;
    private bool _gameOver;

    public TurnPhase CurrentPhase { get; private set; } = TurnPhase.Player;
    public IReadOnlyList<PlayerSlot> Players => _players;
    public int PlayerCount => _players.Count;
    public bool CanAddPlayer => _players.Count < MaxPlayers;
    public bool IsGameOver => _gameOver;
    public int CurrentPlayerNumber =>
        CurrentPhase == TurnPhase.Player && _players.Count > 0 ? _players[_currentPlayerIndex].Number : 0;

    public bool IsPlayersTurn(int playerNumber) =>
        !_gameOver && CurrentPhase == TurnPhase.Player && CurrentPlayerNumber == playerNumber;

    public string CurrentTurnLabel =>
        CurrentPhase == TurnPhase.Enemy ? "Enemy" : "Player " + CurrentPlayerNumber;

    public event System.Action OnTurnChanged;
    public event System.Action<PlayerSlot> OnPlayerAdded;

    public event System.Action<PlayerSlot> OnGameEnd;

    public event Action SetScores;


    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Debug.LogWarning("Multiple TurnManagers found; destroying the duplicate.");
            Destroy(gameObject);
            return;
        }
        _instance = this;
    }

    private void OnDestroy()
    {
        if (_instance == this) _instance = null;
    }

    private void Start()
    {
        // Use the Main Menu's choice if there was one, otherwise the Inspector value.
        int playerCount = GameSettings.HasPlayerCount ? GameSettings.PlayerCount : startingPlayers;
        playerCount = Mathf.Clamp(playerCount, MinPlayers, MaxPlayers);
        for (int i = 0; i < playerCount; i++) AddPlayer();

        // Frogs for players who aren't in this game get removed.
        RemoveFrogsWithoutPlayers();

        // Frogs pull their player's carried-over score and show it on their player icon.
        SetScores?.Invoke();

        // With no players yet, sit on the enemy turn until someone joins.
        CurrentPhase = _players.Count > 0 ? TurnPhase.Player : TurnPhase.Enemy;
        _startingPlayerIndex = _players.Count > 0 ? UnityEngine.Random.Range(0, _players.Count) : 0;
        _currentPlayerIndex = _startingPlayerIndex;
        _started = true;

        turnIndicator.UpdateButtonLocation();
        Debug.Log("Current Turn: " + CurrentTurnLabel);
        StartCurrentFrogTurn();
    }

    public void AddPlayer()
    {
        if (!CanAddPlayer)
        {
            Debug.Log($"Can't add another player: already at the max of {MaxPlayers}.");
            return;
        }

        var slot = new PlayerSlot(_players.Count + 1);
        _players.Add(slot);
        Debug.Log($"{slot.Name} joined ({_players.Count}/{MaxPlayers}).");

        if (addPlayerButton != null) addPlayerButton.interactable = CanAddPlayer;
        OnPlayerAdded?.Invoke(slot);
    }

    // Instead of a set player count, have it added way dynamically as players join.
    public void RegisterFrog(FrogUnit frog, int playerNumber)
    {
        if (playerNumber < 1 || playerNumber > MaxPlayers)
        {
            Debug.LogWarning($"{frog.name} has player number {playerNumber}; it must be 1-{MaxPlayers}.");
            return;
        }

        // Frog registered after the game started for a player who isn't playing: remove it.
        if (_started && playerNumber > _players.Count)
        {
            frog.RemoveFromGame();
            return;
        }

        if (_frogs.ContainsKey(playerNumber))
            Debug.LogWarning($"Player {playerNumber} already has a frog; replacing it with {frog.name}.");

        _frogs[playerNumber] = frog;

        // If the game is already running and it's this frog's turn, kick its turn off now.
        if (_started && IsPlayersTurn(playerNumber)) frog.StartTurn();
    }

    // Hides frogs whose player number is higher than the number of players in this game.
    private void RemoveFrogsWithoutPlayers()
    {
        var toRemove = new List<int>();
        foreach (var kvp in _frogs)
        {
            if (kvp.Key > _players.Count) toRemove.Add(kvp.Key);
        }

        foreach (int playerNumber in toRemove)
        {
            FrogUnit frog = _frogs[playerNumber];
            _frogs.Remove(playerNumber); // remove first so it doesn't count toward win/loss
            if (frog != null) frog.RemoveFromGame();
        }
    }

    public void UnregisterFrog(FrogUnit frog, int playerNumber, bool frogOutcomePositive)
    {
        if (_frogs.TryGetValue(playerNumber, out var registered) && registered == frog)
        {
            _frogs.Remove(playerNumber);
        }

        if (frogOutcomePositive) { _frogsSucceeded++; }
        if (_frogs.Count == 0)
        {
            this.GameOver(_frogsSucceeded > 0);
        }
    }

    public PlayerSlot GetPlayer(int playerNumber) => _players.Find(p => p.Number == playerNumber);

    // Called by a frog whenever its score changes, so the player's slot stays the source of truth.
    public void SetPlayerScore(int playerNumber, float score)
    {
        PlayerSlot slot = GetPlayer(playerNumber);
        if (slot != null) slot.Score = score;
    }

    // Points this player has earned in this level only (their total minus what they started the level with).
    public float GetScoreEarnedThisLevel(int playerNumber)
    {
        PlayerSlot slot = GetPlayer(playerNumber);
        return slot != null ? slot.Score - GameSettings.GetSavedScore(playerNumber) : 0f;
    }

    // Throws away the points this player earned in this level (e.g. their frog died),
    // keeping the score carried over from earlier levels. Returns the player's new total.
    public float ResetLevelScore(int playerNumber)
    {
        PlayerSlot slot = GetPlayer(playerNumber);
        if (slot == null) return 0f;

        slot.Score = GameSettings.GetSavedScore(playerNumber);
        return slot.Score;
    }

    // Keeps every player's score for the next level. Only done on a win, so
    // restarting a level doesn't keep points earned in the failed attempt.
    private void SaveScoresForNextLevel()
    {
        foreach (PlayerSlot slot in _players) GameSettings.SaveScore(slot.Number, slot.Score);
    }

    PlayerSlot DecideWinner()
    {
        float maxScore = _players.Max(p => p.Score);
        PlayerSlot topPlayer = _players.Find(p => p.Score == maxScore);

        return topPlayer;
    }

    // If any frog makes it to the end count it as a win for now
    public void GameOver(bool won)
    {
        if (_gameOver) return;
        _gameOver = true;
        _frogsSucceeded = 0;
        if (won) SaveScoresForNextLevel();
        PlayerSlot winner = DecideWinner();
        OnGameEnd?.Invoke(winner);

        Debug.Log(won ? "Game Over: won" : "Game Over: lost");

        if (gameOverScreenPrefab != null)
        {
            GameOverScreen gameOverScreen = Instantiate(gameOverScreenPrefab, transform);
            if (!won)
            {
                _ = EndGameSequence(gameOverScreen);
            }
            else
            {
                gameOverScreen.Show(won);
                if (LevelProgression.IsLastLevel)
                {
                    resultsScreen.gameObject.SetActive(true);
                    List<PlayerSlot> sortedPlayers = _players
                        .OrderByDescending(p => p.Score)
                        .ToList();
                    resultsScreen.ShowResults(sortedPlayers);
                }
            }
        }
        else
            Debug.LogWarning("No GameOver_Canvas prefab assigned on TurnManager.");
    }

    private async Task EndGameSequence(GameOverScreen gameOverScreen)
    {
        // Hardcode half a second to let death animations play beforehand (I'm sorry it's showcase I'm so tired)
        await Awaitable.WaitForSecondsAsync(0.5f);
        await VideoPlayer.Instance?.WaitForCurrentVideoToEnd();
        await VideoPlayer.Instance?.PlayVideo(VideoPlayer.VideoType.GameLoss);
        gameOverScreen.GoToMainMenu();
    }

    public FrogUnit GetCurrentFrog()
    {
        if (CurrentPhase != TurnPhase.Player) return null;
        _frogs.TryGetValue(CurrentPlayerNumber, out var frog);
        return frog;
    }

    public List<FrogUnit> GetAllFrogs()
    {
        List<FrogUnit> allFrogs = new List<FrogUnit>();
        foreach (var kvp in _frogs)
        {
            allFrogs.Add(kvp.Value);
        }
        return allFrogs;
    }

    public void AdvanceTurn()
    {
        if (_gameOver) { return; }

        // Never change turns while a frog is still hopping.
        if (InputHandler.Instance != null && InputHandler.Instance.InAnimation) { return; }

        if (_frogs.Count == 0) { return; }
        GetCurrentFrog()?.EndTurn(); // FrogUnit.EndTurn() locks the frog until its next turn

        if (CurrentPhase == TurnPhase.Player)
        {
            AdvanceToNextPlayerOrEnemy();
        }
        else // Enemy
        {
            if (_players.Count > 0)
            {
                CurrentPhase = TurnPhase.Player;
                _currentPlayerIndex = _startingPlayerIndex;
                FindNextAlivePlayer();
            }
            // No players yet: stay on the enemy turn.
        }

        Debug.Log("Current Turn: " + CurrentTurnLabel);

        StartCurrentFrogTurn();
        OnTurnChanged?.Invoke();
    }

    private void AdvanceToNextPlayerOrEnemy()
    {
        for (int i = 0; i < _players.Count; i++)
        {
            _currentPlayerIndex = (_currentPlayerIndex + 1) % _players.Count;
            if (_currentPlayerIndex == _startingPlayerIndex)
            {
                CurrentPhase = TurnPhase.Enemy;
                return;
            }

            if (GetCurrentFrog() != null) return;
        }

        CurrentPhase = TurnPhase.Enemy;
    }

    private void FindNextAlivePlayer()
    {
        for (int i = 0; i < _players.Count; i++)
        {
            if (GetCurrentFrog() != null) return;
            _currentPlayerIndex = (_currentPlayerIndex + 1) % _players.Count;
        }

        CurrentPhase = TurnPhase.Enemy;
    }

    private void StartCurrentFrogTurn()
    {
        GetCurrentFrog()?.StartTurn();
    }
}