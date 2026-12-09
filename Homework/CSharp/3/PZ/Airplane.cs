using System;

internal class Airplane
{
    private string name = "";
    private string manufacturer = "";
    private int year;
    private string type = "";

    public Airplane()
    {
    }

    public Airplane(string name) : this(name, "")
    {
    }

    public Airplane(string name, string manufacturer) : this(name, manufacturer, 0, "")
    {
    }

    public Airplane(string name, string manufacturer, int year, string type)
    {
        this.name = name;
        this.manufacturer = manufacturer;
        this.year = year;
        this.type = type;
    }

    public void Input()
    {
        name = ConsoleInput.ReadNonEmpty("Назва літака: ");
        manufacturer = ConsoleInput.ReadNonEmpty("Виробник: ");
        year = ConsoleInput.ReadInt("Рік випуску: ", 1900, DateTime.Now.Year);
        type = ConsoleInput.ReadNonEmpty("Тип літака: ");
    }

    public void Input(string namePrefix)
    {
        name = ConsoleInput.ReadNonEmpty(namePrefix + " - назва літака: ");
        manufacturer = ConsoleInput.ReadNonEmpty(namePrefix + " - виробник: ");
        year = ConsoleInput.ReadInt(namePrefix + " - рік випуску: ", 1900, DateTime.Now.Year);
        type = ConsoleInput.ReadNonEmpty(namePrefix + " - тип літака: ");
    }

    public void Print()
    {
        Console.WriteLine($"Літак: {name}");
        Console.WriteLine($"Виробник: {manufacturer}");
        Console.WriteLine($"Рік випуску: {(year == 0 ? "не вказано" : year.ToString())}");
        Console.WriteLine($"Тип: {(type.Length == 0 ? "не вказано" : type)}");
    }

    public void Print(string title)
    {
        Console.WriteLine($"=== {title} ===");
        Print();
    }

    public void SetData(string name, string manufacturer)
    {
        this.name = name;
        this.manufacturer = manufacturer;
    }

    public void SetData(string name, string manufacturer, int year, string type)
    {
        SetData(name, manufacturer);
        this.year = year;
        this.type = type;
    }

    public string GetName() { return name; }
    public void SetName(string value) { name = value; }

    public string GetManufacturer() { return manufacturer; }
    public void SetManufacturer(string value) { manufacturer = value; }

    public int GetYear() { return year; }
    public void SetYear(int value) { year = value; }

    public string GetAirplaneType() { return type; }
    public void SetAirplaneType(string value) { type = value; }
}
