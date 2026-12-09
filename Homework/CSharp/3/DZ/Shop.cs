using System;

internal class Shop
{
    private string name = "";
    private string address = "";
    private string profile = "";
    private string phone = "";
    private string email = "";

    public void Input()
    {
        name = ConsoleInput.ReadNonEmpty("Назва магазину: ");
        address = ConsoleInput.ReadNonEmpty("Адреса: ");
        profile = ConsoleInput.ReadNonEmpty("Опис профілю магазину: ");
        phone = ConsoleInput.ReadNonEmpty("Контактний телефон: ");
        email = ConsoleInput.ReadNonEmpty("Контактний email: ");
    }

    public void Print()
    {
        Console.WriteLine($"Магазин: {name}");
        Console.WriteLine($"Адреса: {address}");
        Console.WriteLine($"Профіль: {profile}");
        Console.WriteLine($"Телефон: {phone}");
        Console.WriteLine($"Email: {email}");
    }

    public string GetName() { return name; }
    public void SetName(string value) { name = value; }

    public string GetAddress() { return address; }
    public void SetAddress(string value) { address = value; }

    public string GetProfile() { return profile; }
    public void SetProfile(string value) { profile = value; }

    public string GetPhone() { return phone; }
    public void SetPhone(string value) { phone = value; }

    public string GetEmail() { return email; }
    public void SetEmail(string value) { email = value; }
}
