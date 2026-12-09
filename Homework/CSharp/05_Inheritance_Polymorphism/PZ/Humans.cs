using System;
using System.Text;

internal class Human
{
    public Human(string name, int age)
    {
        Name = name;
        Age = age;
    }

    public string Name { get; set; }

    public int Age { get; set; }

    public virtual void DoWork()
    {
        Console.WriteLine($"Людина {Name} працює.");
    }

    public override string ToString()
    {
        StringBuilder sb = new StringBuilder();
        sb.Append("Ім'я: ").Append(Name).AppendLine();
        sb.Append("Вік: ").Append(Age);
        return sb.ToString();
    }
}

internal class Builder : Human
{
    public Builder(string name, int age, string position) : base(name, age)
    {
        Position = position;
    }

    public string Position { get; set; }

    public override void DoWork()
    {
        Console.WriteLine($"Будівельник {Name} будує!");
    }

    public override string ToString()
    {
        StringBuilder sb = new StringBuilder(base.ToString());
        sb.AppendLine();
        sb.Append("Посада: ").Append(Position);
        return sb.ToString();
    }
}

internal class Sailor : Human
{
    public Sailor(string name, int age, string rank) : base(name, age)
    {
        Rank = rank;
    }

    public string Rank { get; set; }

    public override void DoWork()
    {
        Console.WriteLine($"Моряк {Name} пливе!");
    }

    public override string ToString()
    {
        StringBuilder sb = new StringBuilder(base.ToString());
        sb.AppendLine();
        sb.Append("Звання: ").Append(Rank);
        return sb.ToString();
    }
}

internal class Pilot : Human
{
    public Pilot(string name, int age, int flights) : base(name, age)
    {
        Flights = flights;
    }

    public int Flights { get; set; }

    public override void DoWork()
    {
        Console.WriteLine($"Льотчик {Name} летить!");
    }

    public override string ToString()
    {
        StringBuilder sb = new StringBuilder(base.ToString());
        sb.AppendLine();
        sb.Append("Кількість рейсів: ").Append(Flights);
        return sb.ToString();
    }
}
