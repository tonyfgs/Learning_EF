using DbContextLib;
using Entities;
using Microsoft.EntityFrameworkCore;
using Model;
using SQLitePCL;

namespace Model2Entities;

public class DbDataMangers : IDataManager
{
    public async Task<IEnumerable<Book>> GetBooks(int index, int count, BookOrderCriteria orderCriterium)
    {
        List<Book> books = new();
        using (var context = new LibraryContext(new DbContextOptions<LibraryContext>()))
        {
            await Task.Run((() =>
                    {
                        switch (orderCriterium)
                        {
                            case BookOrderCriteria.None:
                                books.AddRange(context.BooksSet.Skip(index * count)
                                    .Take(count)
                                    .ToBooks());
                                break;
                            case BookOrderCriteria.ByTitle:
                                books.AddRange(context.BooksSet.OrderBy(b => b.Title).Skip(index * count)
                                    .Take(count)
                                    .ToBooks());
                                break;
                            case BookOrderCriteria.ByAuthor:
                                books.AddRange(context.BooksSet.OrderBy(b => b.Author).Skip(index * count)
                                    .Take(count)
                                    .ToBooks());
                                break;
                            case BookOrderCriteria.ByIsbn:
                                books.AddRange(context.BooksSet.OrderBy(b => b.Isbn).Skip(index * count)
                                    .Take(count)
                                    .ToBooks());
                                break;
                        }
                    }
                ));
        }

        return books;
    }

    public async Task<IEnumerable<Book>> GetBooksByTitle(string title, int index, int count, BookOrderCriteria orderCriterium)
    {
        List<Book> books = new();
        using (var context = new LibraryContext(new DbContextOptions<LibraryContext>()))
        {
            await Task.Run((() =>
                    {
                        switch (orderCriterium)
                        {
                            case BookOrderCriteria.None:
                                books.AddRange(context.BooksSet.Where(b => b.Title.Contains(title)).Skip(index * count)
                                    .Take(count)
                                    .ToBooks());
                                break;
                            case BookOrderCriteria.ByTitle:
                                books.AddRange(context.BooksSet.Where(b => b.Title.Contains(title))
                                    .OrderBy(b => b.Title).Skip(index * count)
                                    .Take(count)
                                    .ToBooks());
                                break;
                            case BookOrderCriteria.ByAuthor:
                                books.AddRange(context.BooksSet.Where(b => b.Title.Contains(title))
                                    .OrderBy(b => b.Author).Skip(index * count)
                                    .Take(count)
                                    .ToBooks());
                                break;
                            case BookOrderCriteria.ByIsbn:
                                books.AddRange(context.BooksSet.Where(b => b.Title.Contains(title)).OrderBy(b => b.Isbn)
                                    .Skip(index * count)
                                    .Take(count)
                                    .ToBooks()); 
                                break;
                        }
                    }
                ));
        }

        return books;
    }

    public async Task<IEnumerable<Book>> GetBooksByAuthor(string author, int index, int count, BookOrderCriteria orderCriterium)
    {
        List<Book> books = new();

        using (var context = new LibraryContext(new DbContextOptions<LibraryContext>()))
        {
            await Task.Run((() =>
                {
                    switch (orderCriterium)
                    {
                        case BookOrderCriteria.None:
                            books.AddRange(context.BooksSet.Where(b => b.Author.Contains(author)).Skip(index * count)
                                .Take(count)
                                .ToBooks());
                            break;
                        case BookOrderCriteria.ByAuthor:
                            books.AddRange(context.BooksSet.Where(b => b.Author.Contains(author))
                                .OrderBy(b => b.Author).Skip(index * count)
                                .Take(count)
                                .ToBooks());
                            break;
                        case BookOrderCriteria.ByTitle:
                            books.AddRange(context.BooksSet.Where(b => b.Author.Contains(author))
                                .OrderBy(b => b.Title).Skip(index * count)
                                .Take(count)
                                .ToBooks());
                            break;

                        case BookOrderCriteria.ByIsbn:
                            books.AddRange(context.BooksSet.Where(b => b.Author.Contains(author))
                                .Skip(index * count)
                                .Take(count)
                                .ToBooks());
                            break;
                    }
                }
            ));
        }

        return books;
    }

    public async Task<IEnumerable<Book>> GetBooksByIsbn(string isbn, int index, int count, BookOrderCriteria orderCriterium)
    {
        List<Book> books = new();
        using (var context = new LibraryContext( new DbContextOptions<LibraryContext>()))
        {
            await Task.Run((() =>
            {
                switch (orderCriterium)
                {
                    case BookOrderCriteria.None:
                        books.AddRange(context.BooksSet.Where(b => b.Isbn.Contains(isbn)).Skip(index * count)
                            .Take(count)
                            .ToBooks());
                        break;
                    case BookOrderCriteria.ByTitle:
                        books.AddRange(context.BooksSet.Where(b => b.Isbn.Contains(isbn)).OrderBy(b => b.Title)
                            .Skip(index * count)
                            .Take(count)
                            .ToBooks());
                        break;
                    case BookOrderCriteria.ByAuthor:
                        books.AddRange(context.BooksSet.Where(b => b.Isbn.Contains(isbn)).OrderBy(b => b.Author)
                            .Skip(index * count)
                            .Take(count)
                            .ToBooks());
                        break;
                    case BookOrderCriteria.ByIsbn:
                        books.AddRange(context.BooksSet.Where(b => b.Isbn.Contains(isbn)).OrderBy(b => b.Isbn)
                            .Skip(index * count)
                            .Take(count)
                            .ToBooks());
                        break;
                }
            }));
        }

        return books;
    }

    public async Task<Book?> GetBookById(long id)
    {
        List<Book> books = new();

        using (var context = new LibraryContext(new DbContextOptions<LibraryContext>()))
        {
            var bookEntity = await context.BooksSet.FirstOrDefaultAsync(b => b.Id == id);
            if (bookEntity != null)
            {
                return bookEntity.ToBook();
            }
        }

        return null;
    }

    public async Task<Book?> CreateBook(string title, string author, string isbn)
    {
        BookEntity? book = null;
        using (var context = new LibraryContext(new DbContextOptions<LibraryContext>()))
        {
            book = new BookEntity { Title = title, Author = author, Isbn = isbn };
            context.BooksSet.Add(book);
            await context.SaveChangesAsync();
        }

        return book.ToBook();
    }

    public async Task<Book?> UpdateBook(long id, string title, string author, string isbn)
    {
        using (var context = new LibraryContext(new DbContextOptions<LibraryContext>()))
        {
            var book = context.BooksSet.FirstOrDefault(b => b.Id.Equals(id));
            if (book.Equals(null)) return null;
            book.Author = author;
            book.Title = title;
            book.Isbn = isbn;
            await context.SaveChangesAsync();
        }
        return await GetBookById(id);
    }

    public async Task<bool> DeleteBook(long id)
    {
        bool result = false;
        using (var context = new LibraryContext(new DbContextOptions<LibraryContext>()))
        {
            var bookEntity = context.BooksSet.FirstOrDefault(b => b.Id.Equals(id));
            if (bookEntity == null) return false;
            context.BooksSet.Remove(bookEntity);
            result = await context.SaveChangesAsync() == 1;
        }

        return result;
    }

    public async Task<IEnumerable<Person>> GetPersons(int index, int count, PersonOrderCriteria orderCriterium)
    {
        List<Person> persons = new();
        using (var context = new LibraryContext(new DbContextOptions<LibraryContext>()))
        {
            await Task.Run((() =>
            {
                switch (orderCriterium)
                {
                    case PersonOrderCriteria.None :
                        persons.AddRange(context.PersonsSet.Include(p => p.Books).Skip(index * count).Take(count).ToPersons());
                        break;
                    
                    case PersonOrderCriteria.ByFirstName :
                        persons.AddRange(context.PersonsSet.Include(p => p.Books).Skip(index * count).OrderBy(p => p.FirstName).Take(count).ToPersons());
                        break;
                    case PersonOrderCriteria.ByLastName :
                        persons.AddRange(context.PersonsSet.Include(p => p.Books).Skip(index * count).OrderBy(p => p.LastName).Take(count).ToPersons());
                        break;
                }
            }));
        }

        return persons;
    }
    public async Task<IEnumerable<Person>> GetPersonsByName(string name, int index, int count, PersonOrderCriteria orderCriterium)
    {
        List<Person> persons = new();

        using (var context = new LibraryContext(new DbContextOptions<LibraryContext>()))
        {
            await Task.Run((() =>
            {
                switch (orderCriterium)
                {
                    case PersonOrderCriteria.None:
                        persons.AddRange(context.PersonsSet.Where(p => p.FirstName.Contains(name)).Include(p => p.Books).Skip(count * index).Take(count).ToPersons());
                        break;
                    case PersonOrderCriteria.ByFirstName:
                        persons.AddRange(context.PersonsSet.Where(p => p.FirstName.Contains(name)).Include(p => p.Books).OrderBy(p => p.FirstName).Skip(count * index).Take(count).ToPersons());
                        break;
                    case PersonOrderCriteria.ByLastName:
                        persons.AddRange(context.PersonsSet.Where(p => p.FirstName.Contains(name)).Include(p => p.Books).OrderBy(p => p.LastName).Skip(count * index).Take(count).ToPersons());
                        break;
                }
            }));
        }
        
        return persons;
    }

    
    public async Task<Person?> GetPersonById(long id)
    {
        List<Person> persons = new();
        
        using (var context = new LibraryContext(new DbContextOptions<LibraryContext>()))
        {
            var personEntity = await context.PersonsSet.FirstOrDefaultAsync(p => p.Id.Equals(id));
            if (personEntity != null)
            {
                return personEntity.ToPerson();
            }
        }

        return null;
    }
    
    public async Task<Person?> CreatePerson(string firstName, string lastName)
    {
        PersonEntity? newPerson = null; 
        using (var context = new LibraryContext(new DbContextOptions<LibraryContext>()))
        {
            newPerson = new PersonEntity { FirstName = firstName, LastName = lastName };
            context.PersonsSet.Add(newPerson);
            await context.SaveChangesAsync();
        }
        return newPerson.ToPerson();
    }

    public async Task<Person?> UpdatePerson(long id, Person person)
    {
        PersonEntity? personUpdate = null;
        using (var context = new LibraryContext(new DbContextOptions<LibraryContext>()))
        {
            personUpdate = await context.PersonsSet.FirstOrDefaultAsync(p => p.Id.Equals(id));
            if (personUpdate.Equals(null)) return null;
            personUpdate.FirstName = person.FirstName;
            personUpdate.LastName = person.LastName;
            await context.SaveChangesAsync();
        }
        return personUpdate.ToPerson();
    }

    public async Task<bool> DeletePerson(long id)
    {
        PersonEntity? personDeleted = null;
        using (var context = new LibraryContext(new DbContextOptions<LibraryContext>()))
        {
            personDeleted = await context.PersonsSet.FirstOrDefaultAsync(p => p.Id.Equals(id));
            if (personDeleted == null) return false;
            var booksBorrowed = await GetBooksBorrowedBy(personDeleted.ToPerson(), 0, 10, BookOrderCriteria.None);
            if (!booksBorrowed.Count().Equals(0))
            {
                foreach (var book in booksBorrowed )
                {
                    await ReturnBook(book, personDeleted.ToPerson());
                }
            }
            context.Remove(personDeleted);
            await context.SaveChangesAsync();
        }

        return true;
    }
    
    public async Task<IEnumerable<Book?>> GetBooksBorrowedBy(Person person, int index, int count, BookOrderCriteria orderCriterium = BookOrderCriteria.None)
    {
        List<Book?> books = new();
        using (var context = new LibraryContext(new DbContextOptions<LibraryContext>()))
        {
            await Task.Run((() =>
            {
                switch(orderCriterium)
                {
                    case BookOrderCriteria.None:
                            books.AddRange(context.BooksSet.Where(b => b.PersonEntityId.Equals(person.Id)).Skip(index*count).Take(count).ToBooks());
                        break;
                    case BookOrderCriteria.ByTitle:
                        books.AddRange(context.BooksSet.Where(b => b.PersonEntityId.Equals(person.Id)).OrderBy(b => b.Title).Skip(index*count).Take(count).ToBooks());
                        break;
                    case BookOrderCriteria.ByAuthor:
                        books.AddRange(context.BooksSet.Where(b => b.PersonEntityId.Equals(person.Id)).OrderBy(b => b.Author).Skip(index*count).Take(count).ToBooks());
                        break;
                }
            }));
        }
        return books;
    }

    

    

    public async Task<bool> BorrowBook(Book book, Person person)
    {
        PersonEntity? personEntity = null;
        BookEntity? bookEntity = null;
        using (var context = new LibraryContext(new DbContextOptions<LibraryContext>()))
        {
            personEntity = context.PersonsSet.FirstOrDefault(p => p.Id.Equals(person.Id));
            bookEntity = context.BooksSet.FirstOrDefault(b => b.Id.Equals(book.Id));
            if (personEntity == null || bookEntity == null) return false;
            bookEntity.PersonEntityId = personEntity.Id;
            personEntity.ToPerson().Books?.Add(book);
            await context.SaveChangesAsync();
        }
        return true;
    }

    public async Task<bool> ReturnBook(Book book, Person person)
    {
        PersonEntity? personEntity = null;
        BookEntity? bookEntity = null;
        using (var context = new LibraryContext(new DbContextOptions<LibraryContext>()))
        {
            personEntity = context.PersonsSet.FirstOrDefault(p => p.Id.Equals(person.Id));
            bookEntity = context.BooksSet.FirstOrDefault(b => b.Id.Equals(book.Id));
            if (personEntity == null || bookEntity == null) return false;
            bookEntity.PersonEntityId = null;
            personEntity.ToPerson().Books?.Add(null);
            await context.SaveChangesAsync();
        }
        return true;
    }
}