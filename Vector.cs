using System;
using System.Globalization;

internal static class Vector
{
    public static double[] Add(double[] a, double[] b)
    {
        int n = Math.Max(a.Length, b.Length);
        double[] result = new double[n];
        for (int i = 0; i < n; i++)
            result[i] = Get(a, i) + Get(b, i);
        return result;
    }

    public static double[] Subtract(double[] a, double[] b)
    {
        int n = Math.Max(a.Length, b.Length);
        double[] result = new double[n];
        for (int i = 0; i < n; i++)
            result[i] = Get(a, i) - Get(b, i);
        return result;
    }

    public static double Dot(double[] a, double[] b)
    {
        int n = Math.Min(a.Length, b.Length);
        double sum = 0;
        for (int i = 0; i < n; i++)
            sum += a[i] * b[i];
        return sum;
    }

    public static double[,] Add(double[,] a, double[,] b)
    {
        int rows = Math.Max(a.GetLength(0), b.GetLength(0));
        int cols = Math.Max(a.GetLength(1), b.GetLength(1));
        double[,] result = new double[rows, cols];
        for (int i = 0; i < rows; i++)
            for (int j = 0; j < cols; j++)
                result[i, j] = Get(a, i, j) + Get(b, i, j);
        return result;
    }

    public static double[,] Subtract(double[,] a, double[,] b)
    {
        int rows = Math.Max(a.GetLength(0), b.GetLength(0));
        int cols = Math.Max(a.GetLength(1), b.GetLength(1));
        double[,] result = new double[rows, cols];
        for (int i = 0; i < rows; i++)
            for (int j = 0; j < cols; j++)
                result[i, j] = Get(a, i, j) - Get(b, i, j);
        return result;
    }

    public static double Dot(double[,] a, double[,] b)
    {
        int rows = Math.Min(a.GetLength(0), b.GetLength(0));
        int cols = Math.Min(a.GetLength(1), b.GetLength(1));
        double sum = 0;
        for (int i = 0; i < rows; i++)
            for (int j = 0; j < cols; j++)
                sum += a[i, j] * b[i, j];
        return sum;
    }

    public static void Print(double[] v)
    {
        string[] parts = new string[v.Length];
        for (int i = 0; i < v.Length; i++)
            parts[i] = Format(v[i]);
        Console.WriteLine("(" + string.Join("; ", parts) + ")");
    }

    public static void Print(double[,] m)
    {
        for (int i = 0; i < m.GetLength(0); i++)
        {
            for (int j = 0; j < m.GetLength(1); j++)
                Console.Write(Format(m[i, j]).PadLeft(8));
            Console.WriteLine();
        }
    }

    public static string Format(double value)
    {
        return value.ToString("0.####", CultureInfo.InvariantCulture);
    }

    private static double Get(double[] v, int i)
    {
        return i < v.Length ? v[i] : 0;
    }

    private static double Get(double[,] m, int i, int j)
    {
        return i < m.GetLength(0) && j < m.GetLength(1) ? m[i, j] : 0;
    }
}
