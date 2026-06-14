namespace TheAdventure.Models;

public abstract class RenderableGameObject : GameObject
{
    public int Width { get; }

    public int Height { get; }

    protected RenderableGameObject(
        (int X, int Y) position,
        int width,
        int height
    ) : base(position)
    {
        Width = width;
        Height = height;
    }

    public virtual void Update(double deltaTime)
    {
    }

    public abstract void Render(IntPtr renderer);
}