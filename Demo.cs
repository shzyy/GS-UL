namespace GameStore;

public class Demo : Product, IDownloadable
{
    public Demo(string title) : base(title, 0m) { }

    public override void ShowInfo()
    {
        Console.WriteLine($"  [DEMO]       \"{Title}\"  |  Tasuta");
    }

    public void Download()
    {
        Console.WriteLine($"  ⬇  Demo \"{Title}\" laaditakse alla...");
    }
}
