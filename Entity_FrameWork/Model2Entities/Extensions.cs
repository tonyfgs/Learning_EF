using System.Collections;
using System.Security.Principal;
using Entities;
using Model;

namespace Model2Entities;

public static class Extensions
{
    
    public static BookEntity ToEntity(this Book model)
        => new BookEntity { Id = model.Id, Title = model.Title, Author = model.Author, Isbn = model.Isbn };
    public static PersonEntity ToEntity(this Person pers)
        => new PersonEntity{ Id = pers.Id, FirstName = pers.FirstName, LastName = pers.LastName};
    
    
    
    public static Book ToBook(this BookEntity entity)
        => new Book(entity.Id, entity.Title, entity.Author, entity.Isbn);
    public static Person ToPerson(this PersonEntity personEntity)
        => new Person(personEntity.Id, personEntity.FirstName, personEntity.LastName, new List<Book>());
    
    

    public static IEnumerable<Book> ToBooks(this IEnumerable<BookEntity> bes) => bes.Select(ToBook);
    public static IEnumerable<Person> ToPersons(this IEnumerable<PersonEntity> pers) => pers.Select(ToPerson);
    
    
    
    public static IEnumerable<BookEntity> ToBookEntities(this IEnumerable<Book> bs) => bs.Select(ToEntity);
    public static IEnumerable<PersonEntity> ToPersonEntities(this IEnumerable<Person> pers) => pers.Select(ToEntity);
}