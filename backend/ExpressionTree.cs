using System.Collections.Generic;

namespace teoria_lab4;

public enum ExpressionType
{
    OPERAND,
    OPERATOR,
}

public class ExpressionNode
{
    public ExpressionType Type { get; set; }
    public char Value { get; set; }
    public ExpressionNode? LeftChild { get; set; }
    public ExpressionNode? RightChild { get; set; }

    public ExpressionNode(ExpressionType type, char value)
    {
        Type = type;
        Value = value;
    }
}

public class ExpressionTree
{
    public ExpressionNode Root { get; }
    public List<char> Vertices { get; }
    public List<(char, char)> Edges { get; }

    public ExpressionTree(ExpressionNode root)
    {
        Root = root;
        Vertices = new();
        Edges = new();
        PostOrderTraversalFilling(root, null);
    }

    private void PostOrderTraversalFilling(ExpressionNode node, ExpressionNode? parent)
    {

        if (node.LeftChild is not null)
        {
            PostOrderTraversalFilling(node.LeftChild, node);
        }
        if (node.RightChild is not null)
        {
            PostOrderTraversalFilling(node.RightChild, node);
        }
        if (parent is not null)
        {
            Edges.Add((parent.Value, node.Value));
        }
        Vertices.Add(node.Value);
        Console.Write(node.Value);
    }
}
