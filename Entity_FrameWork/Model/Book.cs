using System.Collections;

namespace Model;

public class Book : IEnumerable
{
    public long Id { get; }
    
    private string _title = string.Empty;
    public string Title
    {
        get => _title;
        set => _title = string.IsNullOrWhiteSpace(value) ? "" : value;
    }
    
    private string _author = string.Empty;
    public string Author
    {
        get => _author;
        set => _author = string.IsNullOrWhiteSpace(value) ? "" : value;
    }
    
    private string _isbn = string.Empty;
    public string Isbn
    {
        get => _isbn;
        set => _isbn = string.IsNullOrWhiteSpace(value) ? "" : value;
    }
    
    public Book(long id, string title, string author, string isbn) : this(title, author, isbn)
    {
        Id = id;
    }


    public Book(string title, string author, string isbn)
    {
        Title = title;
        Author = author;
        Isbn = isbn;
    }

    public override string ToString()
    {
        return $"(ID: {Id}, Title: {Title}, Author: {Author})";
    }

    public bool Equals(Book obj)
    {
        if(Id == 0 || obj.Id == 0)
        {
            return Author.Equals(obj.Author) && Title.Equals(obj.Title) && Isbn.Equals(obj.Isbn);
        }
        else 
        {
            return Id == obj.Id;
        }
    }

    public override bool Equals(object? obj)
    {
        if (obj is Book book)
        {
            return Id == book.Id && Title == book.Title && Author == book.Author && Isbn == book.Isbn;
        }
        return false;
    }
    
    public override int GetHashCode()
    {
        return HashCode.Combine(Id, Title, Author, Isbn);

    }


    public IEnumerator GetEnumerator()
    {
        throw new NotImplementedException();
    }
}