namespace GameStore;

public class Subscription : Product
{
    public int DurationDays { get; private set; }

    public Subscription(string title, decimal price, int durationDays)
        : base(title, price)
    {
        DurationDays = durationDays;
    }

    public override void ShowInfo()
    {
        Console.WriteLine($"  [TELLIMUS]   \"{Title}\"  |  Kestus: {DurationDays} päeva  |  Hind: {Price:F2} €");
    }
}
