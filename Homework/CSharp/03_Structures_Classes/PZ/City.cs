using System;
using System.Collections.Generic;

internal class City
{
    private string name = "";
    private string country = "";
    private long population;
    private string phoneCode = "";
    private List<string> districts = new List<string>();

    public void Input()
    {
        name = ConsoleInput.ReadNonEmpty("Назва міста: ");
        country = ConsoleInput.ReadNonEmpty("Назва країни: ");
        population = ConsoleInput.ReadPositiveLong("Кількість жителів: ");
        phoneCode = ConsoleInput.ReadNonEmpty("Телефонний код міста: ");

        string[] parts = ConsoleInput.ReadNonEmpty("Райони міста (через кому): ")
            .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
        districts.Clear();
        foreach (string part in parts)
        {
            string d = part.Trim();
            if (d.Length > 0) districts.Add(d);
        }
    }

    public void Print()
    {
        Console.WriteLine($"Місто: {name}");
        Console.WriteLine($"Країна: {country}");
        Console.WriteLine($"Кількість жителів: {population}");
        Console.WriteLine($"Телефонний код: {phoneCode}");
        Console.WriteLine($"Райони: {string.Join(", ", districts)}");
    }

    public string GetName() { return name; }
    public void SetName(string value) { name = value; }

    public string GetCountry() { return country; }
    public void SetCountry(string value) { country = value; }

    public long GetPopulation() { return population; }
    public void SetPopulation(long value) { population = value; }

    public string GetPhoneCode() { return phoneCode; }
    public void SetPhoneCode(string value) { phoneCode = value; }

    public string[] GetDistricts() { return districts.ToArray(); }
    public void SetDistricts(string[] value) { districts = new List<string>(value); }
}
