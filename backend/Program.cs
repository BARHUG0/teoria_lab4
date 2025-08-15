using teoria_lab4;

BalanceChecker checker = new();

string[] lines = Utils.readFile("./ejercicio1.txt");


foreach (string line in lines)
{
    if (!string.IsNullOrWhiteSpace(line))
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.Write("Original:");
        Console.WriteLine(line);

        Console.ForegroundColor = ConsoleColor.Green;
        Console.Write("Formated:");
        Console.WriteLine(ShuntingYard.FormatRegex(line));

        Console.ForegroundColor = ConsoleColor.Yellow;
        string postfix = ShuntingYard.InfixToPostfix(line.Trim());
        Console.Write("Postfix:");
        Console.WriteLine(postfix);

        Console.ForegroundColor = ConsoleColor.Magenta;
        Console.Write("Simplified Postfix:");
        string simplifiedPostfix = ShuntingYard.SimplifyPostfix(postfix);
        Console.WriteLine(simplifiedPostfix);


        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine("Building Tree");
        BuildExpressionTree(simplifiedPostfix);

        Console.WriteLine();

    }
}

static void BuildExpressionTree(string simplifiedPostfix)
{

    Stack<ExpressionNode> nodes = new();
    foreach (char c in simplifiedPostfix)
    {

        if (ShuntingYard._simplifiedOperators.Contains(c))
        {
            ExpressionNode node = new(ExpressionType.OPERATOR, c);

            int arity = ShuntingYard.GetOperatorArity(c);
            if (arity == 2)
            {
                node.RightChild = nodes.Pop();

            }

            node.LeftChild = nodes.Pop();

            nodes.Push(node);
        }
        else
        {
            ExpressionNode node = new(ExpressionType.OPERAND, c);
            nodes.Push(node);
        }
    }

    ExpressionNode finalNode = nodes.Pop();
    ExpressionTree finalTree = new(finalNode);
    Console.WriteLine();


    Console.WriteLine("=> Vertices");
    foreach (char c in finalTree.Vertices)
    {
        Console.Write($"{c} ");
    }
    Console.WriteLine();

    Console.WriteLine("=> Edges");
    foreach (var (parent, node) in finalTree.Edges)
    {
        Console.WriteLine($"{parent} {node}");
    }


}

