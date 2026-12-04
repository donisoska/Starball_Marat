namespace Starball;

public class MenuForm : Form
{
    private readonly Button _roundButton;
    private readonly ComboBox _levelBox;

    public MenuForm()
    {
        Text = "STARBALL v0.4 - Main menu";
        UiStyle.MakeFullScreen(this);
        var content = new Panel { Size = new Size(440, 480), BackColor = Color.Transparent };
        content.Controls.Add(UiStyle.CreateTitle("MAIN MENU"));
        _roundButton = UiStyle.AddButton(content, "", new Rectangle(70, 85, 300, 45), (s, e) => AskRoundTime());
        content.Controls.Add(UiStyle.CreateLabel("Bot level:", 12, Color.White, new Point(70, 150)));
        _levelBox = UiStyle.CreateLevelBox(new Point(260, 147), 110, Difficulty.Normal);
        content.Controls.Add(_levelBox);
        AddMenuButtons(content);
        Controls.Add(content);
        UiStyle.CenterInParent(content, this);
        UiStyle.CloseOnEscape(this);
        ShowRoundTime();
    }

    private void AddMenuButtons(Control content)
    {
        UiStyle.AddButton(content, "1P VS BOT", new Rectangle(70, 200, 300, 45), (s, e) => StartMatch(GameMode.VsBot));
        UiStyle.AddButton(content, "2P (TWO PLAYERS)", new Rectangle(70, 255, 300, 45), (s, e) => StartMatch(GameMode.TwoPlayers));
        UiStyle.AddButton(content, "CHAMPIONSHIP", new Rectangle(70, 310, 300, 45), (s, e) => OpenChampionship());
        UiStyle.AddButton(content, "PLAYER PROFILE", new Rectangle(70, 365, 300, 45), (s, e) => ShowChild(new ProfileForm()));
        UiStyle.AddButton(content, "EXIT (Esc)", new Rectangle(70, 420, 300, 45), (s, e) => Close());
    }

    private void ShowRoundTime()
    {
        _roundButton.Text = $"ROUND TIME: {Game.RoundSeconds} s";
    }

    private void AskRoundTime()
    {
        Game.RoundSeconds = Game.ReadNumber(Game.MinRoundSeconds, Game.MaxRoundSeconds);
        ShowRoundTime();
    }

    private MatchSettings CreateSettings(GameMode mode)
    {
        bool twoPlayers = mode == GameMode.TwoPlayers;
        var level = (Difficulty)_levelBox.SelectedIndex;
        return new MatchSettings
        {
            Mode = mode,
            RoundSeconds = Game.RoundSeconds,
            BotLevel = level,
            Player1Name = twoPlayers ? "Player 1" : PlayerProfile.Current.Name,
            Player2Name = twoPlayers ? "Player 2" : $"Bot ({level})"
        };
    }

    private void StartMatch(GameMode mode)
    {
        MatchSettings settings = CreateSettings(mode);
        ShowChild(new GameForm(settings));
        if (mode == GameMode.VsBot && settings.Completed)
        {
            PlayerProfile.Current.RecordMatch(settings.Score1, settings.Score2);
        }
    }

    private void OpenChampionship()
    {
        ShowChild(new ChampionshipForm(Game.RoundSeconds));
    }

    private void ShowChild(Form child)
    {
        using (child)
        {
            Hide();
            child.ShowDialog();
            Show();
        }
    }
}
