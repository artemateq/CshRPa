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
            Console.WriteLine("1 - Клас Employee");
            Console.WriteLine("2 - Клас Matrix");
            Console.WriteLine("3 - Клас City");
            Console.WriteLine("4 - Клас CreditCard");
            Console.WriteLine("5 - Клас Currency");
            Console.WriteLine("6 - Клас Player");
            Console.WriteLine("0 - Вихід");
            int choice = ConsoleInput.ReadInt("Ваш вибір: ");

            try
            {
                switch (choice)
                {
                    case 1: Task1(); break;
                    case 2: Task2(); break;
                    case 3: Task3(); break;
                    case 4: Task4(); break;
                    case 5: Task5(); break;
                    case 6: Task6(); break;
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
        Employee first = new Employee(
            ConsoleInput.ReadNonEmpty("Ім'я першого співробітника: "),
            ConsoleInput.ReadDecimal("Зарплата: "));
        Employee second = new Employee(
            ConsoleInput.ReadNonEmpty("Ім'я другого співробітника: "),
            ConsoleInput.ReadDecimal("Зарплата: "));

        Console.WriteLine();
        Console.WriteLine($"{first.Name} == {second.Name}: {first == second}");
        Console.WriteLine($"{first.Name} != {second.Name}: {first != second}");
        Console.WriteLine($"{first.Name} < {second.Name}: {first < second}");
        Console.WriteLine($"{first.Name} > {second.Name}: {first > second}");

        decimal raise = ConsoleInput.ReadDecimal($"Збільшити зарплату {first.Name} на: ");
        first = first + raise;
        Console.WriteLine(first);

        decimal cut = ConsoleInput.ReadDecimal($"Зменшити зарплату {second.Name} на: ");
        second = second - cut;
        Console.WriteLine(second);

        Console.WriteLine($"Після змін {first.Name} == {second.Name}: {first == second}");
    }

    private static void Task2()
    {
        Matrix a = ReadMatrix("Матриця A");
        Matrix b = ReadMatrix("Матриця B");

        Console.WriteLine();
        Console.WriteLine($"A == B: {a == b}");
        Console.WriteLine($"A != B: {a != b}");

        TryShow("A + B", () => a + b);
        TryShow("A - B", () => a - b);
        TryShow("A * B", () => a * b);

        double number = ConsoleInput.ReadDouble("Число для множення матриці A: ");
        Matrix right = a * number;
        Matrix left = number * a;
        Console.WriteLine("A * число:");
        right.Print();
        Console.WriteLine("число * A:");
        left.Print();

        Console.WriteLine($"Елемент A[0,0] через індексатор: {a[0, 0].ToString(CultureInfo.InvariantCulture)}");
    }

    private static void TryShow(string title, Func<Matrix> operation)
    {
        Console.WriteLine($"{title}:");
        try
        {
            operation().Print();
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine($"  неможливо: {ex.Message}");
        }
    }

    private static Matrix ReadMatrix(string title)
    {
        int rows = ConsoleInput.ReadInt($"{title}: кількість рядків: ", 1, 20);
        int cols = ConsoleInput.ReadInt($"{title}: кількість стовпців: ", 1, 20);
        Matrix matrix = new Matrix(rows, cols);

        for (int i = 0; i < rows; i++)
        {
            while (true)
            {
                double[] row = ConsoleInput.ReadDoubleArray($"{title}: рядок {i + 1} (чисел: {cols}): ");
                if (row.Length != cols)
                {
                    Console.WriteLine($"Потрібно чисел: {cols}.");
                    continue;
                }

                for (int j = 0; j < cols; j++) matrix[i, j] = row[j];
                break;
            }
        }
        return matrix;
    }

    private static void Task3()
    {
        City first = new City(
            ConsoleInput.ReadNonEmpty("Назва першого міста: "),
            ConsoleInput.ReadPositiveLong("Кількість мешканців: "));
        City second = new City(
            ConsoleInput.ReadNonEmpty("Назва другого міста: "),
            ConsoleInput.ReadPositiveLong("Кількість мешканців: "));

        Console.WriteLine();
        Console.WriteLine($"{first.Name} == {second.Name}: {first == second}");
        Console.WriteLine($"{first.Name} != {second.Name}: {first != second}");
        Console.WriteLine($"{first.Name} < {second.Name}: {first < second}");
        Console.WriteLine($"{first.Name} > {second.Name}: {first > second}");

        long growth = ConsoleInput.ReadPositiveLong($"Збільшити кількість мешканців {first.Name} на: ");
        first = first + growth;
        Console.WriteLine(first);

        long decline = ConsoleInput.ReadPositiveLong($"Зменшити кількість мешканців {second.Name} на: ");
        second = second - decline;
        Console.WriteLine(second);
    }

    private static void Task4()
    {
        CreditCard first = new CreditCard(
            ConsoleInput.ReadDecimal("Баланс першої картки: "),
            ConsoleInput.ReadInt("CVC першої картки: "));
        CreditCard second = new CreditCard(
            ConsoleInput.ReadDecimal("Баланс другої картки: "),
            ConsoleInput.ReadInt("CVC другої картки: "));

        Console.WriteLine();
        Console.WriteLine($"CVC однакові (==): {first == second}");
        Console.WriteLine($"CVC різні (!=): {first != second}");
        Console.WriteLine($"Баланс першої < другої: {first < second}");
        Console.WriteLine($"Баланс першої > другої: {first > second}");

        decimal deposit = ConsoleInput.ReadDecimal("Поповнити першу картку на: ");
        first = first + deposit;
        Console.WriteLine(first);

        decimal withdraw = ConsoleInput.ReadDecimal("Зняти з другої картки: ");
        second = second - withdraw;
        Console.WriteLine(second);
    }

    private static void Task5()
    {
        Console.WriteLine($"Поточні курси: 1 EUR = {Eur.Rate.ToString(CultureInfo.InvariantCulture)} USD, 1 GBP = {Gbp.Rate.ToString(CultureInfo.InvariantCulture)} USD");
        string eurInput = ConsoleInput.ReadString("Новий курс EUR до USD (Enter - залишити): ");
        if (eurInput.Length > 0) Eur.Rate = ParseRate(eurInput);
        string gbpInput = ConsoleInput.ReadString("Новий курс GBP до USD (Enter - залишити): ");
        if (gbpInput.Length > 0) Gbp.Rate = ParseRate(gbpInput);

        Console.WriteLine("1 - USD");
        Console.WriteLine("2 - EUR");
        Console.WriteLine("3 - GBP");
        int source = ConsoleInput.ReadInt("Вихідна валюта: ", 1, 3);
        decimal amount = ConsoleInput.ReadDecimal("Сума: ");

        Console.WriteLine();
        switch (source)
        {
            case 1:
            {
                Usd usd = new Usd(amount);
                Eur eur = (Eur)usd;
                Gbp gbp = (Gbp)usd;
                Console.WriteLine($"{usd} = {eur} (explicit)");
                Console.WriteLine($"{usd} = {gbp} (explicit)");
                break;
            }
            case 2:
            {
                Eur eur = new Eur(amount);
                Usd usd = eur;
                Gbp gbp = (Gbp)eur;
                Console.WriteLine($"{eur} = {usd} (implicit)");
                Console.WriteLine($"{eur} = {gbp} (explicit)");
                break;
            }
            default:
            {
                Gbp gbp = new Gbp(amount);
                Usd usd = gbp;
                Eur eur = (Eur)gbp;
                Console.WriteLine($"{gbp} = {usd} (implicit)");
                Console.WriteLine($"{gbp} = {eur} (explicit)");
                break;
            }
        }
    }

    private static decimal ParseRate(string text)
    {
        decimal rate;
        if (!decimal.TryParse(text.Replace(',', '.'), NumberStyles.Number, CultureInfo.InvariantCulture, out rate))
            throw new ArgumentException("Некоректний курс.");
        return rate;
    }

    private static void Task6()
    {
        Player player = new Player(ConsoleInput.ReadNonEmpty("Ім'я гравця: "));
        Console.WriteLine($"Новий рівень отримується кожні {Player.PointsPerLevel} очок.");
        Console.WriteLine(player);

        while (true)
        {
            int points = ConsoleInput.ReadInt("Додати очок (0 - завершити): ");
            if (points == 0) return;

            int oldLevel = player.Level;
            player.Score += points;
            Console.WriteLine(player);
            if (player.Level > oldLevel)
                Console.WriteLine($"Рівень підвищено: {oldLevel} -> {player.Level}");
        }
    }
}
