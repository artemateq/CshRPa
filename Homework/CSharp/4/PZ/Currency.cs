using System;
using System.Globalization;

internal abstract class Currency
{
    protected Currency(string name, decimal amount)
    {
        Name = name;
        Amount = amount;
    }

    public string Name { get; private set; }

    public decimal Amount { get; set; }

    public abstract decimal ExchangeRate { get; }

    public decimal ValueInUsd
    {
        get { return Amount * ExchangeRate; }
    }

    public override string ToString()
    {
        return $"{Amount.ToString("0.00", CultureInfo.InvariantCulture)} {Name}";
    }

    protected static decimal CheckRate(decimal value)
    {
        if (value <= 0)
            throw new ArgumentException("Курс має бути додатним.");
        return value;
    }
}

internal class Usd : Currency
{
    public Usd(decimal amount) : base("USD", amount)
    {
    }

    public override decimal ExchangeRate
    {
        get { return 1m; }
    }

    public static implicit operator Usd(Eur eur)
    {
        return new Usd(eur.ValueInUsd);
    }

    public static implicit operator Usd(Gbp gbp)
    {
        return new Usd(gbp.ValueInUsd);
    }

    public static explicit operator Eur(Usd usd)
    {
        return new Eur(usd.ValueInUsd / Eur.Rate);
    }

    public static explicit operator Gbp(Usd usd)
    {
        return new Gbp(usd.ValueInUsd / Gbp.Rate);
    }
}

internal class Eur : Currency
{
    private static decimal rate = 1.08m;

    public Eur(decimal amount) : base("EUR", amount)
    {
    }

    public static decimal Rate
    {
        get { return rate; }
        set { rate = CheckRate(value); }
    }

    public override decimal ExchangeRate
    {
        get { return rate; }
    }

    public static explicit operator Gbp(Eur eur)
    {
        return new Gbp(eur.ValueInUsd / Gbp.Rate);
    }
}

internal class Gbp : Currency
{
    private static decimal rate = 1.27m;

    public Gbp(decimal amount) : base("GBP", amount)
    {
    }

    public static decimal Rate
    {
        get { return rate; }
        set { rate = CheckRate(value); }
    }

    public override decimal ExchangeRate
    {
        get { return rate; }
    }

    public static explicit operator Eur(Gbp gbp)
    {
        return new Eur(gbp.ValueInUsd / Eur.Rate);
    }
}
