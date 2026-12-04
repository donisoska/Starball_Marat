namespace Starball;

public class MatchSettings
{
    public GameMode Mode { get; set; }
    public int RoundSeconds { get; set; } = 60;
    public Difficulty BotLevel { get; set; } = Difficulty.Normal;
    public string Player1Name { get; set; } = "Player 1";
    public string Player2Name { get; set; } = "Bot";

    // filled in by GameForm when the round ends
    public bool Completed { get; set; }
    public int Score1 { get; set; }
    public int Score2 { get; set; }
}
