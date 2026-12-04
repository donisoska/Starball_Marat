namespace Starball;

public class CourtView : Control
{
    public CourtView()
    {
        SetStyle(ControlStyles.Selectable
                 | ControlStyles.UserPaint
                 | ControlStyles.AllPaintingInWmPaint
                 | ControlStyles.OptimizedDoubleBuffer, true);
        TabStop = true;
    }

    protected override bool IsInputKey(Keys keyData)
    {
        switch (keyData & Keys.KeyCode)
        {
            case Keys.Left:
            case Keys.Right:
            case Keys.Up:
            case Keys.Down:
            case Keys.Return:
                return true;
            default:
                return base.IsInputKey(keyData);
        }
    }
}
