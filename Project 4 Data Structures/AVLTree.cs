/*
 * Utilizes the following articles/chats for help.
 * https://www.geeksforgeeks.org/dsa/insertion-in-an-avl-tree/
 * https://www.geeksforgeeks.org/dsa/deletion-in-an-avl-tree/
 * https://claude.ai/share/f12d8adc-639f-4b7a-a7bc-c714fa6d6bb9
 * https://www.geeksforgeeks.org/dsa/inorder-traversal-of-binary-tree/
 */

namespace Project_4_Data_Structures;

internal class AVLTree
{
    // Good alternative for const if you need to set it after compile.
    private readonly IComparer<Book> _comparer;

    /// <summary>
    /// Creates an empty AVL Tree.
    /// </summary>
    /// <param name="comparer">Determines the order of the tree. Can utilize TitleComparer, AuthorComparer, or PublisherComparer</param>
    internal AVLTree(IComparer<Book> comparer)
    {
        _comparer = comparer;
    }

    internal Node? Root { get; private set; }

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

    /// <summary>
    /// Computes the balance factor of a node
    /// </summary>
    /// <param name="node">Node object whose balance factor is being computed.</param>
    /// <returns></returns>
    internal int GetBalance(Node? node)
    {
        if (node == null) return 0;
        // Checks the balance between both subtrees and returns.
        return GetHeight(node.Left) - GetHeight(node.Right);
    }

    /// <summary>
    /// Handles updating the height of a node.
    /// </summary>
    /// <param name="node">Node object that is being updated.</param>
    internal void UpdateHeight(Node node)
    {
        node.Height = 1 + Math.Max(GetHeight(node.Left), GetHeight(node.Right));
    }

    
    /// <summary>
    /// Performs a right rotation around the given Subtree root Node object.
    /// </summary>
    /// <param name="oldRoot">The root Node object that is being rotated around.</param>
    /// <returns>The new root Node object for the Subtree</returns>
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

    /// <summary>
    /// Performs a left rotation around the given Subtree root Node object.
    /// </summary>
    /// <param name="oldRoot">The root Node object that is being rotated around.</param>
    /// <returns>The new root Node object for the Subtree</returns>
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
    ///     Inserts a Book object into the tree.
    /// </summary>
    /// <param name="book">The Book object to be inserted.</param>
    /// <returns>True if successful; otherwise returns false</returns>
    internal bool Insert(Book book)
    {
        Root = InsertLogic(Root, book, out var isInserted);
        return isInserted;
    }

    /// <summary>
    ///     Recursive method that handles insertion logic. Handles all needed logic such as walking down and rebalancing.
    ///     Duplicate books will not be added.
    /// </summary>
    /// <param name="node">The Node object being evaluated.</param>
    /// <param name="book">The Book object being inserted.</param>
    /// <param name="isInserted"></param>
    /// <returns>Root of the Subtree after insertion and rebalancing. Will be a Node object.</returns>
    private Node InsertLogic(Node? node, Book book, out bool isInserted)
    {
        // Logic for when the tree is empty.
        if (node == null)
        {
            isInserted = true;
            return new Node(book);
        }

        /*
         * Had to learn how to use IComparer.
         * https://learn.microsoft.com/en-us/troubleshoot/developer/visualstudio/csharp/language-compilers/use-icomparable-icomparer
         * Seems like it will return a negative value for less than, positive for greater than, and a 0 for equal to.
         */
        // If book is less than the other book in the current node go left
        var compare = _comparer.Compare(book, node.Book);
        // If book is less than the other book in the current node go left
        if (compare < 0)
        {
            node.Left = InsertLogic(node.Left, book, out isInserted);
        }
        // If book is greater than the other book in the current node go right
        else if (compare > 0)
        {
            node.Right = InsertLogic(node.Right, book, out isInserted);
        }
        // Handles case of duplicate books (Will be rejected)
        else
        {
            isInserted = false;
            return node;
        }

        UpdateHeight(node);

        var balance = GetBalance(node);

        // Left-Left Rotation Scenario
        if (balance > 1 && _comparer.Compare(book, node.Left!.Book) < 0) return RightRotate(node);
        // Right-Right Rotation Scenario
        if (balance < -1 && _comparer.Compare(book, node.Right!.Book) > 0) return LeftRotate(node);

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
    ///     Finds Node object with the minimum values in a Subtree.
    /// </summary>
    /// <param name="node">The Node object being searched.</param>
    /// <returns>The minimum Node object.</returns>
    private Node MinValueNode(Node node)
    {
        var current = node;
        while (current.Left != null) current = current.Left;

        return current;
    }
    
    /// <summary>
    /// Removes a Book object from the AVL tree.
    /// </summary>
    /// <param name="book">The Book object to be deleted.</param>
    /// <returns>True if successful; otherwise false.</returns>
    internal bool Delete(Book book)
    {
        Root = DeleteLogic(Root, book, out var isDeleted);
        return isDeleted;
    }

    /// <summary>
    /// The actual recursive logic being called by the Delete method. 
    /// </summary>
    /// <param name="node">The Node object being looked at.</param>
    /// <param name="book">The Book objet to be deleted.</param>
    /// <param name="isDeleted">Returns true if successful; otherwise returns false.</param>
    /// <returns>Root of the Subtree after deletion and rebalancing. Will be a Node object.</returns>
    private Node? DeleteLogic(Node? node, Book book, out bool isDeleted)
    {
        if (node == null)
        {
            isDeleted = false;
            return null;
        }

        var compare = _comparer.Compare(book, node.Book);
        // If book is less than the other book in the current node go left
        if (compare < 0)
        {
            node.Left = DeleteLogic(node.Left, book, out isDeleted);
        }
        // If book is greater than the other book in the current node go right
        else if (compare > 0)
        {
            node.Right = DeleteLogic(node.Right, book, out isDeleted);
        }
        // The right node has been found. Need to find successor.
        else
        {
            isDeleted = true;

            // One or no children.
            if (node.Left == null || node.Right == null)
            {
                node = node.Left ?? node.Right;

                if (node == null) return null;
            }
            // Two children
            else
            {
                var successor = MinValueNode(node.Right);
                node.Book = successor.Book;
                node.Right = DeleteLogic(node.Right, successor.Book, out isDeleted);
            }
        }

        UpdateHeight(node);

        var balance = GetBalance(node);

        // Left-Left Rotation Scenario
        if (balance > 1 && GetBalance(node.Left) >= 0) return RightRotate(node);
        // Right-Right Rotation Scenario
        if (balance < -1 && GetBalance(node.Right) <= 0) return LeftRotate(node);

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

    /// <summary>
    /// Searched for a Book object in the tree.
    /// </summary>
    /// <param name="book">The Book object that is being searched for</param>
    /// <returns>The matching node if found; otherwise null.</returns>
    internal Node? Search(Book book)
    {
        return SearchLogic(Root, book);
    }

    /// <summary>
    /// The actual recursive logic being ran by the Search method.
    /// </summary>
    /// <param name="node">The current Node object being looked at.</param>
    /// <param name="book">The Book object being searched for.</param>
    /// <returns>The matching node if found; otherwise null.</returns>
    private Node? SearchLogic(Node? node, Book book)
    {
        if (node == null) return null;
        var compare = _comparer.Compare(book, node.Book);
        // Has been found
        if (compare == 0) return node;
        // Keeps going down left or right
        return SearchLogic(compare < 0 ? node.Left : node.Right, book);
    }
    
    // The following is code that helps with proving that the AVLTree works

    /// <summary>
    /// Performs and In Order traversal and prints all nodes in that order.
    /// </summary>
    internal void InOrderPrint()
    {
        InOrderPrintLogic(Root);
    }

    /// <summary>
    /// The actual recursive logic being ran by InOrderPrint method.
    /// </summary>
    /// <param name="node">The current Node object being looked at.</param>
    private void InOrderPrintLogic(Node? node)
    {
        if (node == null)
        {
            return;
        }
        InOrderPrintLogic(node.Left);
        node.Book.Print();
        InOrderPrintLogic(node.Right);
    }
    
    /// <summary>
    /// Verifies if the tree is properly balanced.
    /// </summary>
    /// <returns>True if balanced; otherwise false.</returns>
    internal bool IsBalanced()
    {
        return IsBalancedLogic(Root);
    }

    private bool IsBalancedLogic(Node? node)
    {
        if (node == null)
        {
            return true;
        }

        int balance = GetBalance(node);

        if (balance > 1 || balance < -1)
        {
            return false;
        }

        return IsBalancedLogic(node.Left) && IsBalancedLogic(node.Right);
    }
}

