using System.Text;

namespace LibraryNBook;

public class LoanRegistry
{
    //Lager en privat readonly liste av typen Book, som heter _books, fra new List<Book>
    private readonly List<Book> _books = new List<Book>();
    //Forenkling av syntax, så man slipper å skrive_books.Count hele tiden. Er en metode, ikke en property
    //Viser hvor mange bøker, som finnes i lista, som et tall.
    public int Count => _books.Count;

    //Method for å legge til bøker inn i lista vi lagde litt lenger opp
    public void AddBook(Book book)
    {
        _books.Add(book);
        Console.WriteLine($"{book.AsText} has been added to the library.");
    }

    //Method for å gi en kopi av lista, som en array, for å beskytte lista mot tukling
    public Book[] GetBooks()
    {
        return _books.ToArray();
    }

    //Bruk av AsText på hvert book objekt, som finnes inne i _books (igjennom GetBooks()), slik at man kan lese tittel og forfatter som en string (som kan brukes i feks konsollen)
    public string GetBooksAsText()
    {
        StringBuilder result = new StringBuilder();

        foreach (Book book in GetBooks())
        {
            result.AppendLine(book.AsText);
        }

        Console.WriteLine("These books exist and have the following status:");
        Console.WriteLine();
        return result.ToString();
    }

    //Sjekk om boka man ønsker å låne finnes i lista, så spesifiser hvilken book det er i lista fra tallet, så be det objektet kjøre Lend() methoden sin
    public bool Lend(int number)
    {
        if (number < 1 || number > _books.Count)
        {
            return false;
        }

        Book book = _books[number - 1];

        return book.Lend();
    }

    //Samme som lend, men for å levere boka tilbake
    public bool ReturnBook(int number)
    {
        if (number < 1 || number > _books.Count)
        {
            return false;
        }

        Book book = _books[number - 1];

        return book.BookReturn();
    }

    //Fjerning av book fra registeret
    public bool RemoveBook(int number)
    {
        if (number < 1 || number > _books.Count)
        {
            return false;
        }

        Book book = _books[number - 1];

        if (book.IsLoaned)
        {
            Console.WriteLine("Books that are loaned out currently, cannot be deleted from the registry.");
            return false;
        }

        _books.Remove(book);
        Console.WriteLine($"{book.GetTitle} by {book.GetAuthor} has been removed from the registry.");
        return true;
    }
}