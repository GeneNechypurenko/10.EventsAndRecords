namespace Shop;

// Замовлення — клас: у нього є номер, і його дані змінюються. Адреса — запис: це просто дані
internal class Order
{
    public int Number { get; }
    public Address Address { get; set; }

    public Order(int number, Address address)
    {
        this.Number = number;
        this.Address = address;
    }
}
