/*
    ======================================================================================================================================
                                               ДОМАШНЄ ЗАВДАННЯ 10 тема: події, записи (record)
    ======================================================================================================================================
*/

using Shop;                                           // Product, PriceWatcher, Address, Order і ParcelPlanner — в окремих файлах

Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.InputEncoding = System.Text.Encoding.UTF8;

// ===================================== РІВЕНЬ 1 =====================================

Product headphones = new Product("Навушники Sony", 2400);
PriceWatcher olena = new PriceWatcher("Олена", 2000);
PriceWatcher andrii = new PriceWatcher("Андрій", 1500);
PriceWatcher iryna = new PriceWatcher("Ірина", 2200);

headphones.PriceDropped += olena.OnPriceDropped;      // без дужок: метод не викликаємо, а додаємо до події
headphones.PriceDropped += andrii.OnPriceDropped;
headphones.PriceDropped += iryna.OnPriceDropped;

decimal[] prices = { 2600, 2100, 1900 };
foreach (decimal price in prices)
{
    Console.WriteLine($"Нова ціна: {price} грн");
    headphones.ChangePrice(price);                    // 2600 — листів немає, 2100 — Ірина, 1900 — Олена та Ірина
}

headphones.PriceDropped -= iryna.OnPriceDropped;      // Ірина вже купила навушники

Console.WriteLine();
Console.Write("Нова ціна від менеджера, грн: ");
if (!int.TryParse(Console.ReadLine(), out int newPrice))
{
    Console.WriteLine("Введіть ціле число");
}
else
{
    try
    {
        headphones.ChangePrice(newPrice);
    }
    catch (ArgumentOutOfRangeException ex)            // 0 або від'ємна ціна
    {
        Console.WriteLine(ex.Message);
    }
}

// ===================================== РІВЕНЬ 2 =====================================

Console.WriteLine();
Order[] orders =
{
    new Order(1042, "Олена", new Address("Київ", "Хрещатик", 22, 5)),
    new Order(1043, "Андрій", new Address("Львів", "Городоцька", 10, 3)),
    new Order(1044, "Максим", new Address("Київ", "Хрещатик", 22, 5))
};

Order newOrder = new Order(1045, "Світлана", new Address("Київ", "Хрещатик", 22, 5));
ParcelPlanner.ShowTogether(orders, newOrder);         // №1042 і №1044

//  6. (Рівень 2) Що стається з початковою адресою Світлани, коли виконується with?
newOrder.Address = newOrder.Address with { Apartment = 8 };
ParcelPlanner.ShowTogether(orders, newOrder);         // адреса інша — окрема посилка

/*
    1. Що доведеться змінити в класі Product, щоб про зниження ціни дізнавався ще й відділ реклами?
    2. Навіщо у виклику PriceDropped?.Invoke(this) стоїть знак ?. ?
    3. Що саме забороняє робити з PriceDropped у Program.cs слово event?
    4. Звідки метод OnPriceDropped знає, на яку ціну чекає саме цей покупець?
    5. (Рівень 2) Чому == вважає рівними дві адреси, створені окремо через new?
    6. (Рівень 2) Що стається з початковою адресою Світлани, коли виконується with?

    ВІДПОВІДІ НА ЧАСТИНУ «ПОЯСНИ» (еталон для розбору)

    1. Нічого. Відділ реклами підписується зовні: headphones.PriceDropped += ... . Product лише повідомляє, що ціна знизилася, і не
       знає, хто це слухає, тому нових підписників можна додавати, не чіпаючи його код.

    2. Поки ніхто не підписався, подія дорівнює null, і звичайний Invoke дав би NullReferenceException. З ?. виклику просто
       не буде: ціна зміниться, а повідомляти нікого.

    3. Викликати подію і присвоїти їй значення через = . Ззовні дозволено лише += і -=. Тому ніхто не розішле листи про знижку,
       якої не було, і випадково не зітре чужі підписки: це може лише сам Product.

    4. Підписали не просто метод, а метод конкретного об'єкта: olena.OnPriceDropped. Делегат запам'ятовує разом з методом і об'єкт,
       тому всередині this — це Олена, а this.DesiredPrice — її 2000 грн.

    5. Address — запис, а записи порівнюються за даними: місто, вулиця, будинок і квартира однакові — отже, адреси рівні. Якби
       Address був звичайним класом, == порівнював би посилання, і жодного збігу не знайшлося б.

    6. Нічого, вона не змінюється. with створює нову адресу — копію з іншою квартирою, а newOrder.Address = ... лише перемикає
       замовлення на цю нову адресу.

*/
