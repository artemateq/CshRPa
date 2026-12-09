using System;

internal class Money
{
    private readonly long totalKopecks;

    public Money(long hryvnias, int kopecks)
    {
        if (kopecks < 0 || kopecks > 99)
            throw new ArgumentException("Копійок має бути від 0 до 99.");
        if (hryvnias < 0)
            throw new BankruptException();

        totalKopecks = checked(hryvnias * 100 + kopecks);
    }

    private Money(long totalKopecks)
    {
        if (totalKopecks < 0)
            throw new BankruptException();

        this.totalKopecks = totalKopecks;
    }

    public long Hryvnias
    {
        get { return totalKopecks / 100; }
    }

    public int Kopecks
    {
        get { return (int)(totalKopecks % 100); }
    }

    public static Money operator +(Money a, Money b)
    {
        return new Money(checked(a.totalKopecks + b.totalKopecks));
    }

    public static Money operator -(Money a, Money b)
    {
        return new Money(a.totalKopecks - b.totalKopecks);
    }

    public static Money operator *(Money a, int factor)
    {
        return new Money(checked(a.totalKopecks * factor));
    }

    public static Money operator *(int factor, Money a)
    {
        return a * factor;
    }

    public static Money operator /(Money a, int divisor)
    {
        if (divisor == 0)
            throw new DivideByZeroException("Ділення суми на нуль.");

        return new Money(a.totalKopecks / divisor);
    }

    public static Money operator ++(Money a)
    {
        return new Money(checked(a.totalKopecks + 1));
    }

    public static Money operator --(Money a)
    {
        return new Money(a.totalKopecks - 1);
    }

    public static bool operator <(Money a, Money b)
    {
        return a.totalKopecks < b.totalKopecks;
    }

    public static bool operator >(Money a, Money b)
    {
        return a.totalKopecks > b.totalKopecks;
    }

    public static bool operator ==(Money a, Money b)
    {
        if (ReferenceEquals(a, b)) return true;
        if (ReferenceEquals(a, null) || ReferenceEquals(b, null)) return false;
        return a.totalKopecks == b.totalKopecks;
    }

    public static bool operator !=(Money a, Money b)
    {
        return !(a == b);
    }

    public override bool Equals(object obj)
    {
        Money other = obj as Money;
        return !ReferenceEquals(other, null) && this == other;
    }

    public override int GetHashCode()
    {
        return totalKopecks.GetHashCode();
    }

    public override string ToString()
    {
        return $"{Hryvnias} грн {Kopecks:00} коп";
    }
}
