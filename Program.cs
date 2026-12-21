using CSDZ3;

//Задание 1
var square = new Square(10,'C');
square.Build();
square.Show();

//Задание 2
Console.WriteLine(Palindrome.IsPalindrome(1221));
Console.WriteLine(Palindrome.IsPalindrome(3443));
Console.WriteLine(Palindrome.IsPalindrome(7854));
Console.WriteLine(Palindrome.IsPalindrome(-1221));

//Задание 3
ArrayFilter filter = new ArrayFilter();

filter.GenerateArrays();   // случайная генерация массивов
filter.ShowArrays();       // показываем массивы
int[] result = filter.Filter();
Console.WriteLine("Результат:             " + string.Join(" ", result));

//Задание 4 и далее

Website site = new Website();
Console.WriteLine("--- Веб-сайт ---");
site.InputData();

//site.SetName("AVADACEDAVRA!");
//site.PrintData();

Journal journal = new Journal();
Console.WriteLine("--- Журнал ---");
journal.InputData();

Shop shop = new Shop();
Console.WriteLine("--- Магазин ---");
shop.InputData();

Console.WriteLine();
Console.WriteLine("========== Данные ==========");
site.PrintData();
Console.WriteLine();
journal.PrintData();
Console.WriteLine();
shop.PrintData();

// Доступ к отдельным полям через методы
Console.WriteLine();
Console.WriteLine("Название сайта: " + site.GetName());
Console.WriteLine("IP-адрес сайта: " + site.GetIpAddress());
Console.WriteLine("E-mail журнала: " + journal.GetEmail());
Console.WriteLine("Телефон магазина: " + shop.GetPhone());