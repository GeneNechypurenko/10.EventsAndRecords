
/*
     3. Оголосіть клас PriceWatcher — покупець, який стежить за ціною: автовластивості string Name { get; },
       decimal DesiredPrice { get; } і конструктор. Метод void OnPriceDropped(Product product): якщо ціна товару не більша за
       DesiredPrice, виводить «Лист для Олена: «Навушники Sony» тепер коштує 1900 грн».
 */

internal class PriceWatcher
{
    public string? Name { get; }

    public decimal DesiredPrice { get; }

    public void OnPriceDropped(Product product)
    {
        if(product.Price < DesiredPrice)
        {
            Console.WriteLine($"Лист для {Name}: {product.Name} тепер коштує {product.Price} грн.");
        }
    }
}
