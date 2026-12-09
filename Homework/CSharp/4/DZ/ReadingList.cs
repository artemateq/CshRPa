using System;
using System.Collections.Generic;

internal class ReadingList
{
    private readonly List<Book> books = new List<Book>();

    public int Count
    {
        get { return books.Count; }
    }

    public Book this[int index]
    {
        get
        {
            if (index < 0 || index >= books.Count)
                throw new IndexOutOfRangeException("Книжки з таким номером немає в списку.");
            return books[index];
        }
        set
        {
            if (index < 0 || index >= books.Count)
                throw new IndexOutOfRangeException("Книжки з таким номером немає в списку.");
            books[index] = value;
        }
    }

    public Book this[string title]
    {
        get
        {
            foreach (Book book in books)
            {
                if (string.Equals(book.Title, title, StringComparison.OrdinalIgnoreCase))
                    return book;
            }
            return null;
        }
    }

    public bool Add(Book book)
    {
        if (Contains(book)) return false;
        books.Add(book);
        return true;
    }

    public bool Remove(Book book)
    {
        for (int i = 0; i < books.Count; i++)
        {
            if (books[i] == book)
            {
                books.RemoveAt(i);
                return true;
            }
        }
        return false;
    }

    public bool Contains(Book book)
    {
        foreach (Book b in books)
        {
            if (b == book) return true;
        }
        return false;
    }

    public bool Contains(string title)
    {
        return this[title] != null;
    }

    public void Print()
    {
        if (books.Count == 0)
        {
            Console.WriteLine("Список порожній.");
            return;
        }

        for (int i = 0; i < books.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {books[i]}");
        }
    }

    public static ReadingList operator +(ReadingList list, Book book)
    {
        ReadingList result = list.Copy();
        result.Add(book);
        return result;
    }

    public static ReadingList operator -(ReadingList list, Book book)
    {
        ReadingList result = list.Copy();
        result.Remove(book);
        return result;
    }

    private ReadingList Copy()
    {
        ReadingList copy = new ReadingList();
        copy.books.AddRange(books);
        return copy;
    }
}
