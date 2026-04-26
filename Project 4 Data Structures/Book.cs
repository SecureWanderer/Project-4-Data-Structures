namespace Project_4_Data_Structures;

internal class Book
{
    /// <summary>
    ///     Creates a new Book object with a title, author, pages, and publisher.
    /// </summary>
    /// <param name="title">A string representation of the book's title.</param>
    /// <param name="author">A string representation of the book's author</param>
    /// <param name="pages">The total number of pages in the book represented with an int.</param>
    /// <param name="publisher">A string representation of the book's publisher</param>
    internal Book(string title, string author, int pages, string publisher)
    {
        Title = title;
        Author = author;
        Pages = pages;
        Publisher = publisher;
    }

    internal string Title { get; set; }
    internal string Author { get; set; }
    internal int Pages { get; set; }
    internal string Publisher { get; set; }

    /// <summary>
    /// Prints the Book's information out. Handles missing information.
    /// </summary>
    internal void Print()
    {
        Console.Write(Title);
        if (!string.IsNullOrWhiteSpace(Author))
        {
            Console.Write($" By {Author}");
        }
        if (!string.IsNullOrWhiteSpace(Publisher))
        {
            Console.Write($". Published By {Publisher}");
        }
        if (Pages != null)
        {
            Console.WriteLine($". {Pages} Pages");
        }
    }
}

// Was pointed in the right direction by Claude: https://claude.ai/share/f12d8adc-639f-4b7a-a7bc-c714fa6d6bb9
internal class TitleComparer : IComparer<Book>
{
    /// <summary>
    /// Compares two Book objects by Title, then Author, and finally by Publisher.
    /// </summary>
    /// <param name="x"></param>
    /// <param name="y"></param>
    /// <returns></returns>
    public int Compare(Book? x, Book? y)
    {
        var titleCompare = string.Compare(x?.Title, y?.Title, StringComparison.CurrentCultureIgnoreCase);
        if (titleCompare != 0) return titleCompare;
        // Handles situation where title appears multiple times.
        var authorCompare = string.Compare(x?.Author, y?.Author, StringComparison.CurrentCultureIgnoreCase);
        if (authorCompare != 0) return authorCompare;
        return string.Compare(x?.Publisher, y?.Publisher, StringComparison.CurrentCultureIgnoreCase);
    }
}

internal class AuthorComparer : IComparer<Book>
{
    /// <summary>
    /// Compares two Book objects by Author, then Title, and finally by Publisher.
    /// </summary>
    /// <param name="x"></param>
    /// <param name="y"></param>
    /// <returns></returns>
    public int Compare(Book? x, Book? y)
    {
        var authorCompare = string.Compare(x?.Author, y?.Author, StringComparison.CurrentCultureIgnoreCase);
        if (authorCompare != 0) return authorCompare;
        // Handles situation where author appears multiple times.
        var titleCompare = string.Compare(x?.Title, y?.Title, StringComparison.CurrentCultureIgnoreCase);
        if (titleCompare != 0) return titleCompare;
        return string.Compare(x?.Publisher, y?.Publisher, StringComparison.CurrentCultureIgnoreCase);
    }
}

internal class PublisherComparer : IComparer<Book>
{
    /// <summary>
    /// Compares two Book objects by  Publisher, then Title, and finally by Author.
    /// </summary>
    /// <param name="x"></param>
    /// <param name="y"></param>
    /// <returns></returns>
    public int Compare(Book? x, Book? y)
    {
        var publisherCompare = string.Compare(x?.Publisher, y?.Publisher, StringComparison.CurrentCultureIgnoreCase);
        if (publisherCompare != 0) return publisherCompare;
        // Handles situation where publisher appears multiple times.
        var titleCompare = string.Compare(x?.Title, y?.Title, StringComparison.CurrentCultureIgnoreCase);
        if (titleCompare != 0) return titleCompare;
        return string.Compare(x?.Author, y?.Author, StringComparison.CurrentCultureIgnoreCase);
    }
}