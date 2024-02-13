using DbContextLib;
using Entities;
using Microsoft.EntityFrameworkCore;
using Model;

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

    public async Task<Book> CreateBook(string title, string author, string isbn)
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
}