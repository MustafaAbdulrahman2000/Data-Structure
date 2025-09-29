using BinarySearchTree;

BST Tree = new BST();

Tree.Add(20);
Tree.Add(30);
Tree.Add(15);
Tree.Add(10);
Tree.Add(40);
Tree.Add(90);
Tree.Add(35);
Tree.Remove(40);
Tree.Remove(20);
Tree.Remove(35);


Console.WriteLine($"Tree size: {Tree.GetSize()} ");
Console.WriteLine($"Tree root : {Tree.GetRoot()}");
Console.Write($"Tree elements : [ ");
Tree.Print(Tree.Root());
Console.WriteLine("]");




Console.ReadKey();
