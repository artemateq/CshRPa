using System;
using System.Text;

internal static class Program
{
    private static Money a = new Money(100, 50);
    private static Money b = new Money(20, 25);

    private static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        while (true)
        {
            Console.WriteLine();
            Console.WriteLine($"A = {a}");
            Console.WriteLine($"B = {b}");
            Console.WriteLine("1  - задати суму A");
            Console.WriteLine("2  - задати суму B");
            Console.WriteLine("3  - A + B");
            Console.WriteLine("4  - A - B");
            Console.WriteLine("5  - B - A");
            Console.WriteLine("6  - A * ціле число");
            Console.WriteLine("7  - A / ціле число");
            Console.WriteLine("8  - A++ (+1 копійка)");
            Console.WriteLine("9  - A-- (-1 копійка)");
            Console.WriteLine("10 - порівняння A і B");
            Console.WriteLine("0  - вихід");
            int choice = ConsoleInput.ReadInt("Ваш вибір: ");

            if (choice == 0) return;

            try
            {
                switch (choice)
                {
                    case 1: a = ReadMoney("Сума A"); break;
                    case 2: b = ReadMoney("Сума B"); break;
                    case 3: Console.WriteLine($"A + B = {a + b}"); break;
                    case 4: Console.WriteLine($"A - B = {a - b}"); break;
                    case 5: Console.WriteLine($"B - A = {b - a}"); break;
                    case 6:
                    {
                        int factor = ConsoleInput.ReadInt("Множник: ");
                        Console.WriteLine($"A * {factor} = {a * factor}");
                        break;
                    }
                    case 7:
                    {
                        int divisor = ConsoleInput.ReadInt("Дільник: ");
                        Console.WriteLine($"A / {divisor} = {a / divisor}");
                        break;
                    }
                    case 8:
                        a++;
                        Console.WriteLine($"A після ++: {a}");
                        break;
                    case 9:
                        a--;
                        Console.WriteLine($"A після --: {a}");
                        break;
                    case 10: Compare(); break;
                    default: Console.WriteLine("Невірний вибір."); break;
                }
            }
            catch (BankruptException ex)
            {
                Console.WriteLine($"Виняток \"Банкрут\": {ex.Message}");
            }
            catch (DivideByZeroException ex)
            {
                Console.WriteLine($"Помилка: {ex.Message}");
            }
            catch (OverflowException)
            {
                Console.WriteLine("Помилка: сума занадто велика.");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Помилка: {ex.Message}");
            }
        }
    }

    private static Money ReadMoney(string title)
    {
        long hryvnias = ConsoleInput.ReadLong($"{title}: гривні: ");
        int kopecks = ConsoleInput.ReadInt($"{title}: копійки: ");
        return new Money(hryvnias, kopecks);
    }

    private static void Compare()
    {
        Console.WriteLine($"A < B: {a < b}");
        Console.WriteLine($"A > B: {a > b}");
        Console.WriteLine($"A == B: {a == b}");
        Console.WriteLine($"A != B: {a != b}");
    }
}
