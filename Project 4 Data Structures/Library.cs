namespace Project_4_Data_Structures;

internal class Library
{
    private AVLTree booksTitleSorted;
    private AVLTree booksAuthorSorted;
    private AVLTree booksPublisherSorted;
    
    /// <summary>
    /// Initializes the Library by loading books from a csv file and then inserting them into three different AVL trees
    /// for each type of sorting.
    /// </summary>
    /// <param name="filePath">Path to the csv file containing the book data.</param>
    /// <exception cref="InvalidOperationException">Throws when parsing fails or duplicate books are detecting during insertion.</exception>
    internal Library(string filePath)
    {
        List<Book>? books = FileParser.ParseBook(filePath);
        if (books == null)
        {
            throw new InvalidOperationException("Books returned null.");
        }
        
        booksTitleSorted = new AVLTree(new TitleComparer());
        booksAuthorSorted = new AVLTree(new AuthorComparer());
        booksPublisherSorted = new AVLTree(new PublisherComparer());
        
        foreach (Book book in books)
        {
            if (!booksTitleSorted.Insert(book))
            {
                throw new InvalidOperationException(
                    $"A duplicated book called {book.Title} was found in one of the trees");
            }

            if (!booksAuthorSorted.Insert(book))
            {
                throw new InvalidOperationException(
                    $"A duplicated book called {book.Title} was found in one of the trees");
            }

            if (!booksPublisherSorted.Insert(book))
            {
                throw new InvalidOperationException(
                    $"A duplicated book called {book.Title} was found in one of the trees");
            }
        }
    }
    
    /// <summary>
    /// Adds a book to all AVL Trees in library.
    /// Will throw a console warning if failure occurs and rollback automatically.
    /// </summary>
    /// <param name="book">The book to add.</param>
    internal void AddBook(Book book)
    {
        if (!booksTitleSorted.Insert(book))
        {
            Console.WriteLine($"Error: Duplicated book \"{book.Title}\" in Title Sorted Tree. Rolling back operation.");
            return;
        }

        if (!booksAuthorSorted.Insert(book))
        {
            Console.WriteLine($"Error: Duplicated book \"{book.Title}\" in Author Sorted Tree. Rolling back operation.");
            booksTitleSorted.Delete(book);
            return;
        }

        if (!booksPublisherSorted.Insert(book))
        {
            Console.WriteLine($"Error: Duplicated book \"{book.Title}\" in Publisher Sorted Tree. Rolling back operation.");
            booksTitleSorted.Delete(book);
            booksAuthorSorted.Delete(book);
        }
    }

    /// <summary>
    /// Removes a book from all AVL Trees in library.
    /// Will throw a console warning if failure occurs and rollback automatically.
    /// </summary>
    /// <param name="book">The book to remove.</param>
    internal void RemoveBook(Book book)
    {
        if (!booksTitleSorted.Delete(book))
        {
            Console.WriteLine($"Deletion of book \"{book.Title}\" in Title Sorted Tree failed.");
            return;
        }
        if (!booksAuthorSorted.Delete(book))
        {
            Console.WriteLine($"Deletion of book \"{book.Title}\" in Author Sorted Tree failed.");
            booksTitleSorted.Insert(book);
            return;
        }
        if (!booksPublisherSorted.Delete(book))
        {
            Console.WriteLine($"Deletion of book \"{book.Title}\" in Publisher Sorted Tree failed.");
            booksTitleSorted.Insert(book);
            booksAuthorSorted.Insert(book);
        }
    }
    
    /// <summary>
    /// Prints all three trees.
    /// </summary>
    internal void PrintTrees()
    {
        //Added the three \n's to handle situations where Clear just does not work...
        PrintTitleTree();
        Console.WriteLine("Press any key to continue...");
        Console.ReadKey();
        Console.WriteLine("\n \n \n \n \n");
        Console.Clear();
		// I think this fixes my Console.Clear() issue: https://stackoverflow.com/questions/75471607/console-clear-doesnt-clean-up-the-whole-console
		Console.WriteLine("\x1b[3J");
		PrintAuthorTree();
        Console.WriteLine("Press any key to continue...");
        Console.ReadKey();
        Console.WriteLine("\n \n \n \n \n");
        Console.Clear();
		Console.WriteLine("\x1b[3J");
		PrintPublisherTree();
        Console.WriteLine("Press any key to continue...");
        Console.ReadKey();
        Console.WriteLine("\n \n \n \n \n");
    }

    /// <summary>
    /// Prints Title Tree
    /// </summary>
    internal void PrintTitleTree()
    {
        booksTitleSorted.InOrderPrint();
        Console.WriteLine("Above is sorted by Title (In order traversal).");
    }
    
    /// <summary>
    /// Prints Author Tree
    /// </summary>
    internal void PrintAuthorTree()
    {
        booksAuthorSorted.InOrderPrint();
        Console.WriteLine("Above is sorted by Author (In order traversal).");
    }
    
    /// <summary>
    /// Prints Publisher Tree
    /// </summary>
     internal void PrintPublisherTree()
    {
        booksPublisherSorted.InOrderPrint();
        Console.WriteLine("Above is sorted by Publisher (In order traversal).");
    }

    /// <summary>
    /// Prints a message determining if Title Tree is balanced.
    /// </summary>
    internal void IsBalancedTitle()
    {
        Console.WriteLine($"Title Sorted Books Balanced: {booksTitleSorted.IsBalanced()}");
    }

    /// <summary>
    /// Prints a message determining if Author Tree is balanced.
    /// </summary>
    internal void IsBalancedAuthor()
    {
        Console.WriteLine($"Author Sorted Books Balanced: {booksAuthorSorted.IsBalanced()}");
    }

    /// <summary>
    /// Prints a message determining if Publisher Tree is balanced.
    /// </summary>
    internal void IsBalancedPublisher()
    {
        Console.WriteLine($"Publisher Sorted Books Balanced: {booksPublisherSorted.IsBalanced()}");
    }

    /// <summary>
    /// Searches for a book in all AVL trees and reports which trees
    /// </summary>
    /// <param name="book"></param>
    internal void SearchAll(Book book)
    {
        
        if (booksTitleSorted.Search(book) == null)
        {
            Console.WriteLine($"{book.Title} was not found in the Title Sorted Tree.");
        }
        if (booksAuthorSorted.Search(book) == null)
        {
            Console.WriteLine($"{book.Title} was not found in the Author Sorted Tree.");
        }
        if (booksPublisherSorted.Search(book) == null)
        {
            Console.WriteLine($"{book.Title} was not found in the Publisher Sorted Tree.");
        }
        
        if (booksTitleSorted.Search(book) != null && booksAuthorSorted.Search(book) != null && booksPublisherSorted.Search(book) != null)
        {
            Console.WriteLine($"All of the trees have the book {book.Title}.");
        }
    }
}

