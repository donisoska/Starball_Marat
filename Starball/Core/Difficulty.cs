namespace Starball;

public enum Difficulty
{
    Easy,
    Normal,
    Hard
}

public static class DifficultyInfo
{
    public static float GetBotSpeed(Difficulty level) => level switch
    {
        Difficulty.Easy => 2.5f,
        Difficulty.Normal => 3.5f,
        Difficulty.Hard => 5f,
        _ => 3.5f
    };

    public static float GetPowerError(Difficulty level) => level switch
    {
        Difficulty.Easy => 0.15f,
        Difficulty.Normal => 0.08f,
        Difficulty.Hard => 0.035f,
        _ => 0.08f
    };

    public static int GetReactionFrames(Difficulty level) => level switch
    {
        Difficulty.Easy => 150,
        Difficulty.Normal => 90,
        Difficulty.Hard => 45,
        _ => 90
    };

    public static float GetDunkChance(Difficulty level) => level switch
    {
        Difficulty.Easy => 0.10f,
        Difficulty.Normal => 0.25f,
        Difficulty.Hard => 0.45f,
        _ => 0.25f
    };

    // average points per 60 seconds (used to simulate bot vs bot matches)
    public static int GetAverageScore(Difficulty level) => level switch
    {
        Difficulty.Easy => 8,
        Difficulty.Normal => 16,
        Difficulty.Hard => 28,
        _ => 16
    };
}
