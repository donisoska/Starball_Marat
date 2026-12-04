namespace Starball;

public static partial class Game
{
    private static void StartTipOff()
    {
        GameBall.Holder = null;
        GameBall.LastShooter = null;
        GameBall.Scored = false;
        GameBall.X = GameConstants.WorldWidth / 2f;
        GameBall.Y = 150f;
        GameBall.Vx = 0f;
        GameBall.Vy = 0f;
    }

    private static void GiveBall(PlayerState player, string message)
    {
        GameBall.Holder = player;
        GameBall.Scored = false;
        GameBall.Vx = 0f;
        GameBall.Vy = 0f;
        ShowMessage(player, message);
    }

    private static void UpdateBall()
    {
        if (GameBall.Holder != null)
        {
            AttachBallToHolder(GameBall.Holder);
            return;
        }
        MoveFreeBall();
    }

    private static void AttachBallToHolder(PlayerState holder)
    {
        float raise = GameConstants.BallRaiseHeight * MathF.Min(1f, holder.Z / 30f);
        GameBall.X = holder.X + holder.Facing * GameConstants.HandOffset;
        GameBall.Y = GameConstants.HandY - raise - holder.Z;
        GameBall.Vx = 0f;
        GameBall.Vy = 0f;
    }

    private static void MoveFreeBall()
    {
        float previousY = GameBall.Y;
        GameBall.Vy += GameConstants.Gravity;
        GameBall.X += GameBall.Vx;
        GameBall.Y += GameBall.Vy;

        CheckScore(previousY);
        BounceOffBoards();
        BounceOffWalls();
        BounceOffFloor();
    }

    private static void CheckScore(float previousY)
    {
        PlayerState? shooter = GameBall.LastShooter;
        if (GameBall.Scored || shooter == null)
        {
            return;
        }
        Hoop hoop = shooter.TargetHoop;
        bool crossedRim = GameBall.Vy > 0f && previousY < GameConstants.RimY && GameBall.Y >= GameConstants.RimY;
        bool insideRim = GameBall.X > hoop.RimLeft + 4f && GameBall.X < hoop.RimRight - 4f;
        if (crossedRim && insideRim)
        {
            ScorePoints(shooter);
        }
    }

    private static int GetShotPoints(PlayerState shooter)
    {
        bool far = shooter.Facing > 0
            ? GameBall.ShotOriginX < GameConstants.ThreePointLineLeft
            : GameBall.ShotOriginX > GameConstants.ThreePointLineRight;
        return far ? 3 : 2;
    }

    private static void ScorePoints(PlayerState shooter)
    {
        int points = GetShotPoints(shooter);
        shooter.Score += points;
        GameBall.Scored = true;
        ShowMessage(shooter, $"SCORE +{points}!");
    }

    private static void BounceOffBoards()
    {
        foreach (Hoop hoop in Hoop.All)
        {
            bool movesToBoard = GameBall.Vx * hoop.Direction > 0f;
            bool touchesBoard = hoop.Direction > 0
                ? GameBall.X + GameConstants.BallRadius >= hoop.BoardFaceX
                : GameBall.X - GameConstants.BallRadius <= hoop.BoardFaceX;
            bool atBoardHeight = GameBall.Y > 160f && GameBall.Y < 265f;
            if (movesToBoard && touchesBoard && atBoardHeight)
            {
                GameBall.X = hoop.BoardFaceX - hoop.Direction * GameConstants.BallRadius;
                GameBall.Vx = -GameBall.Vx * 0.5f;
            }
        }
    }

    private static void BounceOffWalls()
    {
        float r = GameConstants.BallRadius;
        if (GameBall.X < r)
        {
            GameBall.X = r;
            GameBall.Vx = MathF.Abs(GameBall.Vx) * 0.6f;
        }
        else if (GameBall.X > GameConstants.WorldWidth - r)
        {
            GameBall.X = GameConstants.WorldWidth - r;
            GameBall.Vx = -MathF.Abs(GameBall.Vx) * 0.6f;
        }
    }

    private static void BounceOffFloor()
    {
        float floorLevel = GameConstants.FloorY - GameConstants.BallRadius;
        if (GameBall.Y < floorLevel)
        {
            return;
        }
        GameBall.Y = floorLevel;
        if (GameBall.Scored)
        {
            // after a basket the ball goes to the other team
            GiveBall(GetOpponent(GameBall.LastShooter ?? Player1), "BALL");
            return;
        }
        GameBall.Vy = -GameBall.Vy * 0.55f;
        GameBall.Vx *= 0.85f;
        if (MathF.Abs(GameBall.Vy) < 1.2f)
        {
            GameBall.Vy = 0f;
            GameBall.Vx *= 0.96f;
        }
    }

    private static bool CanReachBall(PlayerState player)
    {
        float top = GameConstants.FloorY - player.Z - GameConstants.ReachHeight;
        float bottom = GameConstants.FloorY - player.Z + 5f;
        float center = player.X + player.Facing * 10f;
        bool insideX = MathF.Abs(GameBall.X - center) <= GameConstants.ReachHalfWidth;
        bool insideY = GameBall.Y >= top && GameBall.Y <= bottom;
        return insideX && insideY;
    }

    // the closest player who can pick up a free ball
    private static PlayerState? FindTaker()
    {
        PlayerState? taker = null;
        float best = float.MaxValue;
        foreach (PlayerState player in Players)
        {
            float distance = MathF.Abs(GameBall.X - player.X);
            if (player.PickupCooldown == 0 && CanReachBall(player) && distance < best)
            {
                best = distance;
                taker = player;
            }
        }
        return taker;
    }

    // a free ball (rebound, loose ball, blocked shot) goes to the closest player who reaches it
    private static void CheckPickup()
    {
        if (GameBall.Holder != null || GameBall.Scored)
        {
            return;
        }
        PlayerState? taker = FindTaker();
        if (taker == null)
        {
            return;
        }
        bool inAir = GameBall.Y < GameConstants.FloorY - GameConstants.BallRadius - 5f;
        bool blocked = inAir && GameBall.LastShooter != null && GameBall.LastShooter != taker;
        GiveBall(taker, blocked ? "BLOCK!" : "BALL");
    }
}
