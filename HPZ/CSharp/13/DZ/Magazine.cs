using System;

internal class Magazine
{
    private string name = "";
    private int foundationYear;
    private string description = "";
    private string phone = "";
    private string email = "";

    public void Input()
    {
        name = ConsoleInput.ReadNonEmpty("Назва журналу: ");
        foundationYear = ConsoleInput.ReadInt("Рік заснування: ", 1400, DateTime.Now.Year);
        description = ConsoleInput.ReadNonEmpty("Опис журналу: ");
        phone = ConsoleInput.ReadNonEmpty("Контактний телефон: ");
        email = ConsoleInput.ReadNonEmpty("Контактний email: ");
    }

    public void Print()
    {
        Console.WriteLine($"Журнал: {name}");
        Console.WriteLine($"Рік заснування: {foundationYear}");
        Console.WriteLine($"Опис: {description}");
        Console.WriteLine($"Телефон: {phone}");
        Console.WriteLine($"Email: {email}");
    }

    public string GetName() { return name; }
    public void SetName(string value) { name = value; }

    public int GetFoundationYear() { return foundationYear; }
    public void SetFoundationYear(int value) { foundationYear = value; }

    public string GetDescription() { return description; }
    public void SetDescription(string value) { description = value; }

    public string GetPhone() { return phone; }
    public void SetPhone(string value) { phone = value; }

    public string GetEmail() { return email; }
    public void SetEmail(string value) { email = value; }
}
