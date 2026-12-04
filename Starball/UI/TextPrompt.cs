namespace Starball;

// Small modal window: one line of text and an OK button (no cancel).
public static class TextPrompt
{
    public static string Show(string title, string hint, string initial)
    {
        using var dialog = CreateDialog(title);
        var box = new TextBox { Text = initial, Font = new Font("Consolas", 14), Location = new Point(20, 70), Width = 340 };
        Button ok = UiStyle.AddButton(dialog, "OK", new Rectangle(130, 115, 120, 40), (s, e) => dialog.Close());
        ok.DialogResult = DialogResult.OK;
        dialog.Controls.Add(UiStyle.CreateLabel(hint, 11, Color.White, new Point(20, 20)));
        dialog.Controls.Add(box);
        dialog.AcceptButton = ok;
        dialog.Shown += (s, e) => box.SelectAll();
        dialog.ShowDialog();
        return box.Text;
    }

    private static Form CreateDialog(string title)
    {
        return new Form
        {
            Text = title,
            ClientSize = new Size(380, 170),
            StartPosition = FormStartPosition.CenterScreen,
            FormBorderStyle = FormBorderStyle.FixedDialog,
            ControlBox = false,
            ShowInTaskbar = false,
            BackColor = UiStyle.Background
        };
    }
}
