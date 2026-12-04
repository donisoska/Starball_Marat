namespace Starball;

public class PlayerState
{
    public PlayerState(string name, float x, int facing, Hoop targetHoop,
                       Color jerseyColor, Color shortsColor, Color hairColor)
    {
        Name = name;
        X = x;
        Facing = facing;
        TargetHoop = targetHoop;
        JerseyColor = jerseyColor;
        ShortsColor = shortsColor;
        HairColor = hairColor;
    }

    public string Name { get; }
    public int Facing { get; }              // +1 shoots to the right, -1 to the left
    public Hoop TargetHoop { get; }
    public Color JerseyColor { get; }
    public Color ShortsColor { get; }
    public Color HairColor { get; }

    public float X { get; set; }
    public float Speed { get; set; } = GameConstants.HumanSpeed;
    public int Score { get; set; }
    public bool MoveLeft { get; set; }
    public bool MoveRight { get; set; }
    public bool IsWalking => MoveLeft != MoveRight;

    // jump
    public float Z { get; set; }            // height above the floor
    public float Vz { get; set; }
    public bool InAir { get; set; }
    public bool JumpHeld { get; set; }
    public int JumpHoldFrames { get; set; }

    // shooting
    public bool Charging { get; set; }
    public float Power { get; set; }
    public float PowerDirection { get; set; } = 1f;

    // cooldowns (frames)
    public int StealCooldown { get; set; }
    public int PickupCooldown { get; set; }

    // actions requested by the keyboard or by the bot, handled once per frame
    public bool RequestJump { get; set; }
    public bool RequestSteal { get; set; }
    public bool RequestShootStart { get; set; }
    public bool RequestShootEnd { get; set; }

    public string Message { get; set; } = "";
    public int MessageFrames { get; set; }
}
