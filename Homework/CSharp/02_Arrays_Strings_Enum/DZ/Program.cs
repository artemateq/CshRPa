using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

internal static class Program
{
    private const string SampleText =
        "To be, or not to be, that is the question,\n" +
        "Whether 'tis nobler in the mind to suffer\n" +
        "The slings and arrows of outrageous fortune,\n" +
        "Or to take arms against a sea of troubles,\n" +
        "And by opposing end them? To die: to sleep;\n" +
        "No more; and by a sleep to say we end\n" +
        "The heart-ache and the thousand natural shocks\n" +
        "That flesh is heir to, 'tis a consummation\n" +
        "Devoutly to be wish'd. To die, to sleep";

    private static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("1 - Сума елементів між мінімумом і максимумом");
            Console.WriteLine("2 - Обчислення виразу з + і -");
            Console.WriteLine("3 - Фільтр неприпустимих слів");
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
        const int size = 5;
        int[,] matrix = new int[size, size];
        Random random = new Random();

        for (int i = 0; i < size; i++)
        {
            for (int j = 0; j < size; j++)
            {
                matrix[i, j] = random.Next(-100, 101);
                Console.Write(matrix[i, j].ToString().PadLeft(5));
            }
            Console.WriteLine();
        }

        int minIndex = 0;
        int maxIndex = 0;
        for (int k = 1; k < size * size; k++)
        {
            int value = matrix[k / size, k % size];
            if (value < matrix[minIndex / size, minIndex % size]) minIndex = k;
            if (value > matrix[maxIndex / size, maxIndex % size]) maxIndex = k;
        }

        int from = Math.Min(minIndex, maxIndex);
        int to = Math.Max(minIndex, maxIndex);

        int sum = 0;
        for (int k = from + 1; k < to; k++)
        {
            sum += matrix[k / size, k % size];
        }

        Console.WriteLine($"Мінімум: {matrix[minIndex / size, minIndex % size]} [{minIndex / size},{minIndex % size}]");
        Console.WriteLine($"Максимум: {matrix[maxIndex / size, maxIndex % size]} [{maxIndex / size},{maxIndex % size}]");
        Console.WriteLine($"Сума елементів між ними: {sum}");
    }

    private static void Task2()
    {
        Console.Write("Введіть вираз (лише + і -): ");
        string expr = Console.ReadLine() ?? "";

        if (TryEvaluate(expr, out double result))
            Console.WriteLine($"Результат: {result.ToString(CultureInfo.InvariantCulture)}");
        else
            Console.WriteLine("Некоректний вираз.");
    }

    private static bool TryEvaluate(string expr, out double result)
    {
        result = 0;
        string s = expr.Replace(',', '.');
        int i = 0;
        bool first = true;

        SkipSpaces(s, ref i);
        if (i >= s.Length) return false;

        while (i < s.Length)
        {
            int sign = 1;
            int signs = 0;
            while (i < s.Length && (s[i] == '+' || s[i] == '-'))
            {
                if (s[i] == '-') sign = -sign;
                signs++;
                i++;
                SkipSpaces(s, ref i);
            }

            if (!first && signs == 0) return false;
            first = false;

            int start = i;
            while (i < s.Length && (char.IsDigit(s[i]) || s[i] == '.')) i++;
            if (start == i) return false;

            if (!double.TryParse(s.Substring(start, i - start), NumberStyles.Float, CultureInfo.InvariantCulture, out double number))
                return false;

            result += sign * number;
            SkipSpaces(s, ref i);
        }

        return true;
    }

    private static void SkipSpaces(string s, ref int i)
    {
        while (i < s.Length && s[i] == ' ') i++;
    }

    private static void Task3()
    {
        string text;
        Console.WriteLine("1 - ввести свій текст");
        Console.WriteLine("2 - використати приклад (Гамлет)");
        if (ReadInt("Ваш вибір: ") == 2)
        {
            text = SampleText;
            Console.WriteLine(text);
        }
        else
        {
            Console.WriteLine("Введіть текст (порожній рядок - завершення):");
            List<string> lines = new List<string>();
            while (true)
            {
                string line = Console.ReadLine() ?? "";
                if (line.Length == 0) break;
                lines.Add(line);
            }
            text = string.Join("\n", lines);
        }

        Console.Write("Введіть неприпустимі слова через пробіл: ");
        string[] banned = (Console.ReadLine() ?? "").Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

        int total = 0;
        List<string> stats = new List<string>();

        foreach (string word in banned)
        {
            int count = 0;
            text = Regex.Replace(
                text,
                @"\b" + Regex.Escape(word) + @"\b",
                m =>
                {
                    count++;
                    return new string('*', m.Length);
                },
                RegexOptions.IgnoreCase);

            total += count;
            stats.Add($"Замін слова {word}: {count}.");
        }

        Console.WriteLine();
        Console.WriteLine("Результат роботи:");
        Console.WriteLine(text);
        Console.WriteLine("Статистика:");
        if (stats.Count == 0)
        {
            Console.WriteLine("Слова не задано.");
        }
        else
        {
            foreach (string line in stats) Console.WriteLine(line);
            Console.WriteLine($"Усього замін: {total}");
        }
    }

    private static string ReadLineOrExit()
    {
        string line = Console.ReadLine();
        if (line == null) Environment.Exit(0);
        return line;
    }

    private static int ReadInt(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string line = ReadLineOrExit().Trim();
            if (int.TryParse(line, NumberStyles.Integer, CultureInfo.InvariantCulture, out int v))
                return v;
            Console.WriteLine("Введіть ціле число.");
        }
    }
}
