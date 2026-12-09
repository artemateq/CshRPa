using System;

internal class BankruptException : ApplicationException
{
    public BankruptException() : base("Банкрут: сума грошей не може бути від'ємною.")
    {
    }

    public BankruptException(string message) : base(message)
    {
    }
}
