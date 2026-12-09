using System;

internal class Matrix
{
    private static readonly Random random = new Random();
    private int[,] data;

    public Matrix(int rows, int cols)
    {
        data = new int[rows, cols];
    }

    public Matrix(int rows, int cols, int min, int max) : this(rows, cols)
    {
        Fill(min, max);
    }

    public Matrix(int[,] source)
    {
        data = (int[,])source.Clone();
    }

    public int Rows
    {
        get { return data.GetLength(0); }
    }

    public int Cols
    {
        get { return data.GetLength(1); }
    }

    public void Fill(int value)
    {
        for (int i = 0; i < Rows; i++)
            for (int j = 0; j < Cols; j++)
                data[i, j] = value;
    }

    public void Fill(int min, int max)
    {
        for (int i = 0; i < Rows; i++)
            for (int j = 0; j < Cols; j++)
                data[i, j] = random.Next(min, max + 1);
    }

    public void Input()
    {
        for (int i = 0; i < Rows; i++)
        {
            while (true)
            {
                int[] row = ConsoleInput.ReadIntArray($"Рядок {i + 1} (чисел: {Cols}): ");
                if (row.Length != Cols)
                {
                    Console.WriteLine($"Потрібно чисел: {Cols}.");
                    continue;
                }

                for (int j = 0; j < Cols; j++) data[i, j] = row[j];
                break;
            }
        }
    }

    public void Print()
    {
        for (int i = 0; i < Rows; i++)
        {
            for (int j = 0; j < Cols; j++)
                Console.Write(data[i, j].ToString().PadLeft(6));
            Console.WriteLine();
        }
    }

    public int Max()
    {
        int max = data[0, 0];
        for (int i = 0; i < Rows; i++)
            for (int j = 0; j < Cols; j++)
                if (data[i, j] > max) max = data[i, j];
        return max;
    }

    public int Max(int row)
    {
        int max = data[row, 0];
        for (int j = 1; j < Cols; j++)
            if (data[row, j] > max) max = data[row, j];
        return max;
    }

    public int Min()
    {
        int min = data[0, 0];
        for (int i = 0; i < Rows; i++)
            for (int j = 0; j < Cols; j++)
                if (data[i, j] < min) min = data[i, j];
        return min;
    }

    public int Min(int row)
    {
        int min = data[row, 0];
        for (int j = 1; j < Cols; j++)
            if (data[row, j] < min) min = data[row, j];
        return min;
    }
}
