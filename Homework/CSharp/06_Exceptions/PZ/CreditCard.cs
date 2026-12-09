using System;
using System.Globalization;

internal class CreditCard
{
    private string number;
    private string ownerName;
    private string cvc;
    private DateTime expirationDate;
    private decimal balance;

    public CreditCard(string number, string ownerName, string cvc, DateTime expirationDate, decimal balance)
    {
        Number = number;
        OwnerName = ownerName;
        CVC = cvc;
        ExpirationDate = expirationDate;
        Balance = balance;
    }

    public string Number
    {
        get { return number; }
        set
        {
            string digits = (value ?? "").Replace(" ", "");
            if (digits.Length != 16 || !AllDigits(digits))
                throw new ArgumentException("Номер картки має складатися з 16 цифр.");
            number = digits;
        }
    }

    public string OwnerName
    {
        get { return ownerName; }
        set
        {
            string name = (value ?? "").Trim();
            string[] words = name.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            if (words.Length < 2)
                throw new ArgumentException("ПІБ має містити щонайменше прізвище та ім'я.");

            foreach (char c in name)
            {
                if (!char.IsLetter(c) && c != ' ' && c != '-' && c != '\'')
                    throw new ArgumentException($"ПІБ містить недопустимий символ '{c}'.");
            }
            ownerName = string.Join(" ", words);
        }
    }

    public string CVC
    {
        get { return cvc; }
        set
        {
            string code = (value ?? "").Trim();
            if (code.Length != 3 || !AllDigits(code))
                throw new ArgumentException("CVC має складатися з трьох цифр.");
            cvc = code;
        }
    }

    public DateTime ExpirationDate
    {
        get { return expirationDate; }
        set
        {
            DateTime lastDay = new DateTime(value.Year, value.Month, DateTime.DaysInMonth(value.Year, value.Month));
            if (lastDay < DateTime.Today)
                throw new ArgumentException("Строк дії картки минув.");
            expirationDate = lastDay;
        }
    }

    public decimal Balance
    {
        get { return balance; }
        set
        {
            if (value < 0)
                throw new ArgumentException("Баланс не може бути від'ємним.");
            balance = value;
        }
    }

    public static DateTime ParseExpiration(string text)
    {
        string[] parts = (text ?? "").Trim().Split('/');
        int month;
        int year;

        if (parts.Length != 2 || parts[0].Length != 2 || parts[1].Length != 2
            || !int.TryParse(parts[0], NumberStyles.None, CultureInfo.InvariantCulture, out month)
            || !int.TryParse(parts[1], NumberStyles.None, CultureInfo.InvariantCulture, out year)
            || month < 1 || month > 12)
            throw new FormatException("Дата завершення має бути у форматі мм/рр.");

        return new DateTime(2000 + year, month, 1);
    }

    public override string ToString()
    {
        string masked = "**** **** **** " + number.Substring(12);
        return $"Картка: {masked}\n" +
               $"Власник: {ownerName}\n" +
               $"Діє до: {expirationDate:MM/yy}\n" +
               $"Баланс: {balance.ToString("0.##", CultureInfo.InvariantCulture)}";
    }

    private static bool AllDigits(string s)
    {
        foreach (char c in s)
        {
            if (c < '0' || c > '9') return false;
        }
        return true;
    }
}
