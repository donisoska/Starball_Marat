namespace Starball;

public static partial class Game
{
    private static PlayerState GetOpponent(PlayerState player)
    {
        return Players[0] == player ? Players[1] : Players[0];
    }

    private static void ApplyRequests(PlayerState player)
    {
        if (player.RequestShootStart)
        {
            StartCharging(player);
        }
        if (player.RequestJump)
        {
            StartJump(player);
        }
        if (player.RequestSteal)
        {
            TryStealBall(player);
        }
        if (player.RequestShootEnd)
        {
            ReleaseShot(player);
        }
        ClearRequests(player);
    }

    private static void ClearRequests(PlayerState player)
    {
        player.RequestJump = false;
        player.RequestSteal = false;
        player.RequestShootStart = false;
        player.RequestShootEnd = false;
    }

    private static void UpdatePlayer(PlayerState player)
    {
        MovePlayer(player);
        UpdateJump(player);
        UpdatePower(player);
        TryDunk(player);
        CountDownTimers(player);
    }

    private static void CountDownTimers(PlayerState player)
    {
        player.StealCooldown = Math.Max(0, player.StealCooldown - 1);
        player.PickupCooldown = Math.Max(0, player.PickupCooldown - 1);
        player.MessageFrames = Math.Max(0, player.MessageFrames - 1);
    }

    private static void MovePlayer(PlayerState player)
    {
        if (player.MoveLeft)
        {
            player.X -= player.Speed;
        }
        if (player.MoveRight)
        {
            player.X += player.Speed;
        }
        player.X = Math.Clamp(player.X, (float)GameConstants.MinPlayerX, (float)GameConstants.MaxPlayerX);
    }

    private static void StartJump(PlayerState player)
    {
        if (player.InAir)
        {
            return;
        }
        player.InAir = true;
        player.Z = 0f;
        player.Vz = GameConstants.JumpSpeed;
        player.JumpHeld = true;
        player.JumpHoldFrames = 0;
    }

    // the longer the jump key is held, the higher the jump
    private static void UpdateJump(PlayerState player)
    {
        if (!player.InAir)
        {
            return;
        }
        if (player.JumpHeld && player.Vz > 0f && player.JumpHoldFrames < GameConstants.MaxJumpHold)
        {
            player.Vz += GameConstants.JumpHoldBoost;
            player.JumpHoldFrames++;
        }
        player.Vz -= GameConstants.PlayerGravity;
        player.Z += player.Vz;
        if (player.Z <= 0f)
        {
            LandPlayer(player);
        }
    }

    private static void LandPlayer(PlayerState player)
    {
        player.Z = 0f;
        player.Vz = 0f;
        player.InAir = false;
        player.JumpHeld = false;
    }

    private static void StartCharging(PlayerState player)
    {
        if (GameBall.Holder == player && !player.Charging)
        {
            player.Charging = true;
            player.Power = 0f;
            player.PowerDirection = 1f;
        }
    }

    private static void UpdatePower(PlayerState player)
    {
        if (!player.Charging)
        {
            return;
        }
        if (GameBall.Holder != player)
        {
            player.Charging = false;
            player.Power = 0f;
            return;
        }
        player.Power += GameConstants.PowerStep * player.PowerDirection;
        if (player.Power >= 1f || player.Power <= 0f)
        {
            player.Power = Math.Clamp(player.Power, 0f, 1f);
            player.PowerDirection = -player.PowerDirection;
        }
    }

    private static void ReleaseShot(PlayerState player)
    {
        if (!player.Charging)
        {
            return;
        }
        player.Charging = false;
        if (GameBall.Holder == player)
        {
            ShootOrReject(player);
        }
        player.Power = 0f;
    }

    private static void ShootOrReject(PlayerState player)
    {
        if (player.Power < GameConstants.MinPower)
        {
            ShowMessage(player, "TOO WEAK");
            return;
        }
        ShootBall(player, player.Power);
    }

    private static void ShootBall(PlayerState player, float power)
    {
        float speed = GameConstants.MinShotSpeed + GameConstants.ShotSpeedRange * power;
        GameBall.Vx = player.Facing * speed * MathF.Cos(GameConstants.ShotAngle);
        GameBall.Vy = -speed * MathF.Sin(GameConstants.ShotAngle);
        GameBall.ShotOriginX = GameBall.X;
        GameBall.LastShooter = player;
        GameBall.Scored = false;
        GameBall.Holder = null;
        player.PickupCooldown = GameConstants.PickupCooldownFrames;
    }

    private static bool CanDunk(PlayerState player)
    {
        if (GameBall.Holder != player || !player.InAir || player.Z < GameConstants.DunkMinHeight)
        {
            return false;
        }
        return MathF.Abs(GameBall.X - player.TargetHoop.RimCenter) <= GameConstants.DunkReach;
    }

    private static void TryDunk(PlayerState player)
    {
        if (!CanDunk(player))
        {
            return;
        }
        player.Charging = false;
        player.Power = 0f;
        GameBall.Holder = null;
        GameBall.LastShooter = player;
        GameBall.X = player.TargetHoop.RimCenter;
        GameBall.Y = GameConstants.RimY - 5f;
        GameBall.Vx = 0f;
        GameBall.Vy = 3f;
        GameBall.Scored = true;
        player.Score += 2;
        ShowMessage(player, "DUNK! +2");
    }

    private static bool IsInStealRange(PlayerState thief, PlayerState victim)
    {
        bool closeX = MathF.Abs(victim.X - thief.X) <= GameConstants.StealRange;
        bool closeZ = MathF.Abs(victim.Z - thief.Z) <= 50f;
        return closeX && closeZ;
    }

    private static void TryStealBall(PlayerState thief)
    {
        PlayerState victim = GetOpponent(thief);
        if (thief.StealCooldown > 0 || GameBall.Holder != victim || !IsInStealRange(thief, victim))
        {
            return;
        }
        thief.StealCooldown = GameConstants.StealCooldownFrames;
        float chance = victim.Charging ? GameConstants.StealChanceWhileShooting : GameConstants.StealChance;
        if (Rng.NextDouble() < chance)
        {
            TakeBallFrom(thief, victim);
            return;
        }
        ShowMessage(thief, "FAILED");
    }

    private static void TakeBallFrom(PlayerState thief, PlayerState victim)
    {
        victim.Charging = false;
        victim.Power = 0f;
        victim.PickupCooldown = 30;
        victim.StealCooldown = GameConstants.StealCooldownFrames / 2;
        GiveBall(thief, "STEAL!");
    }

    private static void ShowMessage(PlayerState player, string text)
    {
        player.Message = text;
        player.MessageFrames = 60;
    }
}
