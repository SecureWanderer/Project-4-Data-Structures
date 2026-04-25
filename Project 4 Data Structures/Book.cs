namespace Project_4_Data_Structures;

internal class Book
{
    internal string Title { get; set; }
    internal string Author { get; set; }
    internal int Pages { get; set; }
    internal string Publisher { get; set; }

    internal void Print()
    {
        Console.WriteLine($"{Title} By {Author}. Published By {Publisher}. {Pages} Pages");
    }
    
    /// <summary>
    /// Creates a new Book object with a title, author, pages, and publisher.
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
}