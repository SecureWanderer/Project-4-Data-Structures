/*
 * Utilizes the following articles/chats for help.
 * https://www.geeksforgeeks.org/dsa/insertion-in-an-avl-tree/
 * https://www.geeksforgeeks.org/dsa/deletion-in-an-avl-tree/
 * https://claude.ai/share/f12d8adc-639f-4b7a-a7bc-c714fa6d6bb9
 */

namespace Project_4_Data_Structures;

internal class AVLTree
{
    // Good alternative for const if you need to set it after compile.
    private readonly IComparer<Book> _comparer;
    internal Node? Root { get; private set; }

    internal AVLTree(IComparer<Book> comparer)
    {
        _comparer = comparer;
    }
    
    /// <summary>
    ///     Returns the height of a node. Better than using Node.Height because this will return a 0 when a node is null.
    /// </summary>
    /// <param name="node">Node object</param>
    /// <returns>The height of the node in question.</returns>
    internal int GetHeight(Node? node)
    {
        if (node == null) return 0;

        return node.Height;
    }

    internal int GetBalance(Node? node)
    {
        if (node == null) return 0;
        // Checks the balance between both subtrees and returns.
        return GetHeight(node.Left) - GetHeight(node.Right);
    }

    /// <summary>
    ///     Handles updating the height of a node.
    /// </summary>
    /// <param name="node">Node object that is being updated.</param>
    internal void UpdateHeight(Node node)
    {
        node.Height = 1 + Math.Max(GetHeight(node.Left), GetHeight(node.Right));
    }

    internal Node RightRotate(Node oldRoot)
    {
        var newRoot = oldRoot.Left!;
        var disconnectedSubTree = newRoot.Right;

        // Rotation
        newRoot.Right = oldRoot;
        oldRoot.Left = disconnectedSubTree;

        // Height Updates
        UpdateHeight(oldRoot);
        UpdateHeight(newRoot);

        return newRoot;
    }

    internal Node LeftRotate(Node oldRoot)
    {
        var newRoot = oldRoot.Right!;
        var disconnectedSubTree = newRoot.Left;

        // Rotation
        newRoot.Left = oldRoot;
        oldRoot.Right = disconnectedSubTree;

        // Height Updates
        UpdateHeight(oldRoot);
        UpdateHeight(newRoot);

        return newRoot;
    }
    
    /// <summary>
    /// Inserts a Book object into the tree.
    /// </summary>
    /// <param name="book">The Book object to be inserted.</param>
    /// <returns>True of successful, otherwise returns false</returns>
    internal bool Insert(Book book)
    {
        // I am aware that this is bad because it doubles the complexity but because I know it is bad makes it not bad. :)
        if (Search(book) != null)
        {
            return false;
        }
        Root = InsertLogic(Root, book);
        return true;
    }

    /// <summary>
    /// Recursive method that handles insertion logic. Handles all needed logic such as walking down and rebalancing. Duplicate books will not be added.
    /// </summary>
    /// <param name="node">The Node object being evaluated.</param>
    /// <param name="book">The Book object being inserted.</param>
    /// <returns>Root of the subtree after insertion and rebalancing. Will be a Node object.</returns>
    private Node InsertLogic(Node? node, Book book)
    {
        
        // Logic for when the tree is empty.
        if (node == null)
        {
            return new Node(book);
        }
        
        /*
         * Had to learn how to use IComparer.
         * https://learn.microsoft.com/en-us/troubleshoot/developer/visualstudio/csharp/language-compilers/use-icomparable-icomparer
         * Seems like it will return a negative value for less than, positive for greater than, and a 0 for equal to.
         */
        // If book is less than the other book in the current node go left
        int compare = _comparer.Compare(book, node.Book);
        // If book is less than the other book in the current node go left
        if (compare < 0)
        {
            node.Left = InsertLogic(node.Left, book);
        }
        // If book is greater than the other book in the current node go right
        else if (compare > 0)
        {
            node.Right = InsertLogic(node.Right, book);
        }
        // Handles case of duplicate books
        else
        {
            return node;
        }
        
        UpdateHeight(node);

        int balance = GetBalance(node);
        
        // Left-Left Rotation Scenario
        if (balance > 1 && _comparer.Compare(book, node.Left!.Book) < 0)
        {
            return RightRotate(node);
        }
        // Right-Right Rotation Scenario
        if (balance < -1 && _comparer.Compare(book, node.Right!.Book) > 0)
        {
            return LeftRotate(node);
        }
        
        // Left-Right Rotation Scenario
        if (balance > 1 && _comparer.Compare(book, node.Left!.Book) > 0)
        {
            node.Left = LeftRotate(node.Left);
            return RightRotate(node);
        }
        
        // Right-Left Rotation Scenario
        if (balance < -1 && _comparer.Compare(book, node.Right!.Book) < 0)
        {
            node.Right = RightRotate(node.Right);
            return LeftRotate(node);
        }

        return node;
    }

    /// <summary>
    /// Finds min value node.
    /// </summary>
    /// <param name="node"></param>
    /// <returns></returns>
    private Node MinValueNode(Node node)
    {
        var current = node;
        while (current.Left != null)
        {
            current = current.Left;
        }

        return current;
    }
    
    internal bool Delete(Book book)
    {
        // Same issue as insert.
        if (Search(book) == null)
        {
            return false;
        }

        Root = DeleteLogic(Root, book);
        return true;
    }

    private Node? DeleteLogic(Node? node, Book book)
    {
        if (node == null)
        {
            return null;
        }
        
        int compare = _comparer.Compare(book, node.Book);
        // If book is less than the other book in the current node go left
        if (compare < 0)
        {
            node.Left = DeleteLogic(node.Left, book);
        }
        // If book is greater than the other book in the current node go right
        else if (compare > 0)
        {
            node.Right = DeleteLogic(node.Right, book);
        }
        // The right node has been found. Need to find successor.
        else
        {
            // One or no children.
            if (node.Left == null || node.Right == null)
            {
                node = node.Left ?? node.Right;

                if (node == null)
                {
                    return null;
                }
            }
            // Two children
            else
            {
                Node successor = MinValueNode(node.Right);
                node.Book = successor.Book;
                node.Right = DeleteLogic(node.Right, successor.Book);
            }
        }
        
        UpdateHeight(node);

        int balance = GetBalance(node);
        
        // Left-Left Rotation Scenario
        if (balance > 1 && GetBalance(node.Left) >= 0)
        {
            return RightRotate(node);
        }
        // Right-Right Rotation Scenario
        if (balance < -1 && GetBalance(node.Right) <= 0)
        {
            return LeftRotate(node);
        }
        
        // Left-Right Rotation Scenario
        if (balance > 1 && GetBalance(node.Left) < 0)
        {
            node.Left = LeftRotate(node.Left!);
            return RightRotate(node);
        }
        
        // Right-Left Rotation Scenario
        if (balance < -1 && GetBalance(node.Right) > 0)
        {
            node.Right = RightRotate(node.Right!);
            return LeftRotate(node);
        }

        return node;
    }

    internal Node? Search(Book book)
    {
        return SearchLogic(Root, book);
    }

    private Node? SearchLogic(Node? node, Book book)
    {
        if (node == null)
        {
            return null;
        }
        int compare = _comparer.Compare(book, node.Book);
        // Has been found
        if (compare == 0)
        {
            return node;
        }
        // Keeps going down left or right
        return SearchLogic(compare < 0 ? node.Left : node.Right, book);
    }
    
}