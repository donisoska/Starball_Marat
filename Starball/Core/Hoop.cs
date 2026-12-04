namespace Starball;

public class Hoop
{
    private Hoop(float rimLeft, float rimRight, float boardFaceX, int direction)
    {
        RimLeft = rimLeft;
        RimRight = rimRight;
        BoardFaceX = boardFaceX;
        Direction = direction;
    }

    public float RimLeft { get; }
    public float RimRight { get; }
    public float BoardFaceX { get; }
    public int Direction { get; }   // +1 = hoop on the right, -1 = hoop on the left
    public float RimCenter => (RimLeft + RimRight) / 2f;

    public static Hoop Right { get; } = new Hoop(862f, 912f, 918f, 1);
    public static Hoop Left { get; } = new Hoop(88f, 138f, 82f, -1);
    public static Hoop[] All { get; } = { Right, Left };
}
