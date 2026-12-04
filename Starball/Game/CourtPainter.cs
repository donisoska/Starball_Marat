namespace Starball;

// Draws the side view of the court from the static state of the Game class.
public static class CourtPainter
{
    private static readonly Font HudFont = new("Consolas", 14, FontStyle.Bold);
    private static readonly Font HelpFont = new("Consolas", 11);
    private static readonly Font MessageFont = new("Consolas", 28, FontStyle.Bold);
    private static readonly Color Skin = Color.FromArgb(240, 200, 150);
    private static readonly Color SkinDark = Color.FromArgb(215, 170, 120);

    public static void Paint(Graphics g, Size size)
    {
        g.Clear(UiStyle.Background);
        float scale = Math.Min(size.Width / (float)GameConstants.WorldWidth,
                               size.Height / (float)GameConstants.WorldHeight);
        if (scale <= 0f || Game.Players.Count < 2)
        {
            return;
        }
        g.TranslateTransform((size.Width - GameConstants.WorldWidth * scale) / 2f,
                             (size.Height - GameConstants.WorldHeight * scale) / 2f);
        g.ScaleTransform(scale, scale);
        g.SetClip(new RectangleF(0, 0, GameConstants.WorldWidth, GameConstants.WorldHeight));
        DrawScene(g);
    }

    private static void DrawScene(Graphics g)
    {
        DrawBackground(g);
        DrawHoops(g);
        foreach (PlayerState player in Game.Players)
        {
            DrawPlayer(g, player);
        }
        DrawBall(g);
        DrawHud(g);
    }

    private static void FillRect(Graphics g, Color color, float x, float y, float w, float h)
    {
        using var brush = new SolidBrush(color);
        g.FillRectangle(brush, x, y, w, h);
    }

    private static void DrawBackground(Graphics g)
    {
        int floor = GameConstants.FloorY;
        int width = GameConstants.WorldWidth;
        FillRect(g, Color.FromArgb(40, 40, 90), 0, 0, width, floor);
        for (int i = 0; i < 25; i++)
        {
            FillRect(g, Color.FromArgb(120, 120, 180), (i * 97) % width, (i * 53) % 300, 3, 3);
        }
        FillRect(g, Color.FromArgb(160, 90, 40), 0, floor, width, GameConstants.WorldHeight - floor);
        FillRect(g, Color.White, 0, floor, width, 4);
        DrawThreePointLines(g);
    }

    private static void DrawThreePointLines(Graphics g)
    {
        int floor = GameConstants.FloorY;
        int left = GameConstants.ThreePointLineLeft;
        int right = GameConstants.ThreePointLineRight;
        FillRect(g, Color.White, left - 2, floor, 4, GameConstants.WorldHeight - floor);
        FillRect(g, Color.White, right - 2, floor, 4, GameConstants.WorldHeight - floor);
        g.DrawString("P1 3 PTS", HudFont, Brushes.White, left - 120, floor + 15);
        g.DrawString("2 PTS", HudFont, Brushes.White, 468, floor + 15);
        g.DrawString("P2 3 PTS", HudFont, Brushes.White, right + 15, floor + 15);
    }

    private static void DrawHoops(Graphics g)
    {
        DrawRightHoop(g);
        var state = g.Save();
        g.TranslateTransform(GameConstants.WorldWidth, 0f);
        g.ScaleTransform(-1f, 1f);
        DrawRightHoop(g);
        g.Restore(state);
    }

    private static void DrawRightHoop(Graphics g)
    {
        Hoop hoop = Hoop.Right;
        FillRect(g, Color.Gray, hoop.BoardFaceX + 2, 260, 8, GameConstants.FloorY - 260);
        FillRect(g, Color.White, hoop.BoardFaceX, 160, 8, 100);
        FillRect(g, Color.OrangeRed, hoop.BoardFaceX - 2, 225, 4, 20);
        DrawNet(g, hoop);
        FillRect(g, Color.OrangeRed, hoop.RimLeft, GameConstants.RimY - 2, hoop.RimRight - hoop.RimLeft, 5);
    }

    private static void DrawNet(Graphics g, Hoop hoop)
    {
        using var pen = new Pen(Color.WhiteSmoke, 1);
        float top = GameConstants.RimY + 4f;
        float bottom = GameConstants.RimY + 40f;
        g.DrawLine(pen, hoop.RimLeft + 2, top, hoop.RimLeft + 12, bottom);
        g.DrawLine(pen, hoop.RimRight - 2, top, hoop.RimRight - 12, bottom);
        g.DrawLine(pen, hoop.RimLeft + 2, top, hoop.RimRight - 12, bottom);
        g.DrawLine(pen, hoop.RimRight - 2, top, hoop.RimLeft + 12, bottom);
    }

    private static void DrawPlayer(Graphics g, PlayerState player)
    {
        float shadowWidth = Math.Max(16f, 44f - player.Z / 4f);
        FillRect(g, Color.FromArgb(80, 0, 0, 0), player.X - shadowWidth / 2f, GameConstants.FloorY - 3, shadowWidth, 6);

        var state = g.Save();
        g.TranslateTransform(player.X, GameConstants.FloorY - player.Z);
        g.ScaleTransform(player.Facing, 1f);
        DrawBody(g, player);
        DrawArms(g, player);
        g.Restore(state);
    }

    private static void DrawBody(Graphics g, PlayerState player)
    {
        bool step = player.IsWalking && !player.InAir && (Game.Frame / 8) % 2 == 0;
        float shift = player.IsWalking && !player.InAir ? (step ? 3f : -3f) : 0f;
        FillRect(g, Skin, -10 + shift, -20, 7, 16);                 // back leg
        FillRect(g, Skin, 3 - shift, -20, 7, 16);                   // front leg
        FillRect(g, Color.White, -10 + shift, -4, 10, 4);           // shoes
        FillRect(g, Color.White, 3 - shift, -4, 10, 4);
        FillRect(g, player.ShortsColor, -12, -32, 24, 13);          // shorts
        FillRect(g, player.JerseyColor, -12, -54, 24, 22);          // jersey
        FillRect(g, Color.White, -12, -46, 24, 3);                  // stripe
        FillRect(g, Skin, -8, -70, 16, 16);                         // head
        FillRect(g, player.HairColor, -9, -73, 18, 6);              // hair
        FillRect(g, Color.Black, 3, -64, 3, 3);                     // eye
    }

    private static void DrawArms(Graphics g, PlayerState player)
    {
        using var farArm = new Pen(SkinDark, 5);
        using var nearArm = new Pen(Skin, 6);
        if (Game.GameBall.Holder == player)
        {
            // both arms reach the ball (local coordinates of the player)
            float bx = (Game.GameBall.X - player.X) * player.Facing;
            float by = Game.GameBall.Y - (GameConstants.FloorY - player.Z);
            g.DrawLine(farArm, 6, -51, bx - 5, by - 3);
            g.DrawLine(nearArm, 8, -47, bx - 5, by + 3);
            return;
        }
        g.DrawLine(farArm, 6, -51, 10, -84);                        // arms up (defence)
        g.DrawLine(nearArm, 9, -47, 15, -82);
    }

    private static void DrawBall(Graphics g)
    {
        Ball ball = Game.GameBall;
        float r = GameConstants.BallRadius;
        using var brush = new SolidBrush(Color.FromArgb(230, 110, 20));
        using var pen = new Pen(Color.Black, 2);
        g.FillEllipse(brush, ball.X - r, ball.Y - r, r * 2f, r * 2f);
        g.DrawEllipse(pen, ball.X - r, ball.Y - r, r * 2f, r * 2f);
        g.DrawLine(pen, ball.X - r, ball.Y, ball.X + r, ball.Y);
        g.DrawLine(pen, ball.X, ball.Y - r, ball.X, ball.Y + r);
    }

    private static void DrawHud(Graphics g)
    {
        DrawPowerBar(g, Game.Player1, 20);
        DrawPowerBar(g, Game.Player2, GameConstants.WorldWidth - 240);
        DrawHelp(g);
        DrawMessage(g, Game.Player1, 250f);
        DrawMessage(g, Game.Player2, 750f);
    }

    private static void DrawHelp(Graphics g)
    {
        if (Game.Settings.Mode == GameMode.TwoPlayers)
        {
            g.DrawString("P1: A/D move, W jump (hold = higher), SPACE shoot, S steal", HelpFont, Brushes.LightGray, 20, 76);
            g.DrawString("P2: Left/Right move, Up jump (hold = higher), ENTER shoot, Down steal", HelpFont, Brushes.LightGray, 20, 94);
            return;
        }
        g.DrawString("A/D or arrows move, W/Up jump (hold = higher), SPACE/ENTER shoot, S/Down steal", HelpFont, Brushes.LightGray, 20, 76);
        g.DrawString("Jump high near the hoop with the ball = DUNK. Hold shoot key, release to throw.", HelpFont, Brushes.LightGray, 20, 94);
    }

    private static void DrawPowerBar(Graphics g, PlayerState player, float x)
    {
        FillRect(g, Color.White, x - 2, 18, 224, 22);
        FillRect(g, Color.Black, x, 20, 220, 18);
        FillRect(g, Color.Orange, x, 20, 220 * player.Power, 18);
        g.DrawString(player.Name, HudFont, Brushes.White, x, 44);
    }

    private static void DrawMessage(Graphics g, PlayerState player, float centerX)
    {
        if (player.MessageFrames <= 0)
        {
            return;
        }
        SizeF size = g.MeasureString(player.Message, MessageFont);
        g.DrawString(player.Message, MessageFont, Brushes.Gold, centerX - size.Width / 2f, 130);
    }
}
