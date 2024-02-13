using Entities;
using Model;

namespace Model2Entities;

public static class Extensions
{
    public static BookEntity ToEntity(this Book model)
        => new BookEntity
        {
            Id = model.Id,
            Title = model.Title,
            Author = model.Author,
            Isbn = model.Isbn
        };
    public static Book ToBook(this BookEntity entity)
        => new Book(entity.Id, entity.Title, entity.Author, entity.Isbn);


    public static IEnumerable<Book> ToBooks(this IEnumerable<BookEntity> bes) => bes.Select(ToBook);
    public static IEnumerable<BookEntity> ToBookEntities(this IEnumerable<Book> bs) => bs.Select(ToEntity);
}