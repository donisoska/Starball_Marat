namespace Starball;

public static partial class Game
{
    // keys of the game: one pair of controls per player
    public static (PlayerState? Player, InputAction Action) MapKey(Keys key)
    {
        bool twoPlayers = Settings.Mode == GameMode.TwoPlayers;
        PlayerState arrowsOwner = twoPlayers ? Player2 : Player1;
        switch (key)
        {
            case Keys.A: return (Player1, InputAction.Left);
            case Keys.D: return (Player1, InputAction.Right);
            case Keys.W: return (Player1, InputAction.Jump);
            case Keys.S: return (Player1, InputAction.Steal);
            case Keys.Space: return (Player1, InputAction.Shoot);
            case Keys.Left: return (arrowsOwner, InputAction.Left);
            case Keys.Right: return (arrowsOwner, InputAction.Right);
            case Keys.Up: return (arrowsOwner, InputAction.Jump);
            case Keys.Down: return (arrowsOwner, InputAction.Steal);
            case Keys.Enter: return (arrowsOwner, InputAction.Shoot);
            default: return (null, InputAction.None);
        }
    }

    public static void SetInput(PlayerState player, InputAction action, bool isDown)
    {
        switch (action)
        {
            case InputAction.Left: player.MoveLeft = isDown; break;
            case InputAction.Right: player.MoveRight = isDown; break;
            case InputAction.Steal: player.RequestSteal |= isDown; break;
            case InputAction.Jump:
                player.RequestJump |= isDown;
                player.JumpHeld &= isDown;
                break;
            case InputAction.Shoot:
                player.RequestShootStart |= isDown;
                player.RequestShootEnd |= !isDown;
                break;
        }
    }

    public static void ReleaseHumanKeys()
    {
        if (Players.Count < 2)
        {
            return;
        }
        ClearInput(Player1);
        if (Bot == null)
        {
            ClearInput(Player2);
        }
    }

    private static void ClearInput(PlayerState player)
    {
        player.MoveLeft = false;
        player.MoveRight = false;
        player.JumpHeld = false;
        player.Charging = false;
        player.Power = 0f;
    }

    // asks for a whole number until the answer is inside [min..max]
    public static int ReadNumber(int min, int max)
    {
        string hint = $"Enter a whole number {min}-{max}";
        while (true)
        {
            string text = TextPrompt.Show("Round time (sec)", hint, RoundSeconds.ToString());
            if (int.TryParse(text.Trim(), out int value) && value >= min && value <= max)
            {
                return value;
            }
            hint = $"\"{text.Trim()}\" is not valid! Enter a whole number {min}-{max}";
        }
    }
}
