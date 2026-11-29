
using Project_4_Data_Structures;

namespace Project4.Tests;

public class AVLTreeTests
{
    [Fact]
    public void Insert_NewBook_ReturnsTrue()
    {
        var tree = new AVLTree(new TitleComparer());

        Assert.True(tree.Insert(new Book("A", "Author", 100, "Publisher")));
    }

    [Fact]
    public void Insert_DuplicateBook_ReturnsFalse()
    {
        var tree = new AVLTree(new TitleComparer());
        var book = new Book("A", "Author", 100, "Publisher");

        tree.Insert(book);
        Assert.False(tree.Insert(book));
    }

    [Fact]
    public void Search_InsertedBook_IsFound()
    {
        var tree = new AVLTree(new TitleComparer());
        var book = new Book("A", "Author", 100, "Publisher");

        tree.Insert(book);
        Assert.NotNull(tree.Search(book));
    }

    [Fact]
    public void Delete_ExistingBook_IsNoLongerFound()
    {
        var tree = new AVLTree(new TitleComparer());
        var book = new Book("A", "Author", 100, "Publisher");
        
        tree.Insert(book);
        Assert.True(tree.Delete(book));
        Assert.Null(tree.Search(book));
    }

    [Fact]
    public void Insert_SortedBooks_TreeStaysBalanced()
    {
        var tree = new AVLTree(new TitleComparer());
        var bookA = new Book("A", "Author", 100, "Publisher");
        var bookB = new Book("B", "Author", 100, "Publisher");
        var bookC = new Book("C", "Author", 100, "Publisher");
        var bookD = new Book("D", "Author", 100, "Publisher");
        var bookE = new Book("E", "Author", 100, "Publisher");
        var bookF = new Book("F", "Author", 100, "Publisher");
        var bookG = new Book("G", "Author", 100, "Publisher");

        tree.Insert(bookA);
        tree.Insert(bookB);
        tree.Insert(bookC);
        tree.Insert(bookD);
        tree.Insert(bookE);
        tree.Insert(bookF);
        tree.Insert(bookG);

        Assert.True(tree.IsBalanced());
        Assert.Equal(bookD, tree.Root!.Book);
    }
}
