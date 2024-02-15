using System.Collections;

namespace Model;

public class Person
{
    // Declaration of the properties
    public long Id { get; }
    
    private string _firstName = string.Empty;
    
    private string _lastName = string.Empty;

    private ICollection<Book>? _books = new List<Book>() ;
    
    public ICollection<Book>? Books
    {
        get => _books;
        set => _books = value;
    }

    public string FirstName
    {
        get => _firstName;
        set => _firstName = string.IsNullOrWhiteSpace(value) ? "" : value;
    }

    public string LastName
    {
        get => _lastName;
        set => _lastName = string.IsNullOrEmpty(value) ? "" : value;
    }
    
    
    // Constructor
    public Person(string firstName, string lastName, ICollection<Book>? books)
    {
        FirstName = firstName;
        LastName = lastName;
        Books = books;
    }
    public Person(long id, string firstName, string lastName,ICollection<Book>? books ) :this(firstName,lastName, books)
    {
        this.Id = id;
    }
    
    // ToString method
    
    public override string ToString()
    {
        return $"{Id} {FirstName} {LastName}";
    }
    
    
    
    // Equals method
    public bool Equals(Person obj)
    {
        if (obj.Id.Equals(0) || Id.Equals(0))
        {
            return LastName.Equals(obj.LastName) && FirstName.Equals(obj?.FirstName);
        }

        return Id.Equals(obj.Id);
    }
    public override bool Equals(object? obj)
    {
        if (obj is Person person)
        {
            return Id == person.Id && LastName.Equals(person.LastName) && FirstName.Equals(person.FirstName);
        }
        return false;
    }
    
    
    
    // GetHashCode method
    public override int GetHashCode()
    {
        return HashCode.Combine(Id, LastName, FirstName);
    }
}