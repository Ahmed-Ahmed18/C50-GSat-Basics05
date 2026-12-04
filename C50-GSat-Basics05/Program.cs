using C50_GSat_Basics05;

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

        Book book = new Book();

        Console.WriteLine(book.copiesInStock);
        #endregion
    }

}
