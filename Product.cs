namespace GameStore;

public abstract class Product
{
    public string Title { get; private set; }

    private decimal _price;
    public decimal Price
    {
        get => _price;
        set
        {
            if (value < 0)
                throw new ArgumentException($"Hind ei tohi olla negatiivne! Sisestatud: {value}");
            _price = value;
        }
    }

    protected Product(string title, decimal price)
    {
        Title = title;
        Price = price;
    }

    public abstract void ShowInfo();
}
