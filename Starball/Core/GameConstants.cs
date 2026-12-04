namespace Starball;

public static class GameConstants
{
    public const int WorldWidth = 1000;
    public const int WorldHeight = 500;
    public const int FloorY = 440;

    public const float BallRadius = 10f;
    public const float Gravity = 0.35f;
    public const float ShotAngle = 55f * MathF.PI / 180f;
    public const float MinShotSpeed = 10f;
    public const float ShotSpeedRange = 10f;
    public const float PowerStep = 0.02f;
    public const float MinPower = 0.05f;

    public const float HandOffset = 40f;
    public const float HandY = FloorY - 43f;
    public const float RimY = 250f;

    public const int MinPlayerX = 180;
    public const int MaxPlayerX = 820;
    public const float HumanSpeed = 5f;

    public const int ThreePointLineLeft = 450;
    public const int ThreePointLineRight = 550;

    // player jump (side view)
    public const float PlayerGravity = 0.6f;
    public const float JumpSpeed = 9f;
    public const float JumpHoldBoost = 0.4f;
    public const int MaxJumpHold = 15;
    public const float BallRaiseHeight = 45f;

    // dunk: jump high enough with the ball close to the rim
    public const float DunkMinHeight = 110f;
    public const float DunkReach = 55f;

    // steal and pickup
    public const float StealRange = 70f;
    public const int StealCooldownFrames = 60;
    public const float StealChance = 0.5f;
    public const float StealChanceWhileShooting = 0.7f;
    public const int PickupCooldownFrames = 40;
    public const float ReachHeight = 85f;
    public const float ReachHalfWidth = 28f;
}
