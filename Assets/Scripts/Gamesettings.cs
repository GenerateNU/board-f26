using System.Collections.Generic;

public static class GameSettings
{
    // 0 means "not chosen" (e.g. you pressed Play directly in Level_01 in the editor).
    public static int PlayerCount = 0;

    public static bool HasPlayerCount => PlayerCount > 0;

    // Each player's score carried between levels this run (player number -> score).
    // Saved when a level is won; cleared when a run starts or ends.
    private static readonly Dictionary<int, float> _savedScores = new Dictionary<int, float>();

    public static float GetSavedScore(int playerNumber) =>
        _savedScores.TryGetValue(playerNumber, out float score) ? score : 0f;

    public static void SaveScore(int playerNumber, float score) => _savedScores[playerNumber] = score;

    public static void ResetScores() => _savedScores.Clear();
}
