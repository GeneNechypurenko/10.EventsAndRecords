namespace Shop;

// Рівень 2
internal class Order
{
    public int Number { get; }
    public string Customer { get; }
    public Address Address { get; set; }

    public Order(int number, string customer, Address address)
    {
        this.Number = number;
        this.Customer = customer;
        this.Address = address;
    }
}
