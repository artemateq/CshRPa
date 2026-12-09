using System;
using System.Globalization;

internal static class Converters
{
    public static int DigitsToInt(string text)
    {
        if (string.IsNullOrEmpty(text))
            throw new FormatException("Рядок порожній.");

        int result = 0;
        foreach (char c in text)
        {
            if (c < '0' || c > '9')
                throw new FormatException($"Недопустимий символ '{c}': дозволені лише цифри 0-9.");

            result = checked(result * 10 + (c - '0'));
        }
        return result;
    }

    public static int BinaryToInt(string text)
    {
        if (string.IsNullOrEmpty(text))
            throw new FormatException("Рядок порожній.");

        int result = 0;
        foreach (char c in text)
        {
            if (c != '0' && c != '1')
                throw new FormatException($"Недопустимий символ '{c}': дозволені лише 0 і 1.");

            result = checked(result * 2 + (c - '0'));
        }
        return result;
    }

    public static long MultiplyExpression(string expression)
    {
        if (string.IsNullOrWhiteSpace(expression))
            throw new FormatException("Вираз порожній.");

        string[] parts = expression.Split('*');
        long product = 1;

        foreach (string part in parts)
        {
            string token = part.Trim();
            if (token.Length == 0)
                throw new FormatException("Пропущено число поруч з оператором *.");

            long value;
            if (!long.TryParse(token, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out value))
            {
                if (IsInteger(token))
                    throw new OverflowException($"Число {token} виходить за межі допустимого діапазону.");
                throw new FormatException($"\"{token}\" не є цілим числом.");
            }

            product = checked(product * value);
        }
        return product;
    }

    private static bool IsInteger(string token)
    {
        int start = token[0] == '-' || token[0] == '+' ? 1 : 0;
        if (start == token.Length) return false;

        for (int i = start; i < token.Length; i++)
        {
            if (token[i] < '0' || token[i] > '9') return false;
        }
        return true;
    }
}
