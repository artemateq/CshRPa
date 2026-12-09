using System;
using System.Globalization;

internal class CreditCard
{
    private decimal balance;
    private int cvc;

    public CreditCard(decimal balance, int cvc)
    {
        Balance = balance;
        CVC = cvc;
    }

    public decimal Balance
    {
        get { return balance; }
        set
        {
            if (value < 0)
                throw new InvalidOperationException("Недостатньо коштів на картці.");
            balance = value;
        }
    }

    public int CVC
    {
        get { return cvc; }
        set
        {
            if (value < 100 || value > 999)
                throw new ArgumentException("CVC має бути тризначним числом.");
            cvc = value;
        }
    }

    public static CreditCard operator +(CreditCard card, decimal amount)
    {
        return new CreditCard(card.Balance + amount, card.CVC);
    }

    public static CreditCard operator -(CreditCard card, decimal amount)
    {
        return new CreditCard(card.Balance - amount, card.CVC);
    }

    public static bool operator ==(CreditCard a, CreditCard b)
    {
        if (ReferenceEquals(a, b)) return true;
        if (ReferenceEquals(a, null) || ReferenceEquals(b, null)) return false;
        return a.CVC == b.CVC;
    }

    public static bool operator !=(CreditCard a, CreditCard b)
    {
        return !(a == b);
    }

    public static bool operator <(CreditCard a, CreditCard b)
    {
        return a.Balance < b.Balance;
    }

    public static bool operator >(CreditCard a, CreditCard b)
    {
        return a.Balance > b.Balance;
    }

    public override bool Equals(object obj)
    {
        CreditCard other = obj as CreditCard;
        return !ReferenceEquals(other, null) && this == other;
    }

    public override int GetHashCode()
    {
        return CVC;
    }

    public override string ToString()
    {
        return $"Баланс: {Balance.ToString("0.##", CultureInfo.InvariantCulture)}, CVC: {CVC}";
    }
}
