namespace Starball;

public static class UiStyle
{
    public static readonly Color Background = Color.FromArgb(20, 20, 40);

    public static void MakeFullScreen(Form form)
    {
        form.FormBorderStyle = FormBorderStyle.None;
        form.WindowState = FormWindowState.Maximized;
        form.BackColor = Background;
        form.KeyPreview = true;
    }

    public static Button CreateButton(string text, Size size)
    {
        return new Button
        {
            Text = text,
            Size = size,
            Font = new Font("Consolas", 14, FontStyle.Bold),
            BackColor = Color.Orange,
            ForeColor = Color.Black,
            FlatStyle = FlatStyle.Flat,
            UseVisualStyleBackColor = false,
            Cursor = Cursors.Hand
        };
    }

    public static void CenterInParent(Control child, Control parent)
    {
        void Place()
        {
            child.Location = new Point(
                Math.Max(0, (parent.ClientSize.Width - child.Width) / 2),
                Math.Max(0, (parent.ClientSize.Height - child.Height) / 2));
        }
        parent.Resize += (s, e) => Place();
        Place();
    }

    public static void CenterHorizontally(Control child, Control parent)
    {
        void Place()
        {
            child.Left = Math.Max(0, (parent.ClientSize.Width - child.Width) / 2);
        }
        parent.Resize += (s, e) => Place();
        Place();
    }

    public static ComboBox CreateLevelBox(Point location, int width, Difficulty selected)
    {
        var box = new ComboBox
        {
            DropDownStyle = ComboBoxStyle.DropDownList,
            Font = new Font("Consolas", 12),
            Location = location,
            Width = width
        };
        box.Items.AddRange(new object[] { "Easy", "Normal", "Hard" });
        box.SelectedIndex = (int)selected;
        return box;
    }

    public static Button AddButton(Control parent, string text, Rectangle bounds, EventHandler handler)
    {
        Button button = CreateButton(text, bounds.Size);
        button.Location = bounds.Location;
        button.Click += handler;
        parent.Controls.Add(button);
        return button;
    }

    public static Label CreateLabel(string text, float fontSize, Color color, Point location)
    {
        return new Label
        {
            Text = text,
            Font = new Font("Consolas", fontSize),
            ForeColor = color,
            Location = location,
            AutoSize = true
        };
    }

    public static Label CreateTitle(string text, float fontSize = 28)
    {
        return new Label
        {
            Text = text,
            Font = new Font("Consolas", fontSize, FontStyle.Bold),
            ForeColor = Color.Orange,
            TextAlign = ContentAlignment.MiddleCenter,
            Dock = DockStyle.Top,
            Height = 70
        };
    }

    public static void CloseOnEscape(Form form)
    {
        form.KeyDown += (s, e) =>
        {
            if (e.KeyCode == Keys.Escape)
            {
                form.Close();
            }
        };
    }
}
