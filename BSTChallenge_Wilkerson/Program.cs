using System;

namespace BST_Challenge_Wilkerson
{
    class Node
    {
        public int Value;
        public Node Left;
        public Node Right;

        public Node(int value)
        {
            Value = value;
        }
    }

    class BST
    {
        public Node Root;

        public void Insert(int value)
        {
            if (Root == null)
                Root = new Node(value);
            else
                Insert(Root, value);
        }

        /// <summary>
        /// BUG 1: When inserting values less than current node, the recursive call goes to RIGHT subtree instead of LEFT
        /// BUG 2: When inserting values greater than current node, it doesn't recursively traverse - just overwrites right child
        /// BUG 3: No handling for duplicate values (should either ignore or handle according to BST rules)
        /// </summary>
        private void Insert(Node current, int value)
        {
            // Handle duplicate values by ignoring them (standard BST behavior)
            if (value == current.Value)
                return;

            if (value < current.Value)
            {
                if (current.Left == null)
                    current.Left = new Node(value);
                else
                    Insert(current.Left, value); // FIX: Recursively insert into LEFT subtree
            }
            else // value > current.Value
            {
                if (current.Right == null)
                    current.Right = new Node(value);
                else
                    Insert(current.Right, value); // FIX: Recursively insert into RIGHT subtree
            }
        }

        public bool Search(int value)
        {
            return Search(Root, value);
        }

        /// <summary>
        /// BUG: Returns TRUE when current node is null, which should return FALSE (value not found)
        /// </summary>
        private bool Search(Node current, int value)
        {
            if (current == null)
                return false; // FIX: Return false when reaching null (value not found)

            if (current.Value == value)
                return true;
            else if (value < current.Value)
                return Search(current.Left, value);
            else
                return Search(current.Right, value);
        }

        /// <summary>
        /// Helper method to print the tree in-order for verification
        /// </summary>
        public void PrintInOrder()
        {
            Console.Write("In-order traversal: ");
            PrintInOrder(Root);
            Console.WriteLine();
        }

        private void PrintInOrder(Node node)
        {
            if (node != null)
            {
                PrintInOrder(node.Left);
                Console.Write(node.Value + " ");
                PrintInOrder(node.Right);
            }
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("🐞 BST Insertion & Search Challenge - Wilkerson");
            Console.WriteLine("===============================================\n");

            // Test Case 1: Basic insertion and search
            Console.WriteLine("Test Case 1: Basic BST Operations");
            Console.WriteLine("---------------------------------");
            BST tree1 = new BST();
            int[] values = { 10, 5, 15, 3, 7, 12, 18 };

            Console.Write("Inserting values: ");
            foreach (int val in values)
            {
                Console.Write(val + " ");
                tree1.Insert(val);
            }
            Console.WriteLine();

            tree1.PrintInOrder();

            // Test searches
            Console.WriteLine($"Search for 7: {tree1.Search(7)} (Expected: True)");
            Console.WriteLine($"Search for 11: {tree1.Search(11)} (Expected: False)");
            Console.WriteLine($"Search for 15: {tree1.Search(15)} (Expected: True)");
            Console.WriteLine($"Search for 99: {tree1.Search(99)} (Expected: False)");
            Console.WriteLine();

            // Test Case 2: Duplicate values handling
            Console.WriteLine("Test Case 2: Duplicate Values");
            Console.WriteLine("-----------------------------");
            BST tree2 = new BST();
            tree2.Insert(10);
            tree2.Insert(5);
            tree2.Insert(10); // Duplicate
            tree2.Insert(5);  // Duplicate

            tree2.PrintInOrder();
            Console.WriteLine("Expected: 5 10 (duplicates should be ignored)");
            Console.WriteLine();

            // Test Case 3: Complex insertion pattern
            Console.WriteLine("Test Case 3: Complex Insertion Pattern");
            Console.WriteLine("--------------------------------------");
            BST tree3 = new BST();
            int[] complexValues = { 50, 30, 70, 20, 40, 60, 80, 10, 25, 35, 45 };

            Console.Write("Inserting values: ");
            foreach (int val in complexValues)
            {
                Console.Write(val + " ");
                tree3.Insert(val);
            }
            Console.WriteLine();

            tree3.PrintInOrder();

            // Test various searches
            Console.WriteLine($"Search for 25: {tree3.Search(25)} (Expected: True)");
            Console.WriteLine($"Search for 55: {tree3.Search(55)} (Expected: False)");
            Console.WriteLine($"Search for 80: {tree3.Search(80)} (Expected: True)");
            Console.WriteLine($"Search for 100: {tree3.Search(100)} (Expected: False)");
            Console.WriteLine();

            // Test Case 4: Edge cases
            Console.WriteLine("Test Case 4: Edge Cases");
            Console.WriteLine("-----------------------");
            BST tree4 = new BST();

            // Empty tree search
            Console.WriteLine($"Search in empty tree for 5: {tree4.Search(5)} (Expected: False)");

            // Single element
            tree4.Insert(42);
            Console.WriteLine($"Search for single element 42: {tree4.Search(42)} (Expected: True)");
            Console.WriteLine($"Search for non-existent in single element tree: {tree4.Search(99)} (Expected: False)");

            tree4.Insert(21);
            tree4.Insert(63);
            tree4.PrintInOrder();
            Console.WriteLine("Expected: 21 42 63");

            Console.WriteLine("\n🎉 All tests completed successfully!");
        }
    }
}