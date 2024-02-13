// See https://aka.ms/new-console-template for more information
using Model2Entities;
using Model;
using SQLitePCL;


class Program
{

    public static async Task Main()
    {
        var context = new DbDataMangers();
        
        
        // Execution of testing methods 
        
        //await TestGetBooks(BookOrderCriteria.ByAuthor);
        //await TestGetBooksByTitle(BookOrderCriteria.None);
        //await TestGetBooksByAuthor(BookOrderCriteria.None);
        //await TestGetBooksByIsbn(BookOrderCriteria.None);
        // await TestCreateBook();
        //await TestUpdateBook();
        //await TestDeleteBook();
        
        // Test GetBookById method
        async Task TestGetBooks(BookOrderCriteria orderCriteria)
        {
            var books = await context.GetBooks(0, 10, orderCriteria);
            foreach (var book in books) { Console.WriteLine(book); }
        }
        
        // Test GetBooksByTitle method on title who contains "Le"
        async Task TestGetBooksByTitle(BookOrderCriteria orderCriteria)
        {
            var books = await context?.GetBooksByTitle("Le", 0, 10, orderCriteria)!;
            foreach (var book in books) { Console.WriteLine(book); }
        }
        
        // Test GetBooksByAuthor method on author "J.R.R. Tolkien"
        async Task TestGetBooksByAuthor(BookOrderCriteria orderCriteria)
        {
            var books = await context?.GetBooksByAuthor("J.R.R. Tolkien", 0, 10, orderCriteria)!;
            foreach (var book in books) { Console.WriteLine(book); }
        }
        
        // Test GetBooksByIsbn method on isbn "123456789"
        async Task TestGetBooksByIsbn(BookOrderCriteria orderCriteria)
        {
            var books = await context?.GetBooksByIsbn("123456789", 0, 10, orderCriteria)!;
            foreach (var book in books) { Console.WriteLine(book); }
        }
    
        // Test CreateBook method 
        async Task TestCreateBook()
        {
            var book = await context.CreateBook("La rivière à l'envers", "Jean-Claude Mourlevat", "978-2-07-061236-2");
            Console.WriteLine(book != null ? "Book Updated Successfully" : "Book Not Updated");
            await TestGetBooks(BookOrderCriteria.None);
        }
        
        // Test UpdateBook method on book id 7 on title becomes "La rivière à l'endroit"
        async Task TestUpdateBook()
        {
            var book = await context.UpdateBook(7, "La rivière à l'endroit", "Jean-Claude Mourlevat", "978-2-07-061236-2");
            Console.WriteLine(book != null ? "Book Updated Successfully" : "Book Not Updated");
            await TestGetBooks(BookOrderCriteria.None);
        }
        
        // Test DeleteBook method on book id 7
        async Task TestDeleteBook()
        {
            var book = await context.DeleteBook(7);
            Console.WriteLine(book.Equals(true) ? "Book Delete Successfully" : "Book Not Delete");
            await TestGetBooks(BookOrderCriteria.None);
        }
        
        
        
        
        
    }
}