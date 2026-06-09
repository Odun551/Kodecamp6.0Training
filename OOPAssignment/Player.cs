// Task 5 – Interfaces in Practice



namespace OOPAssignment;

public interface IMovable
{
    int Speed { get; }
    void Move(int x, int y);
}

public interface ISaveable
{
    void Save();
}

public class Player : IMovable, ISaveable
{
    public int Speed { get; }

    public Player(int speed)
    {
        Speed = speed;
    }

    public void Move(int x, int y)
    {
        Console.WriteLine($"Player moved to ({x}, {y}) at speed {Speed}.");
    }

    public void Save()
    {
        Console.WriteLine("Player data saved.");
    }
}
