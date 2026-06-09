namespace GameStore;

public class Game : Product, IDownloadable
{
    public string Genre { get; private set; }

    public Game(string title, decimal price, string genre)
        : base(title, price)
    {
        Genre = genre;
    }

    public override void ShowInfo()
    {
        Console.WriteLine($"  [MÄNG]       \"{Title}\"  |  Žanr: {Genre}  |  Hind: {Price:F2} €");
    }

    public void Download()
    {
        Console.WriteLine($"  ⬇  Mäng \"{Title}\" laaditakse alla...");
    }
}
