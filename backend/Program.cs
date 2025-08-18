using teoria_lab4;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowViteDev", policy =>
    {
        policy.WithOrigins("http://localhost:3000", "http://127.0.0.1:3000")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddOpenApiDocument(config =>
{
    config.DocumentName = "Automaton API";
    config.Title = "Automation API v1";
    config.Version = "v1";
});

WebApplication app = builder.Build();

app.UseCors("AllowViteDev");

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
    Console.WriteLine(formatted);
    Console.WriteLine(postfix);
    Console.WriteLine(simplifiedPostfix);

    ExpressionTree tree = BuildExpressionTree(simplifiedPostfix);

    List<NodeDTO> nodesDTO = new();
    foreach (ExpressionNode expressionNode in tree.Nodes)
    {
        nodesDTO.Add(expressionNode.ToNodeDTO());
    }

    List<EdgeDTO> edgesDTO = new();
    foreach (ExpressionEdge expressionEdge in tree.Edges)
    {
        edgesDTO.Add(expressionEdge.ToEdgeDTO());
    }

    return new RegexResponseDTO
    {
        Original = regex,
        Formatted = formatted,
        Postfix = postfix,
        SimplifiedPostfix = simplifiedPostfix,
        Nodes = nodesDTO,
        Edges = edgesDTO,
    };
}

ExpressionTree BuildExpressionTree(string simplifiedPostfix)
{

    Stack<ExpressionNode> nodes = new();
    foreach (char c in simplifiedPostfix)
    {

        if (ShuntingYard._simplifiedOperators.Contains(c))
        {
            ExpressionNode node = new(ExpressionType.OPERATOR, c, Guid.NewGuid());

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
            ExpressionNode node = new(ExpressionType.OPERAND, c, Guid.NewGuid());
            nodes.Push(node);
        }
    }

    ExpressionNode finalNode = nodes.Pop();
    ExpressionTree finalTree = new(finalNode);

    return finalTree;
}

