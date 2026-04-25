namespace Project_4_Data_Structures;


internal class Node
{
    internal Book Book;
    internal int Height;
    internal Node? Left;
    internal Node? Right;

    internal Node(Book book, Node? parent = null)
    {
        Book = book;
        Height = 1;
        Left = null;
        Right = null;
    }
    
}