using System;

internal class Employee
{
    private string fullName = "";
    private DateTime birthDate;
    private string phone = "";
    private string email = "";
    private string position = "";
    private string duties = "";

    public void Input()
    {
        fullName = ConsoleInput.ReadNonEmpty("ПІБ: ");
        birthDate = ConsoleInput.ReadDate("Дата народження (дд.мм.рррр): ");
        phone = ConsoleInput.ReadNonEmpty("Контактний телефон: ");
        email = ConsoleInput.ReadNonEmpty("Робочий email: ");
        position = ConsoleInput.ReadNonEmpty("Посада: ");
        duties = ConsoleInput.ReadNonEmpty("Опис службових обов'язків: ");
    }

    public void Print()
    {
        Console.WriteLine($"ПІБ: {fullName}");
        Console.WriteLine($"Дата народження: {birthDate:dd.MM.yyyy}");
        Console.WriteLine($"Телефон: {phone}");
        Console.WriteLine($"Email: {email}");
        Console.WriteLine($"Посада: {position}");
        Console.WriteLine($"Обов'язки: {duties}");
    }

    public string GetFullName() { return fullName; }
    public void SetFullName(string value) { fullName = value; }

    public DateTime GetBirthDate() { return birthDate; }
    public void SetBirthDate(DateTime value) { birthDate = value; }

    public string GetPhone() { return phone; }
    public void SetPhone(string value) { phone = value; }

    public string GetEmail() { return email; }
    public void SetEmail(string value) { email = value; }

    public string GetPosition() { return position; }
    public void SetPosition(string value) { position = value; }

    public string GetDuties() { return duties; }
    public void SetDuties(string value) { duties = value; }
}
