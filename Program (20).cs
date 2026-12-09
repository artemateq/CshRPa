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
            Console.WriteLine("1 - Конвертація температури");
            Console.WriteLine("2 - Парні числа в діапазоні");
            Console.WriteLine("3 - Число Армстронга");
            Console.WriteLine("0 - Вихід");
            int choice = ReadInt("Ваш вибір: ");

            switch (choice)
            {
                case 1: Task1(); break;
                case 2: Task2(); break;
                case 3: Task3(); break;
                case 0: return;
                default: Console.WriteLine("Невірний вибір."); break;
            }
        }
    }

    private static void Task1()
    {
        double value = ReadDouble("Введіть температуру: ");

        Console.WriteLine("1 - Фаренгейт -> Цельсій");
        Console.WriteLine("2 - Цельсій -> Фаренгейт");
        int mode = ReadInt("Ваш вибір: ");

        if (mode == 1)
        {
            double celsius = (value - 32) * 5 / 9;
            Console.WriteLine($"{value:0.##} °F = {celsius:0.##} °C");
        }
        else if (mode == 2)
        {
            double fahrenheit = value * 9 / 5 + 32;
            Console.WriteLine($"{value:0.##} °C = {fahrenheit:0.##} °F");
        }
        else
        {
            Console.WriteLine("Невірний вибір.");
        }
    }

    private static void Task2()
    {
        int start = ReadInt("Введіть перше число: ");
        int end = ReadInt("Введіть друге число: ");

        if (start > end)
        {
            (start, end) = (end, start);
            Console.WriteLine($"Межі нормалізовано: {start} - {end}");
        }

        Console.WriteLine($"Парні числа в діапазоні [{start}; {end}]:");
        bool any = false;
        for (int i = start; i <= end; i++)
        {
            if (i % 2 == 0)
            {
                Console.Write(i + " ");
                any = true;
            }
        }
        Console.WriteLine(any ? "" : "немає");
    }

    private static void Task3()
    {
        long number = ReadLong("Введіть число: ");

        if (number < 0)
        {
            Console.WriteLine("Від'ємне число не може бути числом Армстронга.");
            return;
        }

        string digits = number.ToString();
        int power = digits.Length;
        long sum = 0;

        foreach (char c in digits)
        {
            long d = c - '0';
            long term = 1;
            for (int i = 0; i < power; i++)
            {
                term *= d;
            }
            sum += term;
        }

        Console.WriteLine(sum == number
            ? $"{number} є числом Армстронга."
            : $"{number} не є числом Армстронга.");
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
