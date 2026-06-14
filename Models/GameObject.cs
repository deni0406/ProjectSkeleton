namespace TheAdventure.Models;

public abstract class GameObject
{
    private static int _nextId;

    public int Id { get; }

    public (int X, int Y) Position { get; set; }

    protected GameObject((int X, int Y) position)
    {
        Id = Interlocked.Increment(ref _nextId);
        Position = position;
    }
}