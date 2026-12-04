namespace Starball;

public class SplashForm : Form
{
    private const string GameTitle = "STARBALL";
    private const string Version = "v0.4";
    private const string BuildDate = "04.12.2026";
    private const string Author = "Marat Daniyal Bagdatovich, PO-25-Z";

    public SplashForm()
    {
        Text = $"{GameTitle} {Version}";
        UiStyle.MakeFullScreen(this);
        var content = new Panel { Size = new Size(560, 340), BackColor = Color.Transparent };
        content.Controls.Add(CreateInfoLabel());
        Label title = UiStyle.CreateTitle(GameTitle, 48);
        title.Height = 130;
        content.Controls.Add(title);
        UiStyle.AddButton(content, "START", new Rectangle(90, 260, 180, 50), OnStartClick);
        UiStyle.AddButton(content, "EXIT (Esc)", new Rectangle(290, 260, 180, 50), (s, e) => Close());
        Controls.Add(content);
        UiStyle.CenterInParent(content, this);
        UiStyle.CloseOnEscape(this);
    }

    private static Label CreateInfoLabel()
    {
        return new Label
        {
            Text = $"Pixel basketball\nVersion: {Version}   Date: {BuildDate}\nAuthor: {Author}",
            Font = new Font("Consolas", 14),
            ForeColor = Color.White,
            TextAlign = ContentAlignment.MiddleCenter,
            Dock = DockStyle.Top,
            Height = 100
        };
    }

    private void OnStartClick(object? sender, EventArgs e)
    {
        using var menu = new MenuForm();
        Hide();
        menu.ShowDialog();
        Close();
    }
}
