using System;
using System.Globalization;

internal static class ConsoleInput
{
    public static string ReadString(string prompt)
    {
        Console.Write(prompt);
        string line = Console.ReadLine();
        if (line == null) Environment.Exit(0);
        return line.Trim();
    }

    public static string ReadNonEmpty(string prompt)
    {
        while (true)
        {
            string s = ReadString(prompt);
            if (s.Length > 0) return s;
            Console.WriteLine("Значення не може бути порожнім.");
        }
    }

    public static int ReadInt(string prompt)
    {
        while (true)
        {
            int v;
            if (int.TryParse(ReadString(prompt), NumberStyles.Integer, CultureInfo.InvariantCulture, out v))
                return v;
            Console.WriteLine("Введіть ціле число.");
        }
    }

    public static int ReadInt(string prompt, int min, int max)
    {
        while (true)
        {
            int v = ReadInt(prompt);
            if (v >= min && v <= max) return v;
            Console.WriteLine($"Число має бути від {min} до {max}.");
        }
    }

    public static long ReadLong(string prompt)
    {
        while (true)
        {
            long v;
            if (long.TryParse(ReadString(prompt), NumberStyles.Integer, CultureInfo.InvariantCulture, out v))
                return v;
            Console.WriteLine("Введіть ціле число.");
        }
    }

    public static long ReadPositiveLong(string prompt)
    {
        while (true)
        {
            long v;
            if (long.TryParse(ReadString(prompt), NumberStyles.Integer, CultureInfo.InvariantCulture, out v) && v > 0)
                return v;
            Console.WriteLine("Введіть додатне ціле число.");
        }
    }

    public static decimal ReadDecimal(string prompt)
    {
        while (true)
        {
            decimal v;
            string s = ReadString(prompt).Replace(',', '.');
            if (decimal.TryParse(s, NumberStyles.Number, CultureInfo.InvariantCulture, out v))
                return v;
            Console.WriteLine("Введіть число.");
        }
    }

    public static double ReadDouble(string prompt)
    {
        while (true)
        {
            double v;
            string s = ReadString(prompt).Replace(',', '.');
            if (double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out v))
                return v;
            Console.WriteLine("Введіть число.");
        }
    }

    public static double ReadPositiveDouble(string prompt)
    {
        while (true)
        {
            double v = ReadDouble(prompt);
            if (v > 0) return v;
            Console.WriteLine("Число має бути додатним.");
        }
    }

    public static char ReadChar(string prompt)
    {
        return ReadNonEmpty(prompt)[0];
    }

    public static DateTime ReadDate(string prompt)
    {
        while (true)
        {
            DateTime d;
            if (DateTime.TryParseExact(ReadString(prompt), "dd.MM.yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out d))
                return d;
            Console.WriteLine("Введіть дату у форматі дд.мм.рррр.");
        }
    }

    public static int[] ReadIntArray(string prompt)
    {
        while (true)
        {
            string[] parts = ReadString(prompt).Split(new[] { ' ', ',', ';' }, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length == 0)
            {
                Console.WriteLine("Введіть хоча б одне число.");
                continue;
            }

            int[] result = new int[parts.Length];
            bool ok = true;
            for (int i = 0; i < parts.Length && ok; i++)
            {
                ok = int.TryParse(parts[i], NumberStyles.Integer, CultureInfo.InvariantCulture, out result[i]);
            }

            if (ok) return result;
            Console.WriteLine("Усі елементи мають бути цілими числами.");
        }
    }

    public static double[] ReadDoubleArray(string prompt)
    {
        while (true)
        {
            string[] parts = ReadString(prompt).Replace(',', '.').Split(new[] { ' ', ';' }, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length == 0)
            {
                Console.WriteLine("Введіть хоча б одне число.");
                continue;
            }

            double[] result = new double[parts.Length];
            bool ok = true;
            for (int i = 0; i < parts.Length && ok; i++)
            {
                ok = double.TryParse(parts[i], NumberStyles.Float, CultureInfo.InvariantCulture, out result[i]);
            }

            if (ok) return result;
            Console.WriteLine("Усі елементи мають бути числами.");
        }
    }
}
