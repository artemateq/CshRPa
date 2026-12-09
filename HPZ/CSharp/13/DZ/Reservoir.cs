using System;
using System.Globalization;

internal class Reservoir
{
    private readonly double volume;
    private readonly string material;
    private double current;

    public Reservoir(double volume) : this(volume, "не вказано")
    {
    }

    public Reservoir(double volume, string material) : this(volume, material, false)
    {
    }

    public Reservoir(double volume, string material, bool filled)
    {
        if (volume <= 0)
            throw new ArgumentException("Об'єм має бути додатним.");

        this.volume = volume;
        this.material = material;
        this.current = filled ? volume : 0;
    }

    public double Volume
    {
        get { return volume; }
    }

    public double Current
    {
        get { return current; }
    }

    public bool IsFull
    {
        get { return current >= volume; }
    }

    public bool IsEmpty
    {
        get { return current <= 0; }
    }

    public double Fill(double amount)
    {
        if (amount <= 0) return 0;

        double free = volume - current;
        if (amount <= free)
        {
            current += amount;
            return 0;
        }

        current = volume;
        return amount - free;
    }

    public void Fill()
    {
        current = volume;
    }

    public double Empty(double amount)
    {
        if (amount <= 0) return 0;

        if (amount <= current)
        {
            current -= amount;
            return 0;
        }

        double shortage = amount - current;
        current = 0;
        return shortage;
    }

    public void Empty()
    {
        current = 0;
    }

    public void Print()
    {
        string state = IsFull ? "заповнений" : IsEmpty ? "порожній" : "частково заповнений";
        Console.WriteLine($"Матеріал: {material}");
        Console.WriteLine($"Об'єм: {Format(volume)}");
        Console.WriteLine($"Поточний рівень: {Format(current)}");
        Console.WriteLine($"Стан: {state}");
    }

    private static string Format(double value)
    {
        return value.ToString("0.####", CultureInfo.InvariantCulture);
    }
}
