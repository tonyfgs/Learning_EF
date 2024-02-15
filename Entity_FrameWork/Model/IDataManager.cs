using System.Collections;

namespace Model;

public interface IDataManager
{
    Task<IEnumerable<Book>> GetBooks(int index, int count, BookOrderCriteria orderCriterium);
    Task<IEnumerable<Book>> GetBooksByTitle(string title, int index, int count, BookOrderCriteria orderCriterium);
    Task<IEnumerable<Book>> GetBooksByAuthor(string author, int index, int count, BookOrderCriteria orderCriterium);
    Task<IEnumerable<Book>> GetBooksByIsbn(string isbn, int index, int count, BookOrderCriteria orderCriterium);
    Task<Book?> GetBookById(long id);
    Task<Book?> CreateBook(string title, string author, string isbn);
    Task<Book?> UpdateBook(long id, string title, string author, string isbn);
    Task<bool> DeleteBook(long id);
    Task<IEnumerable<Person>> GetPersons(int index, int count, PersonOrderCriteria orderCriterium);
    Task<IEnumerable<Person>> GetPersonsByName(string name, int index, int count, PersonOrderCriteria orderCriterium);
    Task<IEnumerable<Book?>> GetBooksBorrowedBy(Person person, int index, int count, BookOrderCriteria orderCriterium = BookOrderCriteria.None);
    Task<Person> GetPersonById(long id);
    Task<Person?> CreatePerson(string firstName, string lastName);
    Task<Person?> UpdatePerson(long id, Person person);
    Task<bool> DeletePerson(long id);
    Task<bool> BorrowBook(Book book, Person person);
    Task<bool> ReturnBook(Book book, Person person);
}