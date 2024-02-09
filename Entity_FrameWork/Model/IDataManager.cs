namespace Model;

public interface IDataManager
{
    Task<IEnumerable<Book>> GetBooks(int index, int count, BookOrderCriteria orderCriterium);
    Task<IEnumerable<Book>> GetBooksByTitle(string title, int index, int count, BookOrderCriteria orderCriterium);
    Task<IEnumerable<Book>> GetBooksByAuthor(string author, int index, int count, BookOrderCriteria orderCriterium);
    Task<IEnumerable<Book>> GetBooksByIsbn(string isbn, int index, int count, BookOrderCriteria orderCriterium);
    Task<Book?> GetBookById(long id);
    Task<Book> CreateBook(string title, string author, string isbn);
    Task<Book?> UpdateBook(long id, string title, string author, string isbn);
    Task<bool> DeleteBook(long id);
}