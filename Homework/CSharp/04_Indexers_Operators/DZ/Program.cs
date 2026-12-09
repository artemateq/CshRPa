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
            Console.WriteLine("1 - Список книг для прочитання");
            Console.WriteLine("2 - Клас Fraction");
            Console.WriteLine("0 - Вихід");
            int choice = ConsoleInput.ReadInt("Ваш вибір: ");

            try
            {
                switch (choice)
                {
                    case 1: Task1(); break;
                    case 2: Task2(); break;
                    case 0: return;
                    default: Console.WriteLine("Невірний вибір."); break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Помилка: {ex.Message}");
            }
        }
    }

    private static void Task1()
    {
        ReadingList list = new ReadingList();

        while (true)
        {
            Console.WriteLine();
            Console.WriteLine($"Книжок у списку: {list.Count}");
            Console.WriteLine("1 - додати книжку");
            Console.WriteLine("2 - видалити книжку за назвою");
            Console.WriteLine("3 - видалити книжку за номером");
            Console.WriteLine("4 - перевірити, чи є книжка у списку");
            Console.WriteLine("5 - знайти книжку за назвою");
            Console.WriteLine("6 - показати книжку за номером");
            Console.WriteLine("7 - показати весь список");
            Console.WriteLine("0 - назад");
            int action = ConsoleInput.ReadInt("Ваш вибір: ");

            try
            {
                switch (action)
                {
                    case 1:
                    {
                        Book book = new Book(
                            ConsoleInput.ReadNonEmpty("Назва: "),
                            ConsoleInput.ReadNonEmpty("Автор: "),
                            ConsoleInput.ReadInt("Рік видання: "));

                        if (list.Contains(book))
                        {
                            Console.WriteLine("Така книжка вже є у списку.");
                        }
                        else
                        {
                            list = list + book;
                            Console.WriteLine("Книжку додано.");
                        }
                        break;
                    }
                    case 2:
                    {
                        Book book = list[ConsoleInput.ReadNonEmpty("Назва: ")];
                        if (book == null)
                        {
                            Console.WriteLine("Такої книжки немає у списку.");
                        }
                        else
                        {
                            list -= book;
                            Console.WriteLine("Книжку видалено.");
                        }
                        break;
                    }
                    case 3:
                    {
                        Book book = list[ConsoleInput.ReadInt("Номер: ") - 1];
                        list -= book;
                        Console.WriteLine("Книжку видалено.");
                        break;
                    }
                    case 4:
                        Console.WriteLine(list.Contains(ConsoleInput.ReadNonEmpty("Назва: "))
                            ? "Так, книжка є у списку."
                            : "Ні, такої книжки у списку немає.");
                        break;
                    case 5:
                    {
                        Book book = list[ConsoleInput.ReadNonEmpty("Назва: ")];
                        Console.WriteLine(book == null ? "Книжку не знайдено." : book.ToString());
                        break;
                    }
                    case 6:
                        Console.WriteLine(list[ConsoleInput.ReadInt("Номер: ") - 1]);
                        break;
                    case 7:
                        list.Print();
                        break;
                    case 0:
                        return;
                    default:
                        Console.WriteLine("Невірний вибір.");
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Помилка: {ex.Message}");
            }
        }
    }

    private static void Task2()
    {
        Fraction a = ReadFraction("Перший дріб (a/b): ");
        Fraction b = ReadFraction("Другий дріб (a/b): ");

        Console.WriteLine();
        Console.WriteLine($"Скорочений перший: {a.Reduce()}");
        Console.WriteLine($"Скорочений другий: {b.Reduce()}");
        Console.WriteLine($"{a} + {b} = {a + b}");
        Console.WriteLine($"{a} - {b} = {a - b}");
        Console.WriteLine($"{a} * {b} = {a * b}");

        try
        {
            Console.WriteLine($"{a} / {b} = {a / b}");
        }
        catch (DivideByZeroException ex)
        {
            Console.WriteLine($"{a} / {b}: {ex.Message}");
        }

        Console.WriteLine($"{a} == {b}: {a == b}");
        Console.WriteLine($"{a} != {b}: {a != b}");
    }

    private static Fraction ReadFraction(string prompt)
    {
        while (true)
        {
            string[] parts = ConsoleInput.ReadNonEmpty(prompt).Split('/');
            long n = 0;
            long d = 1;

            bool ok = parts.Length <= 2
                && long.TryParse(parts[0].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out n)
                && (parts.Length == 1 || long.TryParse(parts[1].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out d));

            if (!ok)
            {
                Console.WriteLine("Введіть дріб у форматі a/b.");
                continue;
            }

            if (d == 0)
            {
                Console.WriteLine("Знаменник не може дорівнювати нулю.");
                continue;
            }

            return new Fraction(n, d);
        }
    }
}
