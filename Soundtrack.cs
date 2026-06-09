namespace GameStore;

public class Soundtrack : Product, IDownloadable
{
    public string GameTitle { get; private set; }

    public Soundtrack(string title, decimal price, string gameTitle)
        : base(title, price)
    {
        GameTitle = gameTitle;
    }

    public override void ShowInfo()
    {
        Console.WriteLine($"  [SOUNDTRACK] \"{Title}\"  |  Mäng: {GameTitle}  |  Hind: {Price:F2} €");
    }

    public void Download()
    {
        Console.WriteLine($"  ⬇  Soundtrack \"{Title}\" laaditakse alla...");
    }
}
