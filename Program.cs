using System;

enum Genre
{
    Fiction,
    NonFiction,
    Science
}

class Book
{
    private string password = "secret";

    internal int copiesInStock = 5;

    public string Title;

    public Genre genre { get; set; }
}

class Program
{
    static void Main()
    {
        Book book = new Book();

        // Console.WriteLine(book.password);

        Console.WriteLine(book.copiesInStock);

        book.Title = "CSharp";
        Console.WriteLine(book.Title);

        book.genre = Genre.Science;
        Console.WriteLine(book.genre);

        Console.WriteLine((int)Genre.Fiction);
        Console.WriteLine((int)Genre.NonFiction);
        Console.WriteLine((int)Genre.Science);

        int genreNumber = 1;
        Genre convertedGenre = (Genre)genreNumber;
        Console.WriteLine(convertedGenre);

        Genre genre = Genre.Fiction;
        string genreText = genre.ToString();
        Console.WriteLine(genreText);

        string validGenre = "Science";
        Genre parsedGenre = (Genre)Enum.Parse(typeof(Genre), validGenre);
        Console.WriteLine(parsedGenre);

        string unknownGenre = "Mystery";
        Genre result;

        if (Enum.TryParse(unknownGenre, out result))
        {
            Console.WriteLine(result);
        }
        else
        {
            Console.WriteLine("Unknown genre");
        }
    }
}
