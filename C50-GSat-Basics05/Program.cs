using C50_GSat_Basics05;
using System.Drawing;

class Program
{
    static void Main(string[] args)
    {
        #region Question1
        //Add a private string password = "secret"; field to a Book class. Try to print it from Mai
        //(outside the class). What happens, and why?

        // will get error because private means that the field only accessed inside the same class
        //Book book = new Book();

        //Console.WriteLine(book.password);
        #endregion

        #region Question2
        //Add an internal int copiesInStock = 5; field to Book.Print it from Main.Does it compile? Why?

        // yes will compile Because internal means the field be accessed from anywhere within the same solution or project

        //Book book = new Book();

        //Console.WriteLine(book.copiesInStock);
        #endregion

        #region Question3
        // Add a public string Title; field to Book.Set it and print it from Main.

        //Book book = new Book();

        //book.Title = "Clean Code";

        //Console.WriteLine(book.Title);
        #endregion

        #region Question4
        //Declare an enum Genre { Fiction, NonFiction, Science }. Add a Genre property to Book,
        //assign it Genre.Science, and print it.
        //Book book = new Book();

        //book.BookGenre = Genre.Science;

        //Console.WriteLine(book.BookGenre);

        #endregion


        #region Question5
        // Using the Genre enum above, print the underlying int value of
        //Genre.Fiction, Genre.NonFiction, and Genre.Science by casting each to int

        //Console.WriteLine((int)Genre.Fiction);
        //Console.WriteLine((int)Genre.NonFiction);
        //Console.WriteLine((int)Genre.Science);

        #endregion


        #region Question6
        //Given int genreNumber = 1;, cast it into a Genre value and print the result.


        //int genreNumber = 1;

        //Genre genre = (Genre)genreNumber;

        //Console.WriteLine(genre);

        #endregion

        #region Question7
        //Given Genre genre = Genre.Fiction;, convert it into a string using ToString() and print it..


        //Genre genre = Genre.Fiction;

        //string genreName = genre.ToString();

        //Console.WriteLine(genreName);

        #endregion

        #region Question8
        //Given string genreText = "Science";, convert it into a Genre value using Enum.Parse() and
        //print the result.

        //string genreText = "Science";

        //Genre genre = (Genre)Enum.Parse(typeof(Genre), genreText);

        //Console.WriteLine(genre);

        #endregion

        #region Question9
        //Given string genreText = "Mystery"; (not a valid Genre value), use Enum.TryParse() to
        //attempt the conversion. Print "Unknown genre" if it fails.

        string genreText = "Mystery";

        if (Enum.TryParse(genreText, out Genre genre) &&
            Enum.IsDefined(typeof(Genre), genre))
        {
            Console.WriteLine(genre);
        }
        else
        {
            Console.WriteLine("Unknown genre");
        }
        #endregion

    }



}