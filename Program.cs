using System;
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
            Console.WriteLine("1 - Рядок із цифр у int");
            Console.WriteLine("2 - Двійковий рядок у десяткове число");
            Console.WriteLine("3 - Клас \"Кредитна картка\"");
            Console.WriteLine("4 - Добуток чисел у виразі");
            Console.WriteLine("0 - Вихід");
            int choice = ConsoleInput.ReadInt("Ваш вибір: ");

            switch (choice)
            {
                case 1: Task1(); break;
                case 2: Task2(); break;
                case 3: Task3(); break;
                case 4: Task4(); break;
                case 0: return;
                default: Console.WriteLine("Невірний вибір."); break;
            }
        }
    }

    private static void Task1()
    {
        string text = ConsoleInput.ReadString("Введіть набір цифр 0-9: ");

        try
        {
            Console.WriteLine($"Число: {Converters.DigitsToInt(text)}");
        }
        catch (OverflowException)
        {
            Console.WriteLine($"Переповнення: число виходить за межі int ({int.MinValue}..{int.MaxValue}).");
        }
        catch (FormatException ex)
        {
            Console.WriteLine($"Неправильне введення: {ex.Message}");
        }
    }

    private static void Task2()
    {
        string text = ConsoleInput.ReadString("Введіть набір 0 і 1: ");

        try
        {
            Console.WriteLine($"Десяткове число: {Converters.BinaryToInt(text)}");
        }
        catch (OverflowException)
        {
            Console.WriteLine($"Переповнення: число виходить за межі int ({int.MinValue}..{int.MaxValue}).");
        }
        catch (FormatException ex)
        {
            Console.WriteLine($"Неправильне введення: {ex.Message}");
        }
    }

    private static void Task3()
    {
        string number = ConsoleInput.ReadString("Номер картки (16 цифр): ");
        string owner = ConsoleInput.ReadString("ПІБ власника: ");
        string cvc = ConsoleInput.ReadString("CVC (3 цифри): ");
        string expiry = ConsoleInput.ReadString("Діє до (мм/рр): ");
        string balance = ConsoleInput.ReadString("Баланс: ");

        try
        {
            decimal parsedBalance;
            if (!decimal.TryParse(balance.Replace(',', '.'), System.Globalization.NumberStyles.Number,
                                  System.Globalization.CultureInfo.InvariantCulture, out parsedBalance))
                throw new FormatException("Баланс має бути числом.");

            CreditCard card = new CreditCard(number, owner, cvc, CreditCard.ParseExpiration(expiry), parsedBalance);
            Console.WriteLine();
            Console.WriteLine("Картку створено:");
            Console.WriteLine(card);
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Невірне значення: {ex.Message}");
        }
        catch (FormatException ex)
        {
            Console.WriteLine($"Невірний формат: {ex.Message}");
        }
    }

    private static void Task4()
    {
        string expression = ConsoleInput.ReadString("Введіть вираз (наприклад, 3*2*1*4): ");

        try
        {
            Console.WriteLine($"Результат: {Converters.MultiplyExpression(expression)}");
        }
        catch (OverflowException)
        {
            Console.WriteLine("Переповнення: результат виходить за допустимі межі.");
        }
        catch (FormatException ex)
        {
            Console.WriteLine($"Неправильне введення: {ex.Message}");
        }
    }
}
