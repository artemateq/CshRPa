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
            Console.WriteLine("1 - Цитата Страуструпа");
            Console.WriteLine("2 - Сума, максимум, мінімум, добуток п'яти чисел");
            Console.WriteLine("3 - Перевернути шестизначне число");
            Console.WriteLine("4 - Числа Фібоначчі в діапазоні");
            Console.WriteLine("5 - Числа від A до B, кожне N разів");
            Console.WriteLine("6 - Лінія");
            Console.WriteLine("7 - Числа-паліндроми до N");
            Console.WriteLine("8 - Піраміда з чисел");
            Console.WriteLine("0 - Вихід");
            int choice = ReadInt("Ваш вибір: ");

            switch (choice)
            {
                case 1: Task1(); break;
                case 2: Task2(); break;
                case 3: Task3(); break;
                case 4: Task4(); break;
                case 5: Task5(); break;
                case 6: Task6(); break;
                case 7: Task7(); break;
                case 8: Task8(); break;
                case 0: return;
                default: Console.WriteLine("Невірний вибір."); break;
            }
        }
    }

    private static void Task1()
    {
        Console.WriteLine("It's easy to win forgiveness for being wrong;");
        Console.WriteLine("    being right is what gets you into real trouble.");
        Console.WriteLine("Bjarne Stroustrup");
    }

    private static void Task2()
    {
        double sum = 0;
        double product = 1;
        double max = double.MinValue;
        double min = double.MaxValue;

        for (int i = 1; i <= 5; i++)
        {
            double n = ReadDouble($"Введіть число {i}: ");
            sum += n;
            product *= n;
            if (n > max) max = n;
            if (n < min) min = n;
        }

        Console.WriteLine($"Сума: {sum}");
        Console.WriteLine($"Максимум: {max}");
        Console.WriteLine($"Мінімум: {min}");
        Console.WriteLine($"Добуток: {product}");
    }

    private static void Task3()
    {
        int number;
        while (true)
        {
            number = ReadInt("Введіть шестизначне число: ");
            if (Math.Abs((long)number) >= 100000 && Math.Abs((long)number) <= 999999)
                break;
            Console.WriteLine("Число має бути шестизначним.");
        }

        bool negative = number < 0;
        int n = Math.Abs(number);
        StringBuilder reversed = new StringBuilder();

        while (n > 0)
        {
            reversed.Append(n % 10);
            n /= 10;
        }

        Console.WriteLine($"Результат: {(negative ? "-" : "")}{reversed}");
    }

    private static void Task4()
    {
        long from = ReadLong("Введіть початок діапазону: ");
        long to = ReadLong("Введіть кінець діапазону: ");

        if (from > to)
        {
            (from, to) = (to, from);
        }

        long a = 0;
        long b = 1;
        bool first = true;

        while (a <= to)
        {
            if (a >= from)
            {
                Console.Write(first ? a.ToString() : ", " + a);
                first = false;
            }

            long next = a + b;
            a = b;
            b = next;
        }

        Console.WriteLine(first ? "У діапазоні немає чисел Фібоначчі." : "");
    }

    private static void Task5()
    {
        int a;
        int b;
        while (true)
        {
            a = ReadInt("Введіть A: ");
            b = ReadInt("Введіть B: ");
            if (a > 0 && b > 0 && a < b)
                break;
            Console.WriteLine("A і B мають бути додатними, причому A < B.");
        }

        for (int i = a; i <= b; i++)
        {
            for (int j = 0; j < i; j++)
            {
                Console.Write(j == 0 ? i.ToString() : " " + i);
            }
            Console.WriteLine();
        }
    }

    private static void Task6()
    {
        int length;
        while (true)
        {
            length = ReadInt("Введіть довжину лінії: ");
            if (length > 0)
                break;
            Console.WriteLine("Довжина має бути додатною.");
        }

        string fillInput;
        while (true)
        {
            fillInput = ReadLine("Введіть символ-заповнювач: ");
            if (fillInput.Length > 0)
                break;
            Console.WriteLine("Введіть символ.");
        }
        char fill = fillInput[0];

        bool horizontal;
        while (true)
        {
            string dir = ReadLine("Напрямок (г - горизонтальна, в - вертикальна): ").Trim().ToLowerInvariant();
            if (dir == "г" || dir == "h")
            {
                horizontal = true;
                break;
            }
            if (dir == "в" || dir == "v")
            {
                horizontal = false;
                break;
            }
            Console.WriteLine("Введіть 'г' або 'в'.");
        }

        if (horizontal)
        {
            Console.WriteLine(new string(fill, length));
        }
        else
        {
            for (int i = 0; i < length; i++)
            {
                Console.WriteLine(fill);
            }
        }
    }

    private static void Task7()
    {
        int n = ReadInt("Введіть N: ");
        bool first = true;

        for (int i = 1; i <= n; i++)
        {
            if (IsPalindrome(i))
            {
                Console.Write(first ? i.ToString() : ", " + i);
                first = false;
            }
        }

        Console.WriteLine();
    }

    private static bool IsPalindrome(int number)
    {
        int original = number;
        int reversed = 0;

        while (number > 0)
        {
            reversed = reversed * 10 + number % 10;
            number /= 10;
        }

        return original == reversed;
    }

    private static void Task8()
    {
        int n;
        while (true)
        {
            n = ReadInt("Введіть натуральне число N: ");
            if (n > 0)
                break;
            Console.WriteLine("Число має бути натуральним.");
        }

        for (int row = 1; row <= n; row++)
        {
            for (int col = 1; col <= row; col++)
            {
                Console.Write(col == 1 ? "1" : " " + col);
            }
            Console.WriteLine();
        }
    }

    private static string ReadLine(string prompt)
    {
        Console.Write(prompt);
        return Console.ReadLine() ?? "";
    }

    private static int ReadInt(string prompt)
    {
        while (true)
        {
            if (int.TryParse(ReadLine(prompt).Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int v))
                return v;
            Console.WriteLine("Введіть ціле число.");
        }
    }

    private static long ReadLong(string prompt)
    {
        while (true)
        {
            if (long.TryParse(ReadLine(prompt).Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out long v))
                return v;
            Console.WriteLine("Введіть ціле число.");
        }
    }

    private static double ReadDouble(string prompt)
    {
        while (true)
        {
            string s = ReadLine(prompt).Trim().Replace(',', '.');
            if (double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out double v))
                return v;
            Console.WriteLine("Введіть число.");
        }
    }
}
