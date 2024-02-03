namespace Entities;

public class BookEntity
{
    public long Id { get; set; }
    
    public string Title { get; set; }
    
    public string Author { get; set; }
    
    public string Isbn { get; set; }
    
    public long? PersonEntityId { get; set; } = null!;

    public PersonEntity PersonEntity { get; set; } = null!;
}