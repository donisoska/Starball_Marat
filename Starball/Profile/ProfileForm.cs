namespace Starball;

public class ProfileForm : Form
{
    private readonly TextBox _nameBox = new()
    {
        Font = new Font("Consolas", 13),
        Location = new Point(130, 87),
        Width = 230,
        MaxLength = 30
    };
    private readonly Label _nameHint = UiStyle.CreateLabel("1-12 characters: letters, digits, space, _", 10, Color.LightGray, new Point(40, 125));
    private readonly Label _rankLabel = UiStyle.CreateLabel("", 16, Color.Gold, new Point(40, 160));
    private readonly Label _nextRankLabel = UiStyle.CreateLabel("", 11, Color.LightGray, new Point(40, 226));
    private readonly ProgressBar _rankBar = new() { Location = new Point(40, 195), Size = new Size(480, 26) };
    private readonly Label _statsLabel = new()
    {
        Font = new Font("Consolas", 14),
        ForeColor = Color.White,
        Location = new Point(40, 265),
        Size = new Size(480, 200)
    };

    public ProfileForm()
    {
        Text = "STARBALL v0.4 - Player profile";
        UiStyle.MakeFullScreen(this);
        var content = new Panel { Size = new Size(560, 580), BackColor = Color.Transparent };
        content.Controls.Add(UiStyle.CreateTitle("PLAYER PROFILE"));
        content.Controls.Add(UiStyle.CreateLabel("Name:", 13, Color.White, new Point(40, 90)));
        content.Controls.AddRange(new Control[] { _nameBox, _nameHint, _rankLabel, _rankBar, _nextRankLabel, _statsLabel });
        UiStyle.AddButton(content, "SAVE", new Rectangle(380, 84, 140, 36), (s, e) => SaveName());
        UiStyle.AddButton(content, "RESET STATS", new Rectangle(40, 495, 230, 45), (s, e) => ResetStats());
        UiStyle.AddButton(content, "BACK (Esc)", new Rectangle(290, 495, 230, 45), (s, e) => Close());
        Controls.Add(content);
        UiStyle.CenterInParent(content, this);
        UiStyle.CloseOnEscape(this);
        RefreshView();
    }

    private void ShowHint(string text, Color color)
    {
        _nameHint.ForeColor = color;
        _nameHint.Text = text;
    }

    private void SaveName()
    {
        if (PlayerProfile.Current.TrySetName(_nameBox.Text, out string error))
        {
            ShowHint("Name saved.", Color.LightGreen);
            RefreshView();
            return;
        }
        ShowHint(error, Color.OrangeRed);
        _nameBox.Focus();
        _nameBox.SelectAll();
    }

    private void ResetStats()
    {
        DialogResult answer = MessageBox.Show("Reset all statistics?", "STARBALL",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (answer == DialogResult.Yes)
        {
            PlayerProfile.Current.ResetStats();
            RefreshView();
        }
    }

    private string BuildStatsText(PlayerProfile p)
    {
        return $"Games played:   {p.GamesPlayed}\n" +
               $"Wins/Draws/Loss: {p.Wins} / {p.Draws} / {p.Losses}\n" +
               $"Win rate:       {p.WinRate:0}%\n" +
               $"Total points:   {p.TotalPoints}\n" +
               $"Best score:     {p.BestScore}\n" +
               $"Championships:  {p.ChampionshipsWon}\n" +
               $"Last played:    {p.LastPlayed}";
    }

    private void RefreshView()
    {
        PlayerProfile p = PlayerProfile.Current;
        _nameBox.Text = p.Name;
        _rankLabel.Text = $"Rank: {p.RankName}";
        _rankBar.Value = Math.Clamp(p.RankProgressPercent, 0, 100);
        _nextRankLabel.Text = p.IsMaxRank
            ? "Maximum rank reached!"
            : $"Next rank: {p.NextRankName} at {p.NextRankWins} wins (now {p.Wins})";
        _statsLabel.Text = BuildStatsText(p);
    }
}
