using System;
using System.Text;

internal abstract class Animal
{
    protected Animal(string name, int age, string habitat)
    {
        Name = name;
        Age = age;
        Habitat = habitat;
    }

    public string Name { get; set; }

    public int Age { get; set; }

    public string Habitat { get; set; }

    public abstract string Kind { get; }

    public abstract void DoSound();

    public override string ToString()
    {
        StringBuilder sb = new StringBuilder();
        sb.Append(Kind).Append(' ').Append(Name).AppendLine();
        sb.Append("Вік: ").Append(Age).AppendLine();
        sb.Append("Місце проживання: ").Append(Habitat);
        return sb.ToString();
    }
}

internal class Tiger : Animal
{
    public Tiger(string name, int age, int stripes) : base(name, age, "ліси та савани Азії")
    {
        Stripes = stripes;
    }

    public int Stripes { get; set; }

    public override string Kind
    {
        get { return "Тигр"; }
    }

    public override void DoSound()
    {
        Console.WriteLine($"Тигр {Name}: Р-р-р-р-р!");
    }

    public void Hunt()
    {
        Console.WriteLine($"Тигр {Name} підкрадається до здобичі.");
    }

    public override string ToString()
    {
        StringBuilder sb = new StringBuilder(base.ToString());
        sb.AppendLine();
        sb.Append("Кількість смуг: ").Append(Stripes);
        return sb.ToString();
    }
}

internal class Crocodile : Animal
{
    public Crocodile(string name, int age, double length) : base(name, age, "річки та болота Африки")
    {
        Length = length;
    }

    public double Length { get; set; }

    public override string Kind
    {
        get { return "Крокодил"; }
    }

    public override void DoSound()
    {
        Console.WriteLine($"Крокодил {Name}: Гр-р-р-хрр!");
    }

    public void Swim()
    {
        Console.WriteLine($"Крокодил {Name} безшумно пливе.");
    }

    public override string ToString()
    {
        StringBuilder sb = new StringBuilder(base.ToString());
        sb.AppendLine();
        sb.Append("Довжина: ").Append(Length.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture)).Append(" м");
        return sb.ToString();
    }
}

internal class Kangaroo : Animal
{
    public Kangaroo(string name, int age, double jumpLength) : base(name, age, "рівнини Австралії")
    {
        JumpLength = jumpLength;
    }

    public double JumpLength { get; set; }

    public override string Kind
    {
        get { return "Кенгуру"; }
    }

    public override void DoSound()
    {
        Console.WriteLine($"Кенгуру {Name}: Цок-цок-хрип!");
    }

    public void Jump()
    {
        Console.WriteLine($"Кенгуру {Name} стрибає на {JumpLength.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture)} м.");
    }

    public override string ToString()
    {
        StringBuilder sb = new StringBuilder(base.ToString());
        sb.AppendLine();
        sb.Append("Довжина стрибка: ").Append(JumpLength.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture)).Append(" м");
        return sb.ToString();
    }
}
