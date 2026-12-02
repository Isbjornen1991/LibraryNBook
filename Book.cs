namespace LibraryNBook;

public class Book
{
    private string Title { get; }
    private string Author { get; }
    public bool IsLoaned { get; private set; }

    //Constructor, slik at man sikrer at en bok bli opprettet på riktig måte når man lager et instance
    public Book(string title, string author)
    {
        Title = title;
        Author = author;
        IsLoaned = false;
    }

    //Methods som finnes i hver instance og kan kjøres av de

    //Denne endrer statusen for om boka er utlånt eller ikke
    public bool Lend()
    {
        if (IsLoaned)
        {
            Console.WriteLine("The book has already been loaned!");
            return false;
        }

        Console.WriteLine($"The book {Title} has been successfully loaned.");
        IsLoaned = true;
        return true;
    }

    //Denne endrer statusen for om boka er utlånt eller ikke
    public bool BookReturn()
    {
        if (!IsLoaned)
        {
            Console.WriteLine("This book is currently not loaned out.");
            return false;
        }
        Console.WriteLine($"The book {Title} has been successfully returned.");
        IsLoaned = false;
        return true;
    }

    //Denne konverterer string variablene som boka har, over til mer lesbar tekst
    public string AsText =>
        IsLoaned
            ? $"{Title} av {Author} – utlånt"
            : $"{Title} av {Author} – ledig";

    public string GetAuthor => $"{Author}";


    public string GetTitle => $"{Title}";

    ////Alt approach
    //public string SayTitle()
    //{
    //    return Title;
    //}


}