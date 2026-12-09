using System;
using System.Globalization;
using System.Text;

internal static class Program
{
    private static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("1 - Квадрат із символу");
            Console.WriteLine("2 - Перевірка числа на паліндром");
            Console.WriteLine("3 - Фільтрація масиву");
            Console.WriteLine("4 - Клас \"Веб-сайт\"");
            Console.WriteLine("5 - Клас \"Журнал\"");
            Console.WriteLine("6 - Клас \"Магазин\"");
            Console.WriteLine("7 - Клас \"Резервуар\"");
            Console.WriteLine("0 - Вихід");
            int choice = ConsoleInput.ReadInt("Ваш вибір: ");

            switch (choice)
            {
                case 1: Task1(); break;
                case 2: Task2(); break;
                case 3: Task3(); break;
                case 4: Task4(); break;
                case 5: Task5(); break;
                case 6: Task6(); break;
                case 7: Task7(); break;
                case 0: return;
                default: Console.WriteLine("Невірний вибір."); break;
            }
        }
    }

    public static void PrintSquare(int side, char symbol)
    {
        for (int i = 0; i < side; i++)
        {
            Console.WriteLine(new string(symbol, side));
        }
    }

    public static bool IsPalindrome(long number)
    {
        if (number < 0) return false;

        long original = number;
        long reversed = 0;
        while (number > 0)
        {
            reversed = reversed * 10 + number % 10;
            number /= 10;
        }
        return original == reversed;
    }

    public static int[] FilterArray(int[] original, int[] filter)
    {
        int[] buffer = new int[original.Length];
        int count = 0;

        foreach (int x in original)
        {
            if (Array.IndexOf(filter, x) < 0)
            {
                buffer[count++] = x;
            }
        }

        int[] result = new int[count];
        Array.Copy(buffer, result, count);
        return result;
    }

    private static void Task1()
    {
        int side = ConsoleInput.ReadInt("Довжина сторони: ", 1, 100);
        char symbol = ConsoleInput.ReadChar("Символ: ");
        PrintSquare(side, symbol);
    }

    private static void Task2()
    {
        long number = ConsoleInput.ReadLong("Введіть число: ");
        Console.WriteLine(IsPalindrome(number));
    }

    private static void Task3()
    {
        int[] original = ConsoleInput.ReadIntArray("Оригінальний масив (через пробіл): ");
        int[] filter = ConsoleInput.ReadIntArray("Масив для фільтрації (через пробіл): ");

        int[] result = FilterArray(original, filter);
        Console.WriteLine(result.Length > 0 ? string.Join(" ", result) : "Результат порожній.");
    }

    private static void Task4()
    {
        WebSite site = new WebSite();
        site.Input();
        Console.WriteLine();
        site.Print();

        Console.WriteLine();
        Console.WriteLine($"Через методи доступу: {site.GetName()} - {site.GetUrl()} ({site.GetIpAddress()})");

        string input = ConsoleInput.ReadString("Нова IP-адреса (Enter - пропустити): ");
        if (input.Length > 0)
        {
            if (site.SetIpAddress(input))
                Console.WriteLine($"IP-адресу змінено: {site.GetIpAddress()}");
            else
                Console.WriteLine("Некоректна IP-адреса, значення не змінено.");
        }
    }

    private static void Task5()
    {
        Magazine magazine = new Magazine();
        magazine.Input();
        Console.WriteLine();
        magazine.Print();

        Console.WriteLine();
        Console.WriteLine($"Через методи доступу: {magazine.GetName()}, заснований {magazine.GetFoundationYear()}, {magazine.GetEmail()}");

        string input = ConsoleInput.ReadString("Новий телефон (Enter - пропустити): ");
        if (input.Length > 0)
        {
            magazine.SetPhone(input);
            Console.WriteLine($"Телефон змінено: {magazine.GetPhone()}");
        }
    }

    private static void Task6()
    {
        Shop shop = new Shop();
        shop.Input();
        Console.WriteLine();
        shop.Print();

        Console.WriteLine();
        Console.WriteLine($"Через методи доступу: {shop.GetName()}, {shop.GetAddress()}, {shop.GetPhone()}");

        string input = ConsoleInput.ReadString("Нова адреса (Enter - пропустити): ");
        if (input.Length > 0)
        {
            shop.SetAddress(input);
            Console.WriteLine($"Адресу змінено: {shop.GetAddress()}");
        }
    }

    private static void Task7()
    {
        Console.WriteLine("Створення резервуара:");
        Console.WriteLine("1 - лише об'єм");
        Console.WriteLine("2 - об'єм і матеріал");
        Console.WriteLine("3 - об'єм, матеріал і стан");
        int mode = ConsoleInput.ReadInt("Ваш вибір: ", 1, 3);

        double volume = ConsoleInput.ReadPositiveDouble("Об'єм: ");
        Reservoir reservoir;

        if (mode == 1)
        {
            reservoir = new Reservoir(volume);
        }
        else
        {
            string material = ConsoleInput.ReadNonEmpty("Матеріал: ");
            if (mode == 2)
            {
                reservoir = new Reservoir(volume, material);
            }
            else
            {
                Console.WriteLine("1 - заповнений");
                Console.WriteLine("2 - порожній");
                bool filled = ConsoleInput.ReadInt("Стан: ", 1, 2) == 1;
                reservoir = new Reservoir(volume, material, filled);
            }
        }

        while (true)
        {
            Console.WriteLine();
            reservoir.Print();
            Console.WriteLine("1 - долити задану кількість");
            Console.WriteLine("2 - заповнити повністю");
            Console.WriteLine("3 - злити задану кількість");
            Console.WriteLine("4 - спустошити повністю");
            Console.WriteLine("0 - назад");
            int action = ConsoleInput.ReadInt("Ваш вибір: ");

            if (action == 0) return;

            switch (action)
            {
                case 1:
                {
                    double overflow = reservoir.Fill(ConsoleInput.ReadPositiveDouble("Кількість: "));
                    if (overflow > 0)
                        Console.WriteLine($"Переповнення! Резервуар заповнено повністю, не вмістилося: {overflow.ToString("0.####", CultureInfo.InvariantCulture)}");
                    break;
                }
                case 2:
                    reservoir.Fill();
                    break;
                case 3:
                {
                    double shortage = reservoir.Empty(ConsoleInput.ReadPositiveDouble("Кількість: "));
                    if (shortage > 0)
                        Console.WriteLine($"Недостатньо вмісту! Резервуар спустошено повністю, бракувало: {shortage.ToString("0.####", CultureInfo.InvariantCulture)}");
                    break;
                }
                case 4:
                    reservoir.Empty();
                    break;
                default:
                    Console.WriteLine("Невірний вибір.");
                    break;
            }
        }
    }
}
