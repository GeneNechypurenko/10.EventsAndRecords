
/*
    1. Оголосіть клас Product з автовластивостями string Name { get; }, decimal Price { get; private set; }, конструктором і подією
       public event Action<Product>? PriceDropped.
    2. Додайте метод void ChangePrice(decimal newPrice): якщо newPrice не більша за 0 — киньте ArgumentOutOfRangeException. Інакше
       запам'ятайте стару ціну, збережіть нову і викличте подію, але лише тоді, коли нова ціна менша за стару.
 */

internal class Product
{
    public string Name { get; }

    public decimal Price { get; private set; }

    public event Action<Product>? PriceDropped;

    public Product(string name, decimal price)
    {
        Name = name;
        Price = price;
    }

    public void ChangePrice(decimal newPrice)
    {
        if(newPrice < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(newPrice));
        }
        decimal oldPrice = Price;
        Price = newPrice;
        PriceDropped?.Invoke(this);
    }
}

