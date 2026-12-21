namespace Shop;

// Підписник: метод ReceiveSms підходить під Action<Order>
internal class User
{
    public string Name { get; }

    public User(string name)
    {
        this.Name = name;
    }

    public void ReceiveSms(Order order) => Console.WriteLine($"   SMS для {this.Name}: замовлення №{order.Number} — {order.Status}");
}
