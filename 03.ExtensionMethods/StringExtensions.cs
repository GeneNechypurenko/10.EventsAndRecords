namespace Shop;

internal static class StringExtensions
{
    // Перший параметр — рядок, на якому викликали метод; решту передають у дужках: name.Shorten(20)
    public static string Shorten(this string text, int maxLength)
    {
        if (text.Length <= maxLength)
        {
            return text;
        }
        return text[..maxLength] + "...";
    }
}
