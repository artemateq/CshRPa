using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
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
            Console.WriteLine("1 - Парні, непарні, унікальні елементи масиву");
            Console.WriteLine("2 - Кількість значень, менших за задане");
            Console.WriteLine("3 - Кількість входжень послідовності з трьох чисел");
            Console.WriteLine("4 - Спільні елементи двох масивів без повторень");
            Console.WriteLine("5 - Перевернути кожне слово речення");
            Console.WriteLine("6 - Кількість голосних літер");
            Console.WriteLine("7 - Кількість входжень підрядка");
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
                case 0: return;
                default: Console.WriteLine("Невірний вибір."); break;
            }
        }
    }

    private static void Task1()
    {
        int[] array = ReadArray("Введіть елементи масиву через пробіл: ");

        int even = array.Count(x => x % 2 == 0);
        int odd = array.Length - even;
        int distinct = array.Distinct().Count();
        int single = array.GroupBy(x => x).Count(g => g.Count() == 1);

        Console.WriteLine($"Парних: {even}");
        Console.WriteLine($"Непарних: {odd}");
        Console.WriteLine($"Унікальних (різних значень): {distinct}");
        Console.WriteLine($"Унікальних (які зустрічаються один раз): {single}");
    }

    private static void Task2()
    {
        int[] array = ReadArray("Введіть елементи масиву через пробіл: ");
        int limit = ReadInt("Введіть значення: ");

        int count = 0;
        foreach (int x in array)
        {
            if (x < limit) count++;
        }

        Console.WriteLine($"Кількість значень, менших за {limit}: {count}");
    }

    private static void Task3()
    {
        int[] array = ReadArray("Введіть елементи масиву через пробіл: ");

        int[] seq;
        while (true)
        {
            seq = ReadArray("Введіть три числа через пробіл: ");
            if (seq.Length == 3) break;
            Console.WriteLine("Потрібно рівно три числа.");
        }

        int count = 0;
        for (int i = 0; i + 2 < array.Length; i++)
        {
            if (array[i] == seq[0] && array[i + 1] == seq[1] && array[i + 2] == seq[2])
                count++;
        }

        Console.WriteLine($"Кількість повторень послідовності: {count}");
    }

    private static void Task4()
    {
        int[] first = ReadArray("Введіть елементи першого масиву через пробіл: ");
        int[] second = ReadArray("Введіть елементи другого масиву через пробіл: ");

        List<int> common = new List<int>();
        foreach (int x in first)
        {
            if (Array.IndexOf(second, x) >= 0 && !common.Contains(x))
                common.Add(x);
        }

        int[] third = common.ToArray();
        Console.WriteLine(third.Length > 0
            ? "Третій масив: " + string.Join(" ", third)
            : "Спільних елементів немає.");
    }

    private static void Task5()
    {
        Console.Write("Введіть речення: ");
        string text = Console.ReadLine() ?? "";

        string[] words = text.Split(' ');
        for (int i = 0; i < words.Length; i++)
        {
            char[] chars = words[i].ToCharArray();
            Array.Reverse(chars);
            words[i] = new string(chars);
        }

        Console.WriteLine(string.Join(" ", words));
    }

    private static void Task6()
    {
        Console.Write("Введіть речення: ");
        string text = Console.ReadLine() ?? "";

        const string vowels = "aeiouyаеєиіїоуюяыэё";
        int count = 0;
        foreach (char c in text.ToLowerInvariant())
        {
            if (vowels.IndexOf(c) >= 0) count++;
        }

        Console.WriteLine($"Кількість голосних літер: {count}");
    }

    private static void Task7()
    {
        Console.Write("Введіть рядок: ");
        string text = Console.ReadLine() ?? "";
        Console.Write("Введіть підрядок для пошуку: ");
        string sub = Console.ReadLine() ?? "";

        if (sub.Length == 0)
        {
            Console.WriteLine("Підрядок не може бути порожнім.");
            return;
        }

        int count = 0;
        int index = 0;
        while ((index = text.IndexOf(sub, index, StringComparison.Ordinal)) >= 0)
        {
            count++;
            index += sub.Length;
        }

        Console.WriteLine($"Результат пошуку: {count}");
    }

    private static int[] ReadArray(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string line = ReadLineOrExit();
            string[] parts = line.Split(new[] { ' ', ',', ';' }, StringSplitOptions.RemoveEmptyEntries);

            if (parts.Length == 0)
            {
                Console.WriteLine("Введіть хоча б одне число.");
                continue;
            }

            int[] result = new int[parts.Length];
            bool ok = true;
            for (int i = 0; i < parts.Length; i++)
            {
                if (!int.TryParse(parts[i], NumberStyles.Integer, CultureInfo.InvariantCulture, out result[i]))
                {
                    ok = false;
                    break;
                }
            }

            if (ok) return result;
            Console.WriteLine("Усі елементи мають бути цілими числами.");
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
