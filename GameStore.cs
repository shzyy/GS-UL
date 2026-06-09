namespace GameStore;

public class GameStore
{
    private List<Product> _catalog = new List<Product>();
    public string StoreName { get; private set; }

    public GameStore(string name) { StoreName = name; }

    public void AddProduct(Product p) => _catalog.Add(p);

    public bool RemoveProduct(string title)
    {
        var toode = FindByTitle(title);
        if (toode == null) return false;
        _catalog.Remove(toode);
        return true;
    }

    public void ShowCatalog()
    {
        Console.WriteLine($"\n  🏪 {StoreName} — kataloog ({_catalog.Count} toodet):");
        Console.WriteLine("  " + new string('─', 53));
        foreach (var p in _catalog)
            p.ShowInfo();
        Console.WriteLine("  " + new string('─', 53));
    }

    public Product? FindByTitle(string title) =>
        _catalog.Find(p => p.Title.Equals(title, StringComparison.OrdinalIgnoreCase));

    public List<Product> GetCatalog() => new List<Product>(_catalog);
}
