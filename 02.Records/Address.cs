namespace Shop;

// Запис в один рядок: компілятор сам створить конструктор, три властивості лише для читання, ToString, Equals і ==.
// Назви параметрів — з великої літери, бо це водночас назви властивостей
internal record Address(string City, string Street, int Building);
