namespace Starball;

// The one ball shared by both players.
public class Ball
{
    public float X { get; set; }
    public float Y { get; set; }
    public float Vx { get; set; }
    public float Vy { get; set; }

    public PlayerState? Holder { get; set; }         // null = ball is free (flying or on the floor)
    public PlayerState? LastShooter { get; set; }
    public float ShotOriginX { get; set; }
    public bool Scored { get; set; }                 // already went through the hoop
}
