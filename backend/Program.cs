using System.Text.RegularExpressions;
using teoria_lab4;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddOpenApiDocument(config =>
{
    config.DocumentName = "Automaton API";
    config.Title = "Automation API v1";
    config.Version = "v1";
});

WebApplication app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseOpenApi();
    app.UseSwaggerUi(config =>
    {
        config.DocumentTitle = "Automaton API";
        config.Path = "/swagger";
        config.DocumentPath = "/swagger/{documentName}/swagger.json";
        config.DocExpansion = "list";
    });
}

app.MapGet("/", () => "Hello World!");


app.MapPost("/regex", (RegexRequestDTO regexRequest) => GetRegexTransformations(regexRequest));

app.Run();


RegexResponseDTO GetRegexTransformations(RegexRequestDTO regexRequest)
{
    string regex = regexRequest.Regex;
    string formatted = ShuntingYard.FormatRegex(regex);
    string postfix = ShuntingYard.InfixToPostfix(formatted);
    string simplifiedPostfix = ShuntingYard.SimplifyPostfix(postfix);

    return new RegexResponseDTO
    {
        Original = regex,
        Formatted = formatted,
        Postfix = postfix,
        SimplifiedPostfix = simplifiedPostfix
    };
}


string WillThisWork()
{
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

            return simplifiedPostfix;

        }
    }
    return "Errro";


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

