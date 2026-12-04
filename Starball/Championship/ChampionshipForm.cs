namespace Starball;

public class ChampionshipForm : Form
{
    private static readonly string[] BotNames = { "Bot Alpha", "Bot Beta", "Bot Gamma" };

    private readonly int _roundSeconds;
    private readonly ComboBox[] _levelBoxes = new ComboBox[3];
    private readonly Panel _setupPanel;
    private readonly TableLayoutPanel _playPanel;
    private readonly Label _titleLabel = UiStyle.CreateTitle("", 20);
    private readonly ListView _standingsView;
    private readonly ListView _matchesView;
    private readonly Button _playButton = UiStyle.CreateButton("PLAY NEXT MATCH", new Size(400, 50));
    private ChampionshipSeries? _series;

    public ChampionshipForm(int roundSeconds)
    {
        _roundSeconds = roundSeconds;
        Text = "STARBALL v0.4 - Championship";
        UiStyle.MakeFullScreen(this);
        _setupPanel = BuildSetupPanel();
        _standingsView = CreateListView(("#", 50), ("Team", 220), ("Level", 100), ("P", 60), ("W", 60),
                                        ("D", 60), ("L", 60), ("PF", 80), ("PA", 80), ("Pts", 80));
        _matchesView = CreateListView(("Round", 90), ("Home", 220), ("Away", 220), ("Score", 120), ("Status", 140));
        _playPanel = BuildPlayPanel();
        Controls.Add(_playPanel);
        Controls.Add(_setupPanel);
        UiStyle.CenterInParent(_setupPanel, this);
        UiStyle.CloseOnEscape(this);
    }

    // ---------- building the screens ----------

    private Panel BuildSetupPanel()
    {
        var panel = new Panel { Size = new Size(540, 430), BackColor = Color.Transparent };
        panel.Controls.Add(UiStyle.CreateTitle("CHAMPIONSHIP"));
        string info = $"Round-robin: you + 3 bots, 3 rounds, {_roundSeconds} s each.\nChoose the level of every bot:";
        panel.Controls.Add(UiStyle.CreateLabel(info, 12, Color.White, new Point(40, 85)));
        AddBotLevelRows(panel);
        UiStyle.AddButton(panel, "START CHAMPIONSHIP", new Rectangle(90, 315, 360, 50), (s, e) => StartChampionship());
        UiStyle.AddButton(panel, "BACK (Esc)", new Rectangle(90, 375, 360, 50), (s, e) => Close());
        return panel;
    }

    private void AddBotLevelRows(Panel panel)
    {
        Difficulty[] defaults = { Difficulty.Easy, Difficulty.Normal, Difficulty.Hard };
        for (int i = 0; i < _levelBoxes.Length; i++)
        {
            panel.Controls.Add(UiStyle.CreateLabel(BotNames[i] + ":", 13, Color.White, new Point(60, 155 + i * 50)));
            _levelBoxes[i] = UiStyle.CreateLevelBox(new Point(300, 152 + i * 50), 160, defaults[i]);
            panel.Controls.Add(_levelBoxes[i]);
        }
    }

    private TableLayoutPanel BuildPlayPanel()
    {
        var table = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 4, Visible = false };
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
        table.RowStyles.Add(new RowStyle(SizeType.Absolute, 70f));
        table.RowStyles.Add(new RowStyle(SizeType.Percent, 50f));
        table.RowStyles.Add(new RowStyle(SizeType.Percent, 50f));
        table.RowStyles.Add(new RowStyle(SizeType.Absolute, 80f));
        table.Controls.Add(_titleLabel, 0, 0);
        table.Controls.Add(_standingsView, 0, 1);
        table.Controls.Add(_matchesView, 0, 2);
        table.Controls.Add(BuildButtonRow(), 0, 3);
        return table;
    }

    private Panel BuildButtonRow()
    {
        var box = new Panel { Size = new Size(680, 60), BackColor = Color.Transparent };
        _playButton.Location = new Point(0, 5);
        _playButton.Click += (s, e) => PlayNextRound();
        box.Controls.Add(_playButton);
        UiStyle.AddButton(box, "BACK (Esc)", new Rectangle(420, 5, 260, 50), (s, e) => Close());
        var row = new Panel { Dock = DockStyle.Fill };
        row.Controls.Add(box);
        UiStyle.CenterInParent(box, row);
        return row;
    }

    private static ListView CreateListView(params (string Title, int Width)[] columns)
    {
        var view = new ListView
        {
            View = View.Details,
            FullRowSelect = true,
            GridLines = true,
            HeaderStyle = ColumnHeaderStyle.Nonclickable,
            Dock = DockStyle.Fill,
            Font = new Font("Consolas", 12),
            BackColor = Color.FromArgb(30, 30, 60),
            ForeColor = Color.White,
            Margin = new Padding(40, 5, 40, 5)
        };
        foreach ((string title, int width) in columns)
        {
            view.Columns.Add(title, width);
        }
        return view;
    }

    // ---------- showing the tables ----------

    private void StartChampionship()
    {
        Difficulty[] levels = _levelBoxes.Select(b => (Difficulty)b.SelectedIndex).ToArray();
        _series = new ChampionshipSeries(PlayerProfile.Current.Name, levels);
        _setupPanel.Visible = false;
        _playPanel.Visible = true;
        RefreshView();
    }

    private void RefreshView()
    {
        if (_series == null)
        {
            return;
        }
        int shownRound = Math.Min(_series.CurrentRound + 1, ChampionshipSeries.RoundCount);
        _titleLabel.Text = $"CHAMPIONSHIP   Round {shownRound} / {ChampionshipSeries.RoundCount}   ({_roundSeconds} s per match)";
        ShowStandings(_series);
        ShowMatches(_series);
    }

    private void ShowStandings(ChampionshipSeries series)
    {
        _standingsView.Items.Clear();
        List<Standing> sorted = series.GetSortedStandings();
        for (int i = 0; i < sorted.Count; i++)
        {
            Standing s = sorted[i];
            var item = new ListViewItem(new[]
            {
                (i + 1).ToString(), s.Name, s.LevelText, s.Played.ToString(), s.Wins.ToString(),
                s.Draws.ToString(), s.Losses.ToString(), s.PointsFor.ToString(),
                s.PointsAgainst.ToString(), s.TablePoints.ToString()
            });
            item.ForeColor = s.IsHuman ? Color.Orange : Color.White;
            _standingsView.Items.Add(item);
        }
    }

    private static string GetMatchStatus(ChampionshipSeries series, MatchRecord match)
    {
        if (match.Played)
        {
            return "Played";
        }
        return match.RoundNumber == series.CurrentRound + 1 ? "This round" : "Scheduled";
    }

    private void ShowMatches(ChampionshipSeries series)
    {
        _matchesView.Items.Clear();
        foreach (MatchRecord m in series.Matches)
        {
            string score = m.Played ? $"{m.HomeScore} : {m.AwayScore}" : "-";
            var item = new ListViewItem(new[]
            {
                m.RoundNumber.ToString(), series.Standings[m.HomeIndex].Name,
                series.Standings[m.AwayIndex].Name, score, GetMatchStatus(series, m)
            });
            item.ForeColor = m.HomeIndex == 0 ? Color.Orange : Color.White;
            _matchesView.Items.Add(item);
        }
    }

    // ---------- playing ----------

    private MatchSettings CreateMatchSettings(Standing opponent)
    {
        return new MatchSettings
        {
            Mode = GameMode.Championship,
            RoundSeconds = _roundSeconds,
            BotLevel = opponent.Level,
            Player1Name = PlayerProfile.Current.Name,
            Player2Name = opponent.Name
        };
    }

    private void RunMatch(MatchSettings settings)
    {
        using var game = new GameForm(settings);
        Hide();
        game.ShowDialog();
        Show();
    }

    private void PlayNextRound()
    {
        if (_series == null || _series.IsFinished)
        {
            return;
        }
        MatchRecord match = _series.GetPlayerMatch();
        MatchSettings settings = CreateMatchSettings(_series.Standings[match.AwayIndex]);
        RunMatch(settings);
        if (!settings.Completed)
        {
            MessageBox.Show("The match was not finished. Play it again.", "STARBALL");
            return;
        }
        PlayerProfile.Current.RecordMatch(settings.Score1, settings.Score2);
        _series.CompleteRound(match, settings.Score1, settings.Score2, _roundSeconds);
        RefreshView();
        if (_series.IsFinished)
        {
            FinishChampionship(_series);
        }
    }

    private void FinishChampionship(ChampionshipSeries series)
    {
        List<Standing> sorted = series.GetSortedStandings();
        Standing champion = sorted[0];
        int place = sorted.FindIndex(s => s.IsHuman) + 1;
        if (champion.IsHuman)
        {
            PlayerProfile.Current.RecordChampionshipWin();
        }
        _playButton.Text = "CHAMPIONSHIP FINISHED";
        _playButton.Enabled = false;
        string text = champion.IsHuman ? "YOU ARE THE CHAMPION!" : $"Champion: {champion.Name}";
        MessageBox.Show($"{text}\nYour place: {place} of {sorted.Count}", "STARBALL");
    }
}
