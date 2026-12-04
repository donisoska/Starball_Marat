namespace Starball;

public class PlayerProfile
{
    private const int MaxNameLength = 12;
    private const string FileName = "profile_Marat.txt";

    private static readonly int[] RankWins = { 0, 3, 10, 25 };
    private static readonly string[] RankNames = { "Rookie", "Amateur", "Pro", "Legend" };

    public static PlayerProfile Current { get; } = Load();

    public string Name { get; private set; } = "Player";
    public int GamesPlayed { get; private set; }
    public int Wins { get; private set; }
    public int Draws { get; private set; }
    public int Losses { get; private set; }
    public int TotalPoints { get; private set; }
    public int BestScore { get; private set; }
    public int ChampionshipsWon { get; private set; }
    public string LastPlayed { get; private set; } = "-";

    public double WinRate => GamesPlayed == 0 ? 0.0 : 100.0 * Wins / GamesPlayed;

    public int RankIndex
    {
        get
        {
            int index = 0;
            for (int i = 0; i < RankWins.Length; i++)
            {
                if (Wins >= RankWins[i])
                {
                    index = i;
                }
            }
            return index;
        }
    }

    public string RankName => RankNames[RankIndex];
    public bool IsMaxRank => RankIndex == RankNames.Length - 1;
    public string NextRankName => IsMaxRank ? "-" : RankNames[RankIndex + 1];
    public int NextRankWins => IsMaxRank ? 0 : RankWins[RankIndex + 1];

    public int RankProgressPercent
    {
        get
        {
            if (IsMaxRank)
            {
                return 100;
            }
            int from = RankWins[RankIndex];
            int to = NextRankWins;
            return (Wins - from) * 100 / (to - from);
        }
    }

    private static string FilePath => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Starball", FileName);

    public bool TrySetName(string? text, out string error)
    {
        if (!IsNameValid(text, out error))
        {
            return false;
        }
        Name = text!.Trim();
        Save();
        return true;
    }

    private static bool IsNameValid(string? text, out string error)
    {
        string value = (text ?? "").Trim();
        error = "";
        if (value.Length == 0)
        {
            error = "Name cannot be empty.";
            return false;
        }
        if (value.Length > MaxNameLength)
        {
            error = $"Name is too long (max {MaxNameLength}).";
            return false;
        }
        foreach (char c in value)
        {
            if (!(char.IsLetterOrDigit(c) || c == ' ' || c == '_'))
            {
                error = "Use letters, digits, space or _ only.";
                return false;
            }
        }
        return true;
    }

    public void RecordMatch(int myScore, int opponentScore)
    {
        GamesPlayed++;
        TotalPoints += myScore;
        BestScore = Math.Max(BestScore, myScore);
        if (myScore > opponentScore)
        {
            Wins++;
        }
        else if (myScore < opponentScore)
        {
            Losses++;
        }
        else
        {
            Draws++;
        }
        LastPlayed = DateTime.Now.ToString("dd.MM.yyyy HH:mm");
        Save();
    }

    public void RecordChampionshipWin()
    {
        ChampionshipsWon++;
        Save();
    }

    public void ResetStats()
    {
        GamesPlayed = 0;
        Wins = 0;
        Draws = 0;
        Losses = 0;
        TotalPoints = 0;
        BestScore = 0;
        ChampionshipsWon = 0;
        LastPlayed = "-";
        Save();
    }

    private string[] BuildLines()
    {
        return new[]
        {
            $"Name={Name}",
            $"GamesPlayed={GamesPlayed}",
            $"Wins={Wins}",
            $"Draws={Draws}",
            $"Losses={Losses}",
            $"TotalPoints={TotalPoints}",
            $"BestScore={BestScore}",
            $"ChampionshipsWon={ChampionshipsWon}",
            $"LastPlayed={LastPlayed}"
        };
    }

    private void Save()
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(FilePath)!);
            File.WriteAllLines(FilePath, BuildLines());
        }
        catch (IOException)
        {
            // the game keeps working even if the file cannot be written
        }
        catch (UnauthorizedAccessException)
        {
        }
    }

    private static int ParseCount(string value)
    {
        try
        {
            return Math.Max(0, int.Parse(value));
        }
        catch (FormatException)
        {
            return 0;
        }
        catch (OverflowException)
        {
            return 0;
        }
    }

    private void ApplyLine(string key, string value)
    {
        switch (key)
        {
            case "Name": if (IsNameValid(value, out _)) { Name = value.Trim(); } break;
            case "GamesPlayed": GamesPlayed = ParseCount(value); break;
            case "Wins": Wins = ParseCount(value); break;
            case "Draws": Draws = ParseCount(value); break;
            case "Losses": Losses = ParseCount(value); break;
            case "TotalPoints": TotalPoints = ParseCount(value); break;
            case "BestScore": BestScore = ParseCount(value); break;
            case "ChampionshipsWon": ChampionshipsWon = ParseCount(value); break;
            case "LastPlayed": LastPlayed = value; break;
        }
    }

    private void ReadFile()
    {
        if (!File.Exists(FilePath))
        {
            return;
        }
        foreach (string line in File.ReadAllLines(FilePath))
        {
            int separator = line.IndexOf('=');
            if (separator > 0)
            {
                ApplyLine(line.Substring(0, separator), line.Substring(separator + 1));
            }
        }
    }

    private static PlayerProfile Load()
    {
        var profile = new PlayerProfile();
        try
        {
            profile.ReadFile();
        }
        catch (IOException)
        {
        }
        catch (UnauthorizedAccessException)
        {
        }
        return profile;
    }
}
