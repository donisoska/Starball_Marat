namespace Starball;

// The window of one round. The round itself is run by Game.Play.
public class GameForm : Form
{
    private readonly MatchSettings _settings;
    private readonly Label _infoLabel;
    private readonly CourtView _court;

    public GameForm(MatchSettings settings)
    {
        _settings = settings;
        Text = $"STARBALL v0.4 - {settings.Mode}";
        UiStyle.MakeFullScreen(this);
        _infoLabel = CreateInfoLabel();
        _court = CreateCourt();
        Controls.Add(_court);
        Controls.Add(CreateBottomPanel());
        Controls.Add(_infoLabel);
        KeyDown += OnFormKeyDown;
        Shown += OnShown;
    }

    public void ShowFrame(string info)
    {
        _infoLabel.Text = info;
        _court.Invalidate();
    }

    private static Label CreateInfoLabel()
    {
        return new Label
        {
            Font = new Font("Consolas", 20, FontStyle.Bold),
            ForeColor = Color.White,
            TextAlign = ContentAlignment.MiddleCenter,
            Dock = DockStyle.Top,
            Height = 70
        };
    }

    private CourtView CreateCourt()
    {
        var court = new CourtView { Dock = DockStyle.Fill };
        court.Paint += (s, e) => CourtPainter.Paint(e.Graphics, court.ClientSize);
        court.KeyDown += OnCourtKeyDown;
        court.KeyUp += OnCourtKeyUp;
        court.LostFocus += (s, e) => Game.ReleaseHumanKeys();
        return court;
    }

    private Panel CreateBottomPanel()
    {
        var panel = new Panel { Dock = DockStyle.Bottom, Height = 70 };
        Button back = UiStyle.AddButton(panel, "BACK TO MENU (Esc)", new Rectangle(0, 12, 320, 45), (s, e) => QuitRound());
        back.TabStop = false;
        UiStyle.CenterHorizontally(back, panel);
        return panel;
    }

    private void OnShown(object? sender, EventArgs e)
    {
        _court.Focus();
        Game.Play(this, _settings);
        if (!IsDisposed)
        {
            Close();
        }
    }

    private void QuitRound()
    {
        Game.Quit = true;
        Close();
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        Game.Quit = true;
        base.OnFormClosing(e);
    }

    private void OnFormKeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Escape)
        {
            QuitRound();
        }
    }

    private void OnCourtKeyDown(object? sender, KeyEventArgs e)
    {
        (PlayerState? player, InputAction action) = Game.MapKey(e.KeyCode);
        if (player == null)
        {
            return; // any other key is ignored
        }
        Game.SetInput(player, action, true);
        e.Handled = true;
        e.SuppressKeyPress = true;
    }

    private void OnCourtKeyUp(object? sender, KeyEventArgs e)
    {
        (PlayerState? player, InputAction action) = Game.MapKey(e.KeyCode);
        if (player != null)
        {
            Game.SetInput(player, action, false);
        }
    }
}
