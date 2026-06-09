namespace GameStore;

public class User
{
    public string Username { get; private set; }
    private List<Product> _teek = new List<Product>();

    public User(string username)
    {
        Username = username;
    }

    public bool IsOwned(Product toode) => _teek.Contains(toode);

    public void Purchase(Product toode)
    {
        if (IsOwned(toode))
        {
            Console.WriteLine($"  ⚠  \"{toode.Title}\" on juba sinu teegis!");
            return;
        }
        _teek.Add(toode);
        Console.WriteLine($"  ✅  Ostsid \"{toode.Title}\" ({toode.Price:F2} €). Lisatud teeki.");
    }

    public void DownloadProduct(Product toode)
    {
        if (!IsOwned(toode))
        {
            Console.WriteLine($"  ❌  \"{toode.Title}\" ei ole sinu teegis. Osta esmalt!");
            return;
        }
        if (toode is IDownloadable allalaaditav)
            allalaaditav.Download();
        else
            Console.WriteLine($"  ℹ  \"{toode.Title}\" ei ole allalaaditav (teenus).");
    }

    public List<Product> GetLibrary() => new List<Product>(_teek);

    public void ShowLibrary()
    {
        Console.WriteLine($"\n  📚 {Username} teek ({_teek.Count} toodet):");
        if (_teek.Count == 0) { Console.WriteLine("  (tühi)"); return; }
        foreach (var p in _teek)
            p.ShowInfo();
    }
}
