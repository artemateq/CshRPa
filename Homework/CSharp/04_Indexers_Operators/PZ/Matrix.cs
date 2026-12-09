using System;
using System.Globalization;

internal class Matrix
{
    private readonly double[,] data;

    public Matrix(int rows, int cols)
    {
        if (rows <= 0 || cols <= 0)
            throw new ArgumentException("Розміри матриці мають бути додатними.");
        data = new double[rows, cols];
    }

    public int Rows
    {
        get { return data.GetLength(0); }
    }

    public int Cols
    {
        get { return data.GetLength(1); }
    }

    public double this[int row, int col]
    {
        get { return data[row, col]; }
        set { data[row, col] = value; }
    }

    public static Matrix operator +(Matrix a, Matrix b)
    {
        CheckSameSize(a, b);
        Matrix result = new Matrix(a.Rows, a.Cols);
        for (int i = 0; i < a.Rows; i++)
            for (int j = 0; j < a.Cols; j++)
                result[i, j] = a[i, j] + b[i, j];
        return result;
    }

    public static Matrix operator -(Matrix a, Matrix b)
    {
        CheckSameSize(a, b);
        Matrix result = new Matrix(a.Rows, a.Cols);
        for (int i = 0; i < a.Rows; i++)
            for (int j = 0; j < a.Cols; j++)
                result[i, j] = a[i, j] - b[i, j];
        return result;
    }

    public static Matrix operator *(Matrix a, Matrix b)
    {
        if (a.Cols != b.Rows)
            throw new InvalidOperationException("Кількість стовпців першої матриці має дорівнювати кількості рядків другої.");

        Matrix result = new Matrix(a.Rows, b.Cols);
        for (int i = 0; i < a.Rows; i++)
        {
            for (int j = 0; j < b.Cols; j++)
            {
                double sum = 0;
                for (int k = 0; k < a.Cols; k++)
                    sum += a[i, k] * b[k, j];
                result[i, j] = sum;
            }
        }
        return result;
    }

    public static Matrix operator *(Matrix a, double number)
    {
        Matrix result = new Matrix(a.Rows, a.Cols);
        for (int i = 0; i < a.Rows; i++)
            for (int j = 0; j < a.Cols; j++)
                result[i, j] = a[i, j] * number;
        return result;
    }

    public static Matrix operator *(double number, Matrix a)
    {
        return a * number;
    }

    public static bool operator ==(Matrix a, Matrix b)
    {
        if (ReferenceEquals(a, b)) return true;
        if (ReferenceEquals(a, null) || ReferenceEquals(b, null)) return false;
        if (a.Rows != b.Rows || a.Cols != b.Cols) return false;

        for (int i = 0; i < a.Rows; i++)
            for (int j = 0; j < a.Cols; j++)
                if (a[i, j] != b[i, j]) return false;
        return true;
    }

    public static bool operator !=(Matrix a, Matrix b)
    {
        return !(a == b);
    }

    public override bool Equals(object obj)
    {
        Matrix other = obj as Matrix;
        return !ReferenceEquals(other, null) && this == other;
    }

    public override int GetHashCode()
    {
        return Rows * 31 + Cols;
    }

    public void Print()
    {
        for (int i = 0; i < Rows; i++)
        {
            for (int j = 0; j < Cols; j++)
                Console.Write(data[i, j].ToString("0.####", CultureInfo.InvariantCulture).PadLeft(9));
            Console.WriteLine();
        }
    }

    private static void CheckSameSize(Matrix a, Matrix b)
    {
        if (a.Rows != b.Rows || a.Cols != b.Cols)
            throw new InvalidOperationException("Розміри матриць не збігаються.");
    }
}
