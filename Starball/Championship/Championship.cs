namespace Starball;

public class Standing
{
    public Standing(string name, bool isHuman, Difficulty level)
    {
        Name = name;
        IsHuman = isHuman;
        Level = level;
    }

    public string Name { get; }
    public bool IsHuman { get; }
    public Difficulty Level { get; }
    public string LevelText => IsHuman ? "Human" : Level.ToString();

    public int Played { get; private set; }
    public int Wins { get; private set; }
    public int Draws { get; private set; }
    public int Losses { get; private set; }
    public int PointsFor { get; private set; }
    public int PointsAgainst { get; private set; }
    public int TablePoints => Wins * 3 + Draws;
    public int PointsDiff => PointsFor - PointsAgainst;

    public void AddResult(int scored, int conceded)
    {
        Played++;
        PointsFor += scored;
        PointsAgainst += conceded;
        if (scored > conceded)
        {
            Wins++;
        }
        else if (scored < conceded)
        {
            Losses++;
        }
        else
        {
            Draws++;
        }
    }
}

public class MatchRecord
{
    public MatchRecord(int roundNumber, int homeIndex, int awayIndex)
    {
        RoundNumber = roundNumber;
        HomeIndex = homeIndex;
        AwayIndex = awayIndex;
    }

    public int RoundNumber { get; }
    public int HomeIndex { get; }
    public int AwayIndex { get; }
    public int HomeScore { get; set; }
    public int AwayScore { get; set; }
    public bool Played { get; set; }
}

public class ChampionshipSeries
{
    public const int RoundCount = 3;

    private static readonly string[] BotNames = { "Bot Alpha", "Bot Beta", "Bot Gamma" };
    private readonly Random _random = new();

    public ChampionshipSeries(string playerName, Difficulty[] botLevels)
    {
        Standings.Add(new Standing(playerName, true, Difficulty.Normal));
        for (int i = 0; i < botLevels.Length && i < BotNames.Length; i++)
        {
            Standings.Add(new Standing(BotNames[i], false, botLevels[i]));
        }

        // round-robin: index 0 is the human player
        int[,] pairs = { { 0, 1 }, { 2, 3 }, { 0, 2 }, { 1, 3 }, { 0, 3 }, { 1, 2 } };
        for (int i = 0; i < pairs.GetLength(0); i++)
        {
            Matches.Add(new MatchRecord(i / 2 + 1, pairs[i, 0], pairs[i, 1]));
        }
    }

    public List<Standing> Standings { get; } = new();
    public List<MatchRecord> Matches { get; } = new();
    public int CurrentRound { get; private set; }
    public bool IsFinished => CurrentRound >= RoundCount;

    public MatchRecord GetPlayerMatch()
    {
        return Matches.First(m => m.RoundNumber == CurrentRound + 1 && m.HomeIndex == 0);
    }

    public void CompleteRound(MatchRecord playerMatch, int homeScore, int awayScore, int roundSeconds)
    {
        ApplyResult(playerMatch, homeScore, awayScore);
        foreach (MatchRecord match in Matches.Where(m => m.RoundNumber == playerMatch.RoundNumber && !m.Played))
        {
            int home = SimulateScore(Standings[match.HomeIndex].Level, roundSeconds);
            int away = SimulateScore(Standings[match.AwayIndex].Level, roundSeconds);
            ApplyResult(match, home, away);
        }
        CurrentRound++;
    }

    public List<Standing> GetSortedStandings()
    {
        return Standings
            .OrderByDescending(s => s.TablePoints)
            .ThenByDescending(s => s.PointsDiff)
            .ThenByDescending(s => s.PointsFor)
            .ToList();
    }

    private void ApplyResult(MatchRecord match, int homeScore, int awayScore)
    {
        match.HomeScore = homeScore;
        match.AwayScore = awayScore;
        match.Played = true;
        Standings[match.HomeIndex].AddResult(homeScore, awayScore);
        Standings[match.AwayIndex].AddResult(awayScore, homeScore);
    }

    private int SimulateScore(Difficulty level, int roundSeconds)
    {
        double average = DifficultyInfo.GetAverageScore(level) * roundSeconds / 60.0;
        double factor = 0.6 + _random.NextDouble() * 0.8;
        return (int)Math.Round(average * factor);
    }
}
