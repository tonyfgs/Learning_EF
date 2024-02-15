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
        
            //Tests Book methods
        //await TestGetBooks(BookOrderCriteria.ByAuthor);
        //await TestGetBooksByTitle(BookOrderCriteria.None);
        //await TestGetBooksByAuthor(BookOrderCriteria.None);
        //await TestGetBooksByIsbn(BookOrderCriteria.None);
        //await TestCreateBook();
        //await TestUpdateBook();
        //await TestDeleteBook();
        
            //Tests Person methods
        //await TestGetPersons(PersonOrderCriteria.None);
        //await TestGetPersonsByName(PersonOrderCriteria.None);
        //await TestGetPersonById();
        //await TestCreatePerson();
        //await TestUpdatePerson();
        //await TestDeletePerson();
        //await TestBorrowBook();
        await TestReturnBook();
        //await TestGetBooksBorrowedBy(4);        
        
        // Testing book methods
        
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
            Console.WriteLine(book != null ? "Book Created Successfully" : "Book Not Created");
            await TestGetBooks(BookOrderCriteria.None);
        }
        
        // Test UpdateBook method on book id 7 on title becomes "La rivière à l'endroit"
        async Task TestUpdateBook()
        {
            var book = await context.UpdateBook(7, "La rivière à l'endroit", "Jean-Claude Mourlevat", "978-2-07-061236-2");
            Console.WriteLine(book != null ? "Book Updated Successfully" : "Book Not Updated");
            await TestGetBooks(BookOrderCriteria.None);
        }
        
        // Test DeleteBook method on book id 6
        async Task TestDeleteBook()
        {
            var book = await context.DeleteBook(1);
            Console.WriteLine(book.Equals(true) ? "Book Deleted Successfully" : "Book Not Deleted");
            await TestGetBooks(BookOrderCriteria.None);
        }
        
        // Testing person methods
        
        // Test GetPersons method
        async Task TestGetPersons(PersonOrderCriteria orderCriteria)
        {
            var persons = await context.GetPersons(0, 10, orderCriteria);
            foreach (var person in persons) { Console.WriteLine(person); }
        }
        
        // Test GetPersonsByName method on name who contains "Antoine
        async Task TestGetPersonsByName(PersonOrderCriteria orderCriteria)
        {
            var persons = await context.GetPersonsByName("Antoine", 0, 10, orderCriteria);
            foreach (var person in persons) { Console.WriteLine(person); }
        }
        
        //Test GetByPersonId method on person id 1
        async Task TestGetPersonById()
        {
            var person = await context.GetPersonById(1);
            Console.WriteLine(person);
        }
        
        // Test CreatePerson method
        async Task TestCreatePerson()
        {
            var person = await context.CreatePerson("Marie", "Curie");
            Console.WriteLine(person != null ? "Person Created Successfully" : "Person Not Created");
            await TestGetPersons(PersonOrderCriteria.None);
        }
        
        
        // Test UpdatePerson method on person id 6 on name becomes "Pierre Curie"
        async Task TestUpdatePerson()
        {
            var person = await context.UpdatePerson(1, new Person(1, "Pierre", "Curie", new List<Book>()));
            Console.WriteLine(person != null ? "Person Updated Successfully" : "Person Not Updated");
            await TestGetPersons(PersonOrderCriteria.None);
        }
        
        // Test DeletePerson method on person id 7
        async Task TestDeletePerson()
        {
            var result = await context.DeletePerson(4);
            Console.WriteLine(result.Equals(true) ? "Person Deleted Successfully" : "Person Not Deleted");
            await TestGetPersons(PersonOrderCriteria.None);
        }
        
        
        
        // Test BorrowBook method on book id 1 and person id 1
        async Task TestBorrowBook()
        {
            var book = await context.GetBookById(2);
            var person = await context.GetPersonById(2);
            var result = await context.BorrowBook(book, person);
            Console.WriteLine(result.Equals(true) ? "Book Borrowed Successfully" : "Book Not Borrowed");
            await TestGetBooksBorrowedBy(person.Id);
        }
        
        
        // Test ReturnBook method on book id 1 and person id 1
        async Task TestReturnBook()
        {
            var book = await context.GetBookById(2);
            var person = await context.GetPersonById(2);
            var result = await context.ReturnBook(book, person);
            Console.WriteLine(result.Equals(true) ? "Book Returned Successfully" : "Book Not Returned");
            await TestGetBooksBorrowedBy(person.Id);
        }
        
        // Test GetBooksBorrowedBy method on person id 4 by default
        async Task TestGetBooksBorrowedBy(long id = 4)
        {
            var person = await context.GetPersonById(id);
            var books = await context.GetBooksBorrowedBy(person, 0, 10, BookOrderCriteria.None);
            if (!books.Count().Equals(0))
            {
                Console.WriteLine(person.FirstName + " " + person.LastName +" Possede :");
                foreach (var book in books) { Console.WriteLine(book); }
            }
            else
            {
                Console.WriteLine(person.FirstName + " " + person.LastName +" Ne possede pas de livre ");
            }
        }
        
        
        
    }
}