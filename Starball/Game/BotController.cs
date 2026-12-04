namespace Starball;

public enum BotAction
{
    None,
    StartCharge,
    Release,
    Jump,
    Steal
}

public class BotController
{
    private const float MinDistance = 280f;
    private const float MaxDistance = 760f;
    private const int DunkHoldFrames = 13;

    private readonly Random _random = new();
    private readonly float _powerError;
    private readonly int _reactionFrames;
    private readonly float _dunkChance;

    private bool _planned;
    private bool _dunking;
    private bool _chasing;
    private float _targetX;
    private float _targetPower;
    private int _waitFrames;
    private int _stealWait;

    public BotController(Difficulty level)
    {
        _powerError = DifficultyInfo.GetPowerError(level);
        _reactionFrames = DifficultyInfo.GetReactionFrames(level);
        _dunkChance = DifficultyInfo.GetDunkChance(level);
    }

    public BotAction Think(PlayerState bot, PlayerState opponent, Ball ball)
    {
        bot.MoveLeft = false;
        bot.MoveRight = false;

        if (ball.Holder == bot)
        {
            _chasing = false;
            return ThinkWithBall(bot);
        }

        _planned = false;
        _dunking = false;
        bot.JumpHeld = false;
        if (ball.Holder == null)
        {
            _chasing = false;
            return ThinkFreeBall(bot, ball);
        }
        return ThinkDefense(bot, opponent);
    }

    // ---------- bot has the ball ----------

    private BotAction ThinkWithBall(PlayerState bot)
    {
        if (bot.Charging)
        {
            return bot.Power >= _targetPower ? BotAction.Release : BotAction.None;
        }
        if (bot.InAir)
        {
            return ThinkInAir(bot);
        }
        if (!_planned)
        {
            PlanShot(bot);
        }
        if (MoveTowards(bot, _targetX))
        {
            return BotAction.None;
        }
        return StartAction(bot);
    }

    private BotAction ThinkInAir(PlayerState bot)
    {
        if (_dunking)
        {
            bot.JumpHeld = bot.JumpHoldFrames < DunkHoldFrames;
        }
        return BotAction.None;
    }

    private BotAction StartAction(PlayerState bot)
    {
        if (_waitFrames > 0)
        {
            _waitFrames--;
            return BotAction.None;
        }
        if (_dunking)
        {
            bot.JumpHeld = true;
            return BotAction.Jump;
        }
        _targetPower = ComputePower(bot);
        return BotAction.StartCharge;
    }

    private void PlanShot(PlayerState bot)
    {
        _planned = true;
        _waitFrames = _reactionFrames + _random.Next(0, 20);
        _dunking = _random.NextDouble() < _dunkChance;
        if (_dunking)
        {
            float x = bot.TargetHoop.RimCenter - bot.Facing * GameConstants.HandOffset;
            _targetX = Math.Clamp(x, (float)GameConstants.MinPlayerX, (float)GameConstants.MaxPlayerX);
            return;
        }
        _targetX = ChooseShootingSpot(bot);
    }

    // a random spot from where the hoop is at a good shooting distance
    private float ChooseShootingSpot(PlayerState bot)
    {
        float rimCenter = bot.TargetHoop.RimCenter;
        float span = GameConstants.MaxPlayerX - GameConstants.MinPlayerX;
        for (int i = 0; i < 30; i++)
        {
            float x = GameConstants.MinPlayerX + (float)_random.NextDouble() * span;
            float distance = MathF.Abs(rimCenter - (x + bot.Facing * GameConstants.HandOffset));
            if (distance >= MinDistance && distance <= MaxDistance)
            {
                return x;
            }
        }
        return bot.X;
    }

    private float ComputePower(PlayerState bot)
    {
        float handX = bot.X + bot.Facing * GameConstants.HandOffset;
        float distance = MathF.Abs(bot.TargetHoop.RimCenter - handX);
        float height = GameConstants.HandY - GameConstants.RimY;

        float cos = MathF.Cos(GameConstants.ShotAngle);
        float tan = MathF.Tan(GameConstants.ShotAngle);
        float denominator = 2f * cos * cos * (distance * tan - height);
        float speed = denominator > 0f
            ? MathF.Sqrt(GameConstants.Gravity * distance * distance / denominator)
            : GameConstants.MinShotSpeed + GameConstants.ShotSpeedRange;

        float power = (speed - GameConstants.MinShotSpeed) / GameConstants.ShotSpeedRange;
        power += ((float)_random.NextDouble() * 2f - 1f) * _powerError;
        power -= GameConstants.PowerStep / 2f;
        return Math.Clamp(power, 0.1f, 1f);
    }

    // ---------- ball is free: run to it ----------

    private BotAction ThinkFreeBall(PlayerState bot, Ball ball)
    {
        if (!ball.Scored)
        {
            MoveTowards(bot, ball.X - bot.Facing * 10f);
        }
        return BotAction.None;
    }

    // ---------- opponent has the ball: chase and steal ----------

    private BotAction ThinkDefense(PlayerState bot, PlayerState opponent)
    {
        if (!_chasing)
        {
            _chasing = true;
            _stealWait = _reactionFrames;
        }
        if (MathF.Abs(opponent.X - bot.X) > GameConstants.StealRange - 25f)
        {
            MoveTowards(bot, opponent.X);
            return BotAction.None;
        }
        if (_stealWait > 0)
        {
            _stealWait--;
            return BotAction.None;
        }
        _stealWait = _reactionFrames / 2 + _random.Next(0, 20);
        return BotAction.Steal;
    }

    // returns true while the bot is still walking
    private static bool MoveTowards(PlayerState bot, float targetX)
    {
        float dx = targetX - bot.X;
        if (MathF.Abs(dx) > bot.Speed)
        {
            bot.MoveLeft = dx < 0f;
            bot.MoveRight = dx > 0f;
            return true;
        }
        bot.X = Math.Clamp(targetX, (float)GameConstants.MinPlayerX, (float)GameConstants.MaxPlayerX);
        return false;
    }
}
