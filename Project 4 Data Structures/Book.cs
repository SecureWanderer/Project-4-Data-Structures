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

    internal void Print()
    {
        Console.WriteLine($"{Title} By {Author}. Published By {Publisher}. {Pages} Pages");
    }
}

// Was pointed in the right direction by Claude: https://claude.ai/share/f12d8adc-639f-4b7a-a7bc-c714fa6d6bb9
internal class TitleComparer : IComparer<Book>
{
    public int Compare(Book? x, Book? y)
    {
        return string.Compare(x?.Title, y?.Title, StringComparison.CurrentCultureIgnoreCase);
    }
}

internal class AuthorComparer : IComparer<Book>
{
    public int Compare(Book? x, Book? y)
    {
        var authorCompare = string.Compare(x?.Author, y?.Author, StringComparison.CurrentCultureIgnoreCase);
        if (authorCompare != 0) return authorCompare;
        // Handles situation where author appears multiple times. Falls back to title comparision.
        return string.Compare(x?.Title, y?.Title, StringComparison.CurrentCultureIgnoreCase);
    }
}

internal class PublisherComparer : IComparer<Book>
{
    public int Compare(Book? x, Book? y)
    {
        var publisherCompare = string.Compare(x?.Publisher, y?.Publisher, StringComparison.CurrentCultureIgnoreCase);
        if (publisherCompare != 0) return publisherCompare;
        // Handles situation where publisher appears multiple times. Falls back to title comparision.
        return string.Compare(x?.Title, y?.Title, StringComparison.CurrentCultureIgnoreCase);
    }
}