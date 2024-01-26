using Entities;
using Microsoft.EntityFrameworkCore.ChangeTracking.Internal;
using Microsoft.EntityFrameworkCore.Infrastructure;

namespace StubbedContextLib;
public class StubbedContext
{
    
    // Fonction permettant l'ajout de livre dans le Stub afin d'être ajouté en bd
    // Retourne une liste de livre
    public List<BookEntity> booksStub()
    {
        List<BookEntity> myBooksEntities = new List<BookEntity>();
        BookEntity VoyageBoutNuit = new BookEntity{Title = "Voyage au bout de la nuit ", Author = "Céline", Isbn = "9788867009459"},
        NuitDesTmp = new BookEntity { Title = "La Nuit des temps", Author = "Barjavel", Isbn = "9789500416696" },
        Etranger = new BookEntity { Title = "L'Alchimiste: Roman", Author = "Paulo Coelho", Isbn = "9780694524440" };
        
        
        myBooksEntities.Add(VoyageBoutNuit);
        myBooksEntities.Add(NuitDesTmp);
        myBooksEntities.Add(Etranger);

        return myBooksEntities;
    }
}