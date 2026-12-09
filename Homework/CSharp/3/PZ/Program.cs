using System;
using System.Globalization;
using System.Numerics;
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
            Console.WriteLine("1 - Добуток чисел у діапазоні");
            Console.WriteLine("2 - Перевірка числа Фібоначчі");
            Console.WriteLine("3 - Сортування масиву");
            Console.WriteLine("4 - Клас \"Місто\"");
            Console.WriteLine("5 - Клас \"Співробітник\"");
            Console.WriteLine("6 - Клас \"Літак\"");
            Console.WriteLine("7 - Клас \"Матриця\"");
            Console.WriteLine("8 - Клас \"Вектор\"");
            Console.WriteLine("0 - Вихід");
            int choice = ConsoleInput.ReadInt("Ваш вибір: ");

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

    public static BigInteger RangeProduct(int from, int to)
    {
        if (from > to)
        {
            int t = from;
            from = to;
            to = t;
        }

        BigInteger product = 1;
        for (int i = from; i <= to; i++)
        {
            product *= i;
        }
        return product;
    }

    public static bool IsFibonacci(long number)
    {
        if (number < 0) return false;

        long a = 0;
        long b = 1;
        while (a < number)
        {
            if (b > long.MaxValue - a) return false;
            long next = a + b;
            a = b;
            b = next;
        }
        return a == number;
    }

    public static void SortArray(int[] array, bool ascending)
    {
        for (int i = 0; i < array.Length - 1; i++)
        {
            for (int j = i + 1; j < array.Length; j++)
            {
                bool swap = ascending ? array[j] < array[i] : array[j] > array[i];
                if (swap)
                {
                    int tmp = array[i];
                    array[i] = array[j];
                    array[j] = tmp;
                }
            }
        }
    }

    private static void Task1()
    {
        int from = ConsoleInput.ReadInt("Початок діапазону: ");
        int to = ConsoleInput.ReadInt("Кінець діапазону: ");
        Console.WriteLine($"Добуток: {RangeProduct(from, to)}");
    }

    private static void Task2()
    {
        long number = ConsoleInput.ReadLong("Введіть число: ");
        Console.WriteLine(IsFibonacci(number));
    }

    private static void Task3()
    {
        int[] array = ConsoleInput.ReadIntArray("Введіть елементи масиву через пробіл: ");

        Console.WriteLine("1 - за зростанням");
        Console.WriteLine("2 - за зменшенням");
        int mode = ConsoleInput.ReadInt("Ваш вибір: ", 1, 2);

        SortArray(array, mode == 1);
        Console.WriteLine(string.Join(" ", array));
    }

    private static void Task4()
    {
        City city = new City();
        city.Input();
        Console.WriteLine();
        city.Print();

        Console.WriteLine();
        Console.WriteLine($"Через методи доступу: {city.GetName()}, {city.GetCountry()}, жителів: {city.GetPopulation()}, код: {city.GetPhoneCode()}, районів: {city.GetDistricts().Length}");

        string input = ConsoleInput.ReadString("Нова кількість жителів (Enter - пропустити): ");
        long population;
        if (input.Length > 0 && long.TryParse(input, NumberStyles.Integer, CultureInfo.InvariantCulture, out population) && population > 0)
        {
            city.SetPopulation(population);
            Console.WriteLine($"Кількість жителів змінено: {city.GetPopulation()}");
        }
    }

    private static void Task5()
    {
        Employee employee = new Employee();
        employee.Input();
        Console.WriteLine();
        employee.Print();

        Console.WriteLine();
        Console.WriteLine($"Через методи доступу: {employee.GetFullName()}, {employee.GetPosition()}, {employee.GetEmail()}");

        string input = ConsoleInput.ReadString("Нова посада (Enter - пропустити): ");
        if (input.Length > 0)
        {
            employee.SetPosition(input);
            Console.WriteLine($"Посаду змінено: {employee.GetPosition()}");
        }
    }

    private static void Task6()
    {
        Airplane first = new Airplane();
        first.Input();
        first.Print("Літак, введений з клавіатури");

        Airplane second = new Airplane("Boeing 737", "Boeing");
        second.Print("Літак, створений конструктором з двома параметрами");

        Airplane third = new Airplane("Ан-225 Мрія", "Антонов", 1988, "вантажний");
        third.Print("Літак, створений конструктором з усіма параметрами");

        second.SetData("Boeing 737-800", "Boeing", 2010, "пасажирський");
        second.Print("Другий літак після SetData з усіма параметрами");

        Console.WriteLine($"Рік випуску другого літака: {second.GetYear()}");
    }

    private static void Task7()
    {
        int rows = ConsoleInput.ReadInt("Кількість рядків: ", 1, 20);
        int cols = ConsoleInput.ReadInt("Кількість стовпців: ", 1, 20);

        Console.WriteLine("1 - заповнити випадковими числами");
        Console.WriteLine("2 - ввести вручну");
        int mode = ConsoleInput.ReadInt("Ваш вибір: ", 1, 2);

        Matrix matrix;
        if (mode == 1)
        {
            matrix = new Matrix(rows, cols, -100, 100);
        }
        else
        {
            matrix = new Matrix(rows, cols);
            matrix.Input();
        }

        Console.WriteLine();
        matrix.Print();
        Console.WriteLine($"Максимум: {matrix.Max()}");
        Console.WriteLine($"Мінімум: {matrix.Min()}");

        int row = ConsoleInput.ReadInt($"Номер рядка для пошуку максимуму і мінімуму (1-{rows}): ", 1, rows) - 1;
        Console.WriteLine($"Максимум у рядку: {matrix.Max(row)}");
        Console.WriteLine($"Мінімум у рядку: {matrix.Min(row)}");
    }

    private static void Task8()
    {
        Console.WriteLine("1 - одновимірні вектори");
        Console.WriteLine("2 - двовимірні вектори (матриці)");
        int mode = ConsoleInput.ReadInt("Ваш вибір: ", 1, 2);

        if (mode == 1)
        {
            double[] a = ConsoleInput.ReadDoubleArray("Перший вектор (числа через пробіл): ");
            double[] b = ConsoleInput.ReadDoubleArray("Другий вектор (числа через пробіл): ");

            Console.Write("Сума: ");
            Vector.Print(Vector.Add(a, b));
            Console.Write("Різниця: ");
            Vector.Print(Vector.Subtract(a, b));
            Console.WriteLine($"Скалярний добуток: {Vector.Format(Vector.Dot(a, b))}");
        }
        else
        {
            double[,] a = ReadMatrix("Перша матриця");
            double[,] b = ReadMatrix("Друга матриця");

            Console.WriteLine("Сума:");
            Vector.Print(Vector.Add(a, b));
            Console.WriteLine("Різниця:");
            Vector.Print(Vector.Subtract(a, b));
            Console.WriteLine($"Скалярний добуток: {Vector.Format(Vector.Dot(a, b))}");
        }
    }

    private static double[,] ReadMatrix(string title)
    {
        int rows = ConsoleInput.ReadInt($"{title}: кількість рядків: ", 1, 20);
        int cols = ConsoleInput.ReadInt($"{title}: кількість стовпців: ", 1, 20);
        double[,] result = new double[rows, cols];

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

                for (int j = 0; j < cols; j++) result[i, j] = row[j];
                break;
            }
        }
        return result;
    }
}
