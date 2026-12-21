namespace Shop;

internal static class DecimalExtensions
{
    // this перед першим параметром робить метод розширенням: його викликають на самому числі — price.ToPrice()
    public static string ToPrice(this decimal price) => $"{price:N2} грн";
}
