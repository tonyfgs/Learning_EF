// See https://aka.ms/new-console-template for more information
using Model2Entities;
using Model;
using SQLitePCL;


class Program
{

    public static async Task Main()
    {
        var context = new DbDataMangers();
        
        
        //TestGetBooks(BookOrderCriteria.ByAuthor);
        //TestGetBooksByTitle(BookOrderCriteria.None);
        //TestGetBooksByAuthor(BookOrderCriteria.None);
        //TestGetBooksByIsbn(BookOrderCriteria.None);
        //TestCreateBook();
        //TestUpdateBook();
        //TestDeleteBook();
        
        // Test GetBookById method
        void TestGetBooks(BookOrderCriteria orderCriteria)
        {
            var books = context.GetBooks(0, 10, orderCriteria);
            foreach (var book in books.Result) { Console.WriteLine(book); }
        }
        
        // Test GetBooksByTitle method
        void TestGetBooksByTitle(BookOrderCriteria orderCriteria)
        {
            var books = context.GetBooksByTitle("Le", 0, 10, orderCriteria);
            foreach (var book in books.Result) { Console.WriteLine(book); }
        }
        
        // Test GetBooksByAuthor method
        void TestGetBooksByAuthor(BookOrderCriteria orderCriteria)
        {
            var books = context.GetBooksByAuthor("J.R.R. Tolkien", 0, 10, orderCriteria);
            foreach (var book in books.Result) { Console.WriteLine(book); }
        }
        
        // Test GetBooksByIsbn method
        void TestGetBooksByIsbn(BookOrderCriteria orderCriteria)
        {
            var books = context.GetBooksByIsbn("123456789", 0, 10, orderCriteria);
            foreach (var book in books.Result) { Console.WriteLine(book); }
        }
    
        // Test CreateBook method
        void TestCreateBook()
        {
            var book = context.CreateBook("La rivière à l'envers", "Jean-Claude Mourlevat", "978-2-07-061236-2");
            if (book.Result != null) { Console.WriteLine("Book Created Successfully"); }else { Console.WriteLine("Book Not Created"); }
            TestGetBooks(BookOrderCriteria.None);
        }
        
        // Test UpdateBook method
        void TestUpdateBook()
        {
            var book = context.UpdateBook(1, "La rivière à l'endroit", "Jean-Claude Mourlevat", "978-2-07-061236-2");
            if (book.Result != null) { Console.WriteLine("Book Updated Successfully"); }else { Console.WriteLine("Book Not Updated"); }
            TestGetBooks(BookOrderCriteria.None);
        }
        
        // Test DeleteBook method
        void TestDeleteBook()
        {
            var book = context.DeleteBook(1);
            if (book.Result) { Console.WriteLine("Book Deleted Successfully"); }else { Console.WriteLine("Book Not Deleted"); }
            TestGetBooks(BookOrderCriteria.None);
        }
        
        
        
        
        
    }
}