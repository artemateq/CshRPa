using System;

internal class Course
{
    public Course(string name, int duration)
    {
        Name = name;
        Duration = duration;
    }

    public string Name { get; set; }

    public int Duration { get; set; }

    public override string ToString()
    {
        return $"Курс: {Name}, тривалість: {Duration} год.";
    }
}

internal class OnlineCourse : Course
{
    public OnlineCourse(string name, int duration, string platform) : base(name, duration)
    {
        Platform = platform;
    }

    public string Platform { get; set; }

    public override string ToString()
    {
        return $"{base.ToString()} Платформа: {Platform}.";
    }
}
