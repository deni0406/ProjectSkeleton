using Silk.NET.Maths;
using Silk.NET.SDL;

namespace TheAdventure.Models;

public class PlayerObject : RenderableGameObject
{
    private const int Speed = 140;

    public int Health { get; private set; } = 3;

    public PlayerObject((int X, int Y) position)
        : base(position, 40, 40)
    {
    }

    public void Move(
        bool up,
        bool down,
        bool left,
        bool right,
        double deltaTime
    )
    {
        var pixelsToMove = (int)(Speed * deltaTime);

        var x = Position.X;
        var y = Position.Y;

        if (up)
        {
            y -= pixelsToMove;
        }

        if (down)
        {
            y += pixelsToMove;
        }

        if (left)
        {
            x -= pixelsToMove;
        }

        if (right)
        {
            x += pixelsToMove;
        }

        x = Math.Clamp(x, 0, 760);
        y = Math.Clamp(y, 0, 760);

        Position = (x, y);
    }

    public void TakeDamage()
    {
        if (Health > 0)
        {
            Health--;
        }
    }

    public void Heal()
    {
        if (Health < 3)
        {
            Health++;
        }
    }

    public override void Render(IntPtr renderer)
    {
        unsafe
        {
            var sdl = new Sdl(new SdlContext());

            Rectangle<int> rect = new(
                Position.X,
                Position.Y,
                Width,
                Height
            );

            sdl.SetRenderDrawColor(
                (Renderer*)renderer,
                0,
                0,
                255,
                255
            );

            sdl.RenderFillRect(
                (Renderer*)renderer,
                &rect
            );
        }
    }
}