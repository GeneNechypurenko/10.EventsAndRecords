namespace Shop;

// Рівень 1
internal class PriceWatcher
{
    public string Name { get; }
    public decimal DesiredPrice { get; }

    public PriceWatcher(string name, decimal desiredPrice)
    {
        this.Name = name;
        this.DesiredPrice = desiredPrice;
    }

    //  4. Звідки метод OnPriceDropped знає, на яку ціну чекає саме цей покупець?
    public void OnPriceDropped(Product product)
    {
        if (product.Price <= this.DesiredPrice)
        {
            Console.WriteLine($"Лист для {this.Name}: «{product.Name}» тепер коштує {product.Price} грн");
        }
    }
}
