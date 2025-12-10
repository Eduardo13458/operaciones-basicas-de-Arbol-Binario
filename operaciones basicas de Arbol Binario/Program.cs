using System;

namespace BinaryTreeApp
{
    // Represents a single node in the tree
    public class Node
    {
        public int Data;
        public Node Left;
        public Node Right;

        public Node(int data)
        {
            Data = data;
            Left = null;
            Right = null;
        }
    }

    // Represents the Binary Search Tree logic
    public class BinarySearchTree
    {
        public Node Root;

        public BinarySearchTree()
        {
            Root = null;
        }

        // --- 1. INSERTION ---
        public void Insert(int data)
        {
            Root = InsertRec(Root, data);
        }

        private Node InsertRec(Node root, int data)
        {
            // If the tree is empty, return a new node
            if (root == null)
            {
                root = new Node(data);
                return root;
            }

            // Otherwise, recur down the tree
            if (data < root.Data)
                root.Left = InsertRec(root.Left, data);
            else if (data > root.Data)
                root.Right = InsertRec(root.Right, data);

            // return the (unchanged) node pointer
            return root;
        }

        // --- 2. SEARCH ---
        public bool Search(int data)
        {
            return SearchRec(Root, data);
        }

        private bool SearchRec(Node root, int data)
        {
            // Base Cases: root is null or data is present at root
            if (root == null) return false;
            if (root.Data == data) return true;

            // Data is smaller than root's data
            if (data < root.Data)
                return SearchRec(root.Left, data);

            // Data is greater than root's data
            return SearchRec(root.Right, data);
        }

        // --- 3. DELETION ---
        public void Delete(int data)
        {
            Root = DeleteRec(Root, data);
        }

        private Node DeleteRec(Node root, int key)
        {
            // Base Case: If the tree is empty
            if (root == null) return root;

            // Otherwise, recur down the tree
            if (key < root.Data)
                root.Left = DeleteRec(root.Left, key);
            else if (key > root.Data)
                root.Right = DeleteRec(root.Right, key);
            else
            {
                // If key is same as root's key, then This is the node to be deleted

                // Case 1: Node with only one child or no child
                if (root.Left == null)
                    return root.Right;
                else if (root.Right == null)
                    return root.Left;

                // Case 2: Node with two children
                // Get the inorder successor (smallest in the right subtree)
                root.Data = MinValue(root.Right);

                // Delete the inorder successor
                root.Right = DeleteRec(root.Right, root.Data);
            }
            return root;
        }

        private int MinValue(Node root)
        {
            int minv = root.Data;
            while (root.Left != null)
            {
                minv = root.Left.Data;
                root = root.Left;
            }
            return minv;
        }

        // Helper: In-Order Traversal to print the tree sorted
        public void InOrder()
        {
            InOrderRec(Root);
            Console.WriteLine();
        }

        private void InOrderRec(Node root)
        {
            if (root != null)
            {
                InOrderRec(root.Left);
                Console.Write(root.Data + " ");
                InOrderRec(root.Right);
            }
        }
    }

    // Main Program
    class Program
    {
        static void Main(string[] args)
        {
            BinarySearchTree bst = new BinarySearchTree();
            bool running = true;

            while (running)
            {
                Console.WriteLine("\n--- BINARY TREE MENU ---");
                Console.WriteLine("1. Insert Node");
                Console.WriteLine("2. Delete Node");
                Console.WriteLine("3. Search Node");
                Console.WriteLine("4. Print Tree (In-Order)");
                Console.WriteLine("5. Exit");
                Console.Write("Choose an option: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Console.Write("Enter value to insert: ");
                        if (int.TryParse(Console.ReadLine(), out int valInsert))
                        {
                            bst.Insert(valInsert);
                            Console.WriteLine($"Inserted {valInsert}.");
                        }
                        break;
                    case "2":
                        Console.Write("Enter value to delete: ");
                        if (int.TryParse(Console.ReadLine(), out int valDelete))
                        {
                            bst.Delete(valDelete);
                            Console.WriteLine("Delete operation completed.");
                        }
                        break;
                    case "3":
                        Console.Write("Enter value to search: ");
                        if (int.TryParse(Console.ReadLine(), out int valSearch))
                        {
                            bool found = bst.Search(valSearch);
                            Console.WriteLine(found ? "Found!" : "Not Found.");
                        }
                        break;
                    case "4":
                        Console.WriteLine("Tree Contents (Sorted):");
                        bst.InOrder();
                        break;
                    case "5":
                        running = false;
                        break;
                    default:
                        Console.WriteLine("Invalid option.");
                        break;
                }
            }
        }
    }
}