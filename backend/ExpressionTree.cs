using System.Collections.Generic;

namespace teoria_lab4;

public enum ExpressionType
{
    OPERAND,
    OPERATOR,
}

public class ExpressionEdge
{
    public Guid Id { get; set; }
    public ExpressionNode Source { get; set; }
    public ExpressionNode Target { get; set; }

    public ExpressionEdge(Guid id, ExpressionNode source, ExpressionNode target)
    {
        Id = id;
        Source = source;
        Target = target;
    }

    public EdgeDTO ToEdgeDTO()
    {
        return new EdgeDTO
        {
            Id = Id,
            Source = Source.Id,
            Target = Target.Id,
        };
    }
}

public class ExpressionNode
{
    public ExpressionType Type { get; set; }
    public Guid Id { get; set; }
    public char Value { get; set; }
    public ExpressionNode? LeftChild { get; set; }
    public ExpressionNode? RightChild { get; set; }

    public ExpressionNode(ExpressionType type, char value, Guid id)
    {
        Id = id;
        Type = type;
        Value = value;
    }

    public NodeDTO ToNodeDTO()
    {
        return new NodeDTO
        {
            Id = Id,
            Label = Value,
        };
    }
}

public class ExpressionTree
{
    public ExpressionNode Root { get; }
    public List<ExpressionNode> Nodes { get; }
    public List<ExpressionEdge> Edges { get; }

    public ExpressionTree(ExpressionNode root)
    {
        Root = root;
        Nodes = new();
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
            Edges.Add(new ExpressionEdge(Guid.NewGuid(), parent, node));
        }
        Nodes.Add(node);
    }
}
