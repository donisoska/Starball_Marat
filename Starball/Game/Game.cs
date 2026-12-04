using System.Diagnostics;

namespace Starball;

// All state of the game lives in static fields of this class.
public static partial class Game
{
    public const int MinRoundSeconds = 10;
    public const int MaxRoundSeconds = 300;
    private const int FrameMilliseconds = 16;

    private static readonly Stopwatch Clock = new();

    public static readonly List<PlayerState> Players = new();
    public static readonly Ball GameBall = new();
    public static readonly Random Rng = new();
    public static MatchSettings Settings = new();
    public static BotController? Bot;
    public static int RoundSeconds = 60;
    public static int SecondsLeft;
    public static int Frame;
    public static bool Quit;

    public static PlayerState Player1 => Players[0];
    public static PlayerState Player2 => Players[1];

    // the round loop: only calls of other methods
    public static void Play(GameForm view, MatchSettings settings)
    {
        ResetState(settings);
        while (!IsGameOver(view))
        {
            ReadAction();
            ApplyAction();
            ShowStatus(view);
            WaitFrame();
        }
        ShowResult(view);
    }

    internal static void ResetState(MatchSettings settings)
    {
        Settings = settings;
        Frame = 0;
        Quit = false;
        SecondsLeft = settings.RoundSeconds;
        CreatePlayers(settings);
        StartTipOff();
        Clock.Restart();
    }

    private static void CreatePlayers(MatchSettings settings)
    {
        Players.Clear();
        Players.Add(new PlayerState(settings.Player1Name, 300f, 1, Hoop.Right,
            Color.Orange, Color.FromArgb(30, 30, 120), Color.FromArgb(70, 40, 10)));
        Players.Add(new PlayerState(settings.Player2Name, 700f, -1, Hoop.Left,
            Color.DeepSkyBlue, Color.White, Color.FromArgb(20, 20, 20)));
        Bot = null;
        if (settings.Mode == GameMode.TwoPlayers)
        {
            return;
        }
        Player2.Speed = DifficultyInfo.GetBotSpeed(settings.BotLevel);
        Bot = new BotController(settings.BotLevel);
    }

    private static bool IsGameOver(GameForm view)
    {
        return Quit || view.IsDisposed || SecondsLeft <= 0;
    }

    // the keyboard only sets requests (see SetInput); here the bot decides what to do
    internal static void ReadAction()
    {
        if (Bot != null)
        {
            ApplyBotAction(Player2, Bot.Think(Player2, Player1, GameBall));
        }
    }

    internal static void ApplyBotAction(PlayerState bot, BotAction action)
    {
        switch (action)
        {
            case BotAction.StartCharge: bot.RequestShootStart = true; break;
            case BotAction.Release: bot.RequestShootEnd = true; break;
            case BotAction.Jump: bot.RequestJump = true; break;
            case BotAction.Steal: bot.RequestSteal = true; break;
        }
    }

    internal static void ApplyAction()
    {
        Frame++;
        UpdateClock();
        foreach (PlayerState player in Players)
        {
            ApplyRequests(player);
            UpdatePlayer(player);
        }
        UpdateBall();
        CheckPickup();
    }

    private static void UpdateClock()
    {
        int elapsed = (int)Clock.Elapsed.TotalSeconds;
        SecondsLeft = Math.Max(0, Settings.RoundSeconds - elapsed);
    }

    private static void ShowStatus(GameForm view)
    {
        view.ShowFrame(BuildInfoText());
    }

    private static string BuildInfoText()
    {
        string level = Bot != null ? $"   [{Settings.BotLevel}]" : "";
        return $"{Player1.Name} {Player1.Score} : {Player2.Score} {Player2.Name}"
               + $"   Time {SecondsLeft}s{level}";
    }

    private static void WaitFrame()
    {
        Application.DoEvents();
        Thread.Sleep(FrameMilliseconds);
    }

    private static void ShowResult(GameForm view)
    {
        if (Quit || view.IsDisposed)
        {
            return;
        }
        Settings.Completed = true;
        Settings.Score1 = Player1.Score;
        Settings.Score2 = Player2.Score;
        MessageBox.Show(GetResultText(), "STARBALL");
    }

    private static string GetResultText()
    {
        int a = Player1.Score;
        int b = Player2.Score;
        string verdict = a > b ? $"{Player1.Name} wins!"
                       : b > a ? $"{Player2.Name} wins!"
                       : "It's a draw!";
        return $"Round over!\n{Player1.Name} {a} : {b} {Player2.Name}\n{verdict}";
    }
}
