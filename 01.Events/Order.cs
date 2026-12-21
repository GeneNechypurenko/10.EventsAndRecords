namespace Shop;

// Видавець: повідомляє про зміну статусу, але не знає, хто це слухає
internal class Order
{
    public int Number { get; }
    public OrderStatus Status { get; private set; }

    // Подія: підписатися може будь-який метод, який приймає Order і нічого не повертає (Action<Order>).
    // Знак ? — бо поки підписників немає, подія дорівнює null
    public event Action<Order>? StatusChanged;

    public Order(int number)
    {
        this.Number = number;
        this.Status = OrderStatus.New;
    }

    public void ChangeStatus(OrderStatus status)
    {
        this.Status = status;                         // спершу змінюємо дані, потім повідомляємо
        this.StatusChanged?.Invoke(this);             // this — «це замовлення»: підписники бачать, що саме змінилося
    }
}
