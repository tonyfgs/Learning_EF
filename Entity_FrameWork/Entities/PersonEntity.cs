namespace Entities;

public class PersonEntity
{
    public long Id { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    
    public ICollection<BookEntity> Books { get; set; }
}