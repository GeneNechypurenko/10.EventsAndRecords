namespace Shop;

// Рівень 2
internal static class ParcelPlanner
{
    public static void ShowTogether(Order[] orders, Order newOrder)
    {
        //  5. (Рівень 2) Чому == вважає рівними дві адреси, створені окремо через new?
        Order[] together = Array.FindAll(orders, order => order.Address == newOrder.Address);
        if (together.Length == 0)
        {
            Console.WriteLine($"Замовлення №{newOrder.Number} їде окремою посилкою");
            return;
        }
        Console.WriteLine($"Замовлення №{newOrder.Number} можна відправити разом з:");
        foreach (Order order in together)
        {
            Console.WriteLine($"   №{order.Number}, {order.Customer}");
        }
    }
}
