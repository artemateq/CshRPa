using System;

internal class Book
{
    private string title;
    private string author;
    private int year;

    public Book(string title, string author, int year)
    {
        Title = title;
        Author = author;
        Year = year;
    }

    public string Title
    {
        get { return title; }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Назва книжки не може бути порожньою.");
            title = value.Trim();
        }
    }

    public string Author
    {
        get { return author; }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Автор не може бути порожнім.");
            author = value.Trim();
        }
    }

    public int Year
    {
        get { return year; }
        set
        {
            if (value < 0 || value > DateTime.Now.Year)
                throw new ArgumentException("Некоректний рік видання.");
            year = value;
        }
    }

    public static bool operator ==(Book a, Book b)
    {
        if (ReferenceEquals(a, b)) return true;
        if (ReferenceEquals(a, null) || ReferenceEquals(b, null)) return false;
        return string.Equals(a.Title, b.Title, StringComparison.OrdinalIgnoreCase)
            && string.Equals(a.Author, b.Author, StringComparison.OrdinalIgnoreCase);
    }

    public static bool operator !=(Book a, Book b)
    {
        return !(a == b);
    }

    public override bool Equals(object obj)
    {
        Book other = obj as Book;
        return !ReferenceEquals(other, null) && this == other;
    }

    public override int GetHashCode()
    {
        return StringComparer.OrdinalIgnoreCase.GetHashCode(Title) * 31
             + StringComparer.OrdinalIgnoreCase.GetHashCode(Author);
    }

    public override string ToString()
    {
        return $"\"{Title}\" - {Author}, {Year}";
    }
}
