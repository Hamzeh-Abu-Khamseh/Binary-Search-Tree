using System;


public class BinarySearchTreeNode<T>
{
     public T Value { get; set; }
    public BinarySearchTreeNode<T> Left { get; set; }
    public BinarySearchTreeNode<T> Right { get; set; }
    public BinarySearchTreeNode(T value)
    {
        Value = value;
        Left = null;
        Right = null;
    }
}
public class BinarySearchTree<T> where T : IComparable<T>
{
    public BinarySearchTreeNode<T> Root { get; private set; }
    
    public BinarySearchTree()
    {
        Root = null;
    }

    public void Insert(T value)
    {
        Root=Insert(Root, value);
    }

    private BinarySearchTreeNode<T> Insert(BinarySearchTreeNode<T>node ,T value)
    {
        if(node ==null)
        {
            return new BinarySearchTreeNode<T>(value);
        }
        else if(value.CompareTo(node.Value)<0)
        {
            node.Left = Insert(node.Left, value);
        }
        else if(value.CompareTo(node.Value)>0)
        {
            node.Right = Insert(node.Right, value);
        }

        return node;
    }

    public bool Search(T value)
    {
        return Search(Root, value)!=null;
    }
    private BinarySearchTreeNode<T> Search(BinarySearchTreeNode<T> node, T value)
    {
        if (node == null||node.Value.Equals(value))
        {
            return node;
        }
        if (value.CompareTo(node.Value) < 0)
        {
            return Search(node.Left, value);
        }
        else 
        {
            return Search(node.Right, value);
        }
       
    }

    public void PrintTree()
    {
        PrintTree(Root, 0);
    }
    private void PrintTree(BinarySearchTreeNode<T> node, int level)
    {
        if (node == null) return;
        PrintTree(node.Right, level + 1);
        Console.WriteLine(new string(' ', level * 4) + node.Value);
        PrintTree(node.Left, level + 1);
    }


}
public class Program
{
    public static void Main(string[] args)
    {
        BinarySearchTree<int> bst = new BinarySearchTree<int>();
        bst.Insert(5);
        bst.Insert(3);
        bst.Insert(7);
        bst.Insert(2);
        bst.Insert(4);
        bst.Insert(6);
        bst.Insert(8);
        Console.WriteLine("In-order traversal of the BST:");
        bst.PrintTree();
        int searchValue = 4;
        Console.WriteLine($"Searching for {searchValue}: {bst.Search(searchValue)}");
        
        searchValue = 10;
        Console.WriteLine($"Searching for {searchValue}: {bst.Search(searchValue)}");
    }
}