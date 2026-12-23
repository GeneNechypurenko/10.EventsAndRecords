namespace Shop;

// Рівень 1
internal class Product
{
    public string Name { get; }
    public decimal Price { get; private set; }

    //  1. Що доведеться змінити в класі Product, щоб про зниження ціни дізнавався ще й відділ реклами?
    //  3. Що саме забороняє робити з PriceDropped у Program.cs слово event?
    public event Action<Product>? PriceDropped;

    public Product(string name, decimal price)
    {
        this.Name = name;
        this.Price = price;
    }

    public void ChangePrice(decimal newPrice)
    {
        if (newPrice <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(newPrice), "Ціна має бути більшою за 0");
        }
        decimal oldPrice = this.Price;
        this.Price = newPrice;                        // спершу нова ціна, потім подія: підписники мають побачити вже нову
        if (newPrice < oldPrice)
        {
            //  2. Навіщо у виклику PriceDropped?.Invoke(this) стоїть знак ?. ?
            this.PriceDropped?.Invoke(this);
        }
    }
}
