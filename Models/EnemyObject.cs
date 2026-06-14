using Silk.NET.Maths;
using Silk.NET.SDL;

namespace TheAdventure.Models;

public class EnemyObject : RenderableGameObject
{
    private const int Speed = 70;

    public EnemyObject((int X, int Y) position)
        : base(position, 40, 40)
    {
    }

    public void FollowPlayer(
        (int X, int Y) playerPosition,
        double deltaTime
    )
    {
        var pixelsToMove = (int)(Speed * deltaTime);

        var x = Position.X;
        var y = Position.Y;

        if (playerPosition.X < x)
        {
            x -= pixelsToMove;
        }

        if (playerPosition.X > x)
        {
            x += pixelsToMove;
        }

        if (playerPosition.Y < y)
        {
            y -= pixelsToMove;
        }

        if (playerPosition.Y > y)
        {
            y += pixelsToMove;
        }

        Position = (x, y);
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
                180,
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