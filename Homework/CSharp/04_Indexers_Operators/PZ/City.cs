using System;

internal class City
{
    private long population;

    public City(string name, long population)
    {
        Name = name;
        Population = population;
    }

    public string Name { get; set; }

    public long Population
    {
        get { return population; }
        set
        {
            if (value < 0)
                throw new ArgumentException("Кількість мешканців не може бути від'ємною.");
            population = value;
        }
    }

    public static City operator +(City city, long amount)
    {
        return new City(city.Name, city.Population + amount);
    }

    public static City operator -(City city, long amount)
    {
        return new City(city.Name, city.Population - amount);
    }

    public static bool operator ==(City a, City b)
    {
        if (ReferenceEquals(a, b)) return true;
        if (ReferenceEquals(a, null) || ReferenceEquals(b, null)) return false;
        return a.Population == b.Population;
    }

    public static bool operator !=(City a, City b)
    {
        return !(a == b);
    }

    public static bool operator <(City a, City b)
    {
        return a.Population < b.Population;
    }

    public static bool operator >(City a, City b)
    {
        return a.Population > b.Population;
    }

    public override bool Equals(object obj)
    {
        City other = obj as City;
        return !ReferenceEquals(other, null) && this == other;
    }

    public override int GetHashCode()
    {
        return Population.GetHashCode();
    }

    public override string ToString()
    {
        return $"{Name}: {Population} мешканців";
    }
}
