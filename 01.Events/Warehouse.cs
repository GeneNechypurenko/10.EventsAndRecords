namespace Shop;

// Ще один підписник: реагує на ту саму подію по-своєму
internal static class Warehouse
{
    public static void Pack(Order order)
    {
        if (order.Status == OrderStatus.Paid)         // склад цікавить лише оплата
        {
            Console.WriteLine($"   Склад: пакуємо замовлення №{order.Number}");
        }
    }
}
