using C50_GSat_Basics05;

class Program
{
    static void Main(string[] args)
    {
        #region Question1
        //Add a private string password = "secret"; field to a Book class. Try to print it from Mai
        //(outside the class). What happens, and why?

        // will get error because private means that the field only accessed inside the same class
        Book book = new Book();

        Console.WriteLine(book.password);
        #endregion
    }
}