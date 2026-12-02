namespace LibraryNBook
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Create the Library
            LoanRegistry Registry = new LoanRegistry();

            //Declare how many books exist in the library
            Console.WriteLine($"There are {Registry.Count} books in the library.");
            Console.WriteLine();

            //Create some books as instances of the book class
            Book newBook1 = new Book("Bakeskolen", "Wenche Andersen");
            Book newBook2 = new Book("Norges Historie Med Verden som Speil", "Terje Tvedt");
            Book newBook3 = new Book("Dragsug", "Vetle Lid Larssen");
            Book newBook4 = new Book("Ukraina - En Vinterreise", "Erika Fatland");
            Book newBook5 = new Book("Grunnboka", "Eyvind Hellstrøm");

            //Add the books to the Library
            Registry.AddBook(newBook1);
            Registry.AddBook(newBook2);
            Registry.AddBook(newBook3);
            Registry.AddBook(newBook4);
            Registry.AddBook(newBook5);

            //Declare how many books exist in the library
            Console.WriteLine();
            Console.WriteLine($"There are {Registry.Count} books in the library.");

            //Presentation through cw
            Console.WriteLine(Registry.GetBooksAsText());

            //Loaning the Dragsug
            Registry.Lend(3);
            Console.WriteLine();

            //Checking the Library again for the status:
            Console.WriteLine(Registry.GetBooksAsText());

            //Trying to loan the book again
            Registry.Lend(3);

            //Trying to remove a loaned book from the registry
            Registry.RemoveBook(3);

            //Returning the book
            Registry.ReturnBook(3);

            //Checking the Library again for the status:
            Console.WriteLine(Registry.GetBooksAsText());

            //Removing the book from the library, now that it has been returned
            Registry.RemoveBook(3);

            //Checking the Library again for the status:
            Console.WriteLine(Registry.GetBooksAsText());
        }
    }
}
