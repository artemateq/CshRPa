using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

internal abstract class Shape
{
    public abstract string Name { get; }

    public abstract double Area();

    public abstract double Perimeter();

    protected static double Positive(double value, string what)
    {
        if (value <= 0)
            throw new ArgumentException($"Значення параметра \"{what}\" має бути додатним.");
        return value;
    }

    public override string ToString()
    {
        StringBuilder sb = new StringBuilder();
        sb.Append(Name);
        sb.Append(": площа = ").Append(Area().ToString("0.####", CultureInfo.InvariantCulture));
        sb.Append(", периметр = ").Append(Perimeter().ToString("0.####", CultureInfo.InvariantCulture));
        return sb.ToString();
    }
}

internal class Triangle : Shape
{
    private readonly double a;
    private readonly double b;
    private readonly double c;

    public Triangle(double a, double b, double c)
    {
        this.a = Positive(a, "Сторона");
        this.b = Positive(b, "Сторона");
        this.c = Positive(c, "Сторона");

        if (a + b <= c || a + c <= b || b + c <= a)
            throw new ArgumentException("Трикутника з такими сторонами не існує.");
    }

    public override string Name
    {
        get { return "Трикутник"; }
    }

    public override double Area()
    {
        double p = Perimeter() / 2;
        return Math.Sqrt(p * (p - a) * (p - b) * (p - c));
    }

    public override double Perimeter()
    {
        return a + b + c;
    }
}

internal class Rectangle : Shape
{
    private readonly double width;
    private readonly double height;

    public Rectangle(double width, double height)
    {
        this.width = Positive(width, "Ширина");
        this.height = Positive(height, "Висота");
    }

    public override string Name
    {
        get { return "Прямокутник"; }
    }

    public override double Area()
    {
        return width * height;
    }

    public override double Perimeter()
    {
        return 2 * (width + height);
    }
}

internal class Parallelogram : Shape
{
    private readonly double a;
    private readonly double b;
    private readonly double height;

    public Parallelogram(double a, double b, double height)
    {
        this.a = Positive(a, "Сторона");
        this.b = Positive(b, "Сторона");
        this.height = Positive(height, "Висота");

        if (height > b)
            throw new ArgumentException("Висота не може бути більшою за бічну сторону.");
    }

    public override string Name
    {
        get { return "Паралелограм"; }
    }

    public override double Area()
    {
        return a * height;
    }

    public override double Perimeter()
    {
        return 2 * (a + b);
    }
}

internal class Trapezoid : Shape
{
    private readonly double baseA;
    private readonly double baseB;
    private readonly double legC;
    private readonly double legD;
    private readonly double height;

    public Trapezoid(double baseA, double baseB, double legC, double legD)
    {
        this.baseA = Positive(baseA, "Основа");
        this.baseB = Positive(baseB, "Основа");
        this.legC = Positive(legC, "Бічна сторона");
        this.legD = Positive(legD, "Бічна сторона");

        if (baseA == baseB)
            throw new ArgumentException("Основи трапеції мають бути різними.");

        double diff = baseA - baseB;
        double x = (diff * diff + legC * legC - legD * legD) / (2 * diff);
        double h2 = legC * legC - x * x;
        if (h2 <= 0)
            throw new ArgumentException("Трапеції з такими сторонами не існує.");

        height = Math.Sqrt(h2);
    }

    public override string Name
    {
        get { return "Трапеція"; }
    }

    public override double Area()
    {
        return (baseA + baseB) / 2 * height;
    }

    public override double Perimeter()
    {
        return baseA + baseB + legC + legD;
    }
}

internal class Circle : Shape
{
    private readonly double radius;

    public Circle(double radius)
    {
        this.radius = Positive(radius, "Радіус");
    }

    public override string Name
    {
        get { return "Коло"; }
    }

    public override double Area()
    {
        return Math.PI * radius * radius;
    }

    public override double Perimeter()
    {
        return 2 * Math.PI * radius;
    }
}

internal class Ellipse : Shape
{
    private readonly double semiMajor;
    private readonly double semiMinor;

    public Ellipse(double semiMajor, double semiMinor)
    {
        this.semiMajor = Positive(semiMajor, "Піввісь");
        this.semiMinor = Positive(semiMinor, "Піввісь");
    }

    public override string Name
    {
        get { return "Еліпс"; }
    }

    public override double Area()
    {
        return Math.PI * semiMajor * semiMinor;
    }

    public override double Perimeter()
    {
        double h = Math.Pow(semiMajor - semiMinor, 2) / Math.Pow(semiMajor + semiMinor, 2);
        return Math.PI * (semiMajor + semiMinor) * (1 + 3 * h / (10 + Math.Sqrt(4 - 3 * h)));
    }
}

internal class CompositeShape : Shape
{
    private readonly List<Shape> parts = new List<Shape>();

    public override string Name
    {
        get { return "Складова фігура"; }
    }

    public int Count
    {
        get { return parts.Count; }
    }

    public void Add(Shape shape)
    {
        parts.Add(shape);
    }

    public override double Area()
    {
        double sum = 0;
        foreach (Shape shape in parts)
        {
            sum += shape.Area();
        }
        return sum;
    }

    public override double Perimeter()
    {
        double sum = 0;
        foreach (Shape shape in parts)
        {
            sum += shape.Perimeter();
        }
        return sum;
    }

    public override string ToString()
    {
        StringBuilder sb = new StringBuilder();
        sb.Append(Name).Append(" (фігур: ").Append(parts.Count).AppendLine("):");
        foreach (Shape shape in parts)
        {
            sb.Append("  - ").AppendLine(shape.ToString());
        }
        sb.Append("Загальна площа = ").Append(Area().ToString("0.####", CultureInfo.InvariantCulture));
        return sb.ToString();
    }
}
