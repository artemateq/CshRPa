using System;

internal class Fraction
{
    private long numerator;
    private long denominator;

    public Fraction(long numerator, long denominator)
    {
        this.numerator = numerator;
        Denominator = denominator;
    }

    public long Numerator
    {
        get { return numerator; }
        set { numerator = value; }
    }

    public long Denominator
    {
        get { return denominator; }
        set
        {
            if (value == 0)
                throw new ArgumentException("Знаменник не може дорівнювати нулю.");
            denominator = value;
        }
    }

    public Fraction Reduce()
    {
        long n = numerator;
        long d = denominator;

        if (d < 0)
        {
            n = -n;
            d = -d;
        }

        long gcd = Gcd(Math.Abs(n), d);
        return new Fraction(n / gcd, d / gcd);
    }

    public static Fraction operator +(Fraction a, Fraction b)
    {
        return new Fraction(a.Numerator * b.Denominator + b.Numerator * a.Denominator,
                            a.Denominator * b.Denominator).Reduce();
    }

    public static Fraction operator -(Fraction a, Fraction b)
    {
        return new Fraction(a.Numerator * b.Denominator - b.Numerator * a.Denominator,
                            a.Denominator * b.Denominator).Reduce();
    }

    public static Fraction operator *(Fraction a, Fraction b)
    {
        return new Fraction(a.Numerator * b.Numerator,
                            a.Denominator * b.Denominator).Reduce();
    }

    public static Fraction operator /(Fraction a, Fraction b)
    {
        if (b.Numerator == 0)
            throw new DivideByZeroException("Ділення на дріб, що дорівнює нулю.");

        return new Fraction(a.Numerator * b.Denominator,
                            a.Denominator * b.Numerator).Reduce();
    }

    public static bool operator ==(Fraction a, Fraction b)
    {
        if (ReferenceEquals(a, b)) return true;
        if (ReferenceEquals(a, null) || ReferenceEquals(b, null)) return false;

        Fraction x = a.Reduce();
        Fraction y = b.Reduce();
        return x.Numerator == y.Numerator && x.Denominator == y.Denominator;
    }

    public static bool operator !=(Fraction a, Fraction b)
    {
        return !(a == b);
    }

    public override bool Equals(object obj)
    {
        Fraction other = obj as Fraction;
        return !ReferenceEquals(other, null) && this == other;
    }

    public override int GetHashCode()
    {
        Fraction r = Reduce();
        return r.Numerator.GetHashCode() * 31 + r.Denominator.GetHashCode();
    }

    public override string ToString()
    {
        return denominator == 1 ? numerator.ToString() : $"{numerator}/{denominator}";
    }

    private static long Gcd(long a, long b)
    {
        while (b != 0)
        {
            long t = a % b;
            a = b;
            b = t;
        }
        return a == 0 ? 1 : a;
    }
}
