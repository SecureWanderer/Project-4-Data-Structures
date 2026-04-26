namespace Project_4_Data_Structures;

internal class Node
{
    internal Book Book;
    internal int Height;
    internal Node? Left;
    internal Node? Right;

    /// <summary>
    /// Creates a Node with default height of 1.
    /// </summary>
    /// <param name="book"></param>
    internal Node(Book book)
    {
        Book = book;
        Height = 1;
        Left = null;
        Right = null;
    }
}