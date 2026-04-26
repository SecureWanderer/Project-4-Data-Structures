namespace Project_4_Data_Structures;

internal class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("Attempting to load book.csv");
        Library library = new("csv/books.csv");
        Console.WriteLine("In order traversal of all trees. Press any key to continue...");
        Console.ReadKey();
        library.PrintTrees();
        Console.Clear();
        
        Console.WriteLine("Balance Check");
        library.IsBalancedTitle();
        library.IsBalancedAuthor();
        library.IsBalancedPublisher();
        Console.WriteLine("Press any key to continue...");
        Console.ReadKey();
        Console.Clear();
        
        Console.WriteLine("Adding Books");
        Book newBook1 = new("Grimm's Fairy Tales", "Grimm, Jacob", 208, "Dover Publications");
        Book newBook2 = new("The Maze Runner", "Dashner, James", 375, "Delacorte Press");
        
        library.AddBook(newBook1);
        library.AddBook(newBook2);
        
        library.SearchAll(newBook1);
        library.SearchAll(newBook2);
        Console.WriteLine("Attempting to add duplicate book (Invalid operation).");
        library.AddBook(newBook1);
        library.SearchAll(newBook2);
        
        Console.WriteLine("Balance Check");
        library.IsBalancedTitle();
        library.IsBalancedAuthor();
        library.IsBalancedPublisher();
        Console.WriteLine("Press any key to continue...");
        Console.ReadKey();
        Console.Clear();
        
        Console.WriteLine("Deleting Books");
        library.RemoveBook(newBook1);
        library.RemoveBook(newBook2);
        Console.WriteLine("Checking for existence of the deleted books");
        library.SearchAll(newBook1);
        library.SearchAll(newBook2);
        Console.WriteLine("Invalid Deletions");
        library.RemoveBook(newBook1);
        library.RemoveBook(newBook2);
        Console.WriteLine("Balance Check");
        library.IsBalancedTitle();
        library.IsBalancedAuthor();
        library.IsBalancedPublisher();
        Console.WriteLine("Press any key to continue...");
        Console.ReadKey();
        Console.Clear();
        
        Console.WriteLine("Final in order traversal of all trees. Press any key to continue...");
        Console.ReadKey();
        library.PrintTrees();
        Console.Clear();
        
        Console.WriteLine("Balance Check");
        library.IsBalancedTitle();
        library.IsBalancedAuthor();
        library.IsBalancedPublisher();
        Console.WriteLine("Press any key to continue...");
        Console.ReadKey();
        Console.Clear();
    }
}