using System;
using System.Net;

internal class WebSite
{
    private string name = "";
    private string url = "";
    private string description = "";
    private string ipAddress = "";

    public void Input()
    {
        name = ConsoleInput.ReadNonEmpty("Назва сайту: ");
        url = ConsoleInput.ReadNonEmpty("Шлях до сайту (URL): ");
        description = ConsoleInput.ReadNonEmpty("Опис сайту: ");

        while (true)
        {
            string ip = ConsoleInput.ReadNonEmpty("IP-адреса сайту: ");
            IPAddress parsed;
            if (IPAddress.TryParse(ip, out parsed))
            {
                ipAddress = parsed.ToString();
                break;
            }
            Console.WriteLine("Некоректна IP-адреса.");
        }
    }

    public void Print()
    {
        Console.WriteLine($"Сайт: {name}");
        Console.WriteLine($"Шлях: {url}");
        Console.WriteLine($"Опис: {description}");
        Console.WriteLine($"IP-адреса: {ipAddress}");
    }

    public string GetName() { return name; }
    public void SetName(string value) { name = value; }

    public string GetUrl() { return url; }
    public void SetUrl(string value) { url = value; }

    public string GetDescription() { return description; }
    public void SetDescription(string value) { description = value; }

    public string GetIpAddress() { return ipAddress; }
    public bool SetIpAddress(string value)
    {
        IPAddress parsed;
        if (!IPAddress.TryParse(value, out parsed)) return false;
        ipAddress = parsed.ToString();
        return true;
    }
}
