using System;
using System.Collections.Generic;
using System.Text;

internal class Passport
{
    public Passport(string country, string lastName, string firstName, DateTime birthDate,
                    string number, DateTime issueDate, string issuedBy)
    {
        Country = country;
        LastName = lastName;
        FirstName = firstName;
        BirthDate = birthDate;
        Number = number;
        IssueDate = issueDate;
        IssuedBy = issuedBy;
    }

    public string Country { get; set; }

    public string LastName { get; set; }

    public string FirstName { get; set; }

    public DateTime BirthDate { get; set; }

    public string Number { get; set; }

    public DateTime IssueDate { get; set; }

    public string IssuedBy { get; set; }

    public override string ToString()
    {
        StringBuilder sb = new StringBuilder();
        sb.Append("Країна: ").Append(Country).AppendLine();
        sb.Append("Прізвище: ").Append(LastName).AppendLine();
        sb.Append("Ім'я: ").Append(FirstName).AppendLine();
        sb.Append("Дата народження: ").Append(BirthDate.ToString("dd.MM.yyyy")).AppendLine();
        sb.Append("Номер паспорта: ").Append(Number).AppendLine();
        sb.Append("Дата видачі: ").Append(IssueDate.ToString("dd.MM.yyyy")).AppendLine();
        sb.Append("Ким видано: ").Append(IssuedBy);
        return sb.ToString();
    }
}

internal class Visa
{
    public Visa(string country, string type, DateTime validFrom, DateTime validTo)
    {
        Country = country;
        Type = type;
        ValidFrom = validFrom;
        ValidTo = validTo;
    }

    public string Country { get; set; }

    public string Type { get; set; }

    public DateTime ValidFrom { get; set; }

    public DateTime ValidTo { get; set; }

    public override string ToString()
    {
        return $"{Country}, тип {Type}, {ValidFrom:dd.MM.yyyy} - {ValidTo:dd.MM.yyyy}";
    }
}

internal class ForeignPassport : Passport
{
    private readonly List<Visa> visas = new List<Visa>();

    public ForeignPassport(string country, string lastName, string firstName, DateTime birthDate,
                           string number, DateTime issueDate, string issuedBy, string foreignNumber)
        : base(country, lastName, firstName, birthDate, number, issueDate, issuedBy)
    {
        ForeignNumber = foreignNumber;
    }

    public string ForeignNumber { get; set; }

    public Visa[] Visas
    {
        get { return visas.ToArray(); }
    }

    public void AddVisa(Visa visa)
    {
        visas.Add(visa);
    }

    public override string ToString()
    {
        StringBuilder sb = new StringBuilder(base.ToString());
        sb.AppendLine();
        sb.Append("Номер закордонного паспорта: ").Append(ForeignNumber).AppendLine();
        sb.Append("Візи:");
        if (visas.Count == 0)
        {
            sb.Append(" немає");
        }
        else
        {
            foreach (Visa visa in visas)
            {
                sb.AppendLine().Append("  - ").Append(visa);
            }
        }
        return sb.ToString();
    }
}
