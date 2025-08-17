using System.Collections.Generic;

namespace teoria_lab4;

public class RegexResponseDTO
{
    public required string Original { get; set; }
    public required string Formatted { get; set; }
    public required string Postfix { get; set; }
    public required string SimplifiedPostfix { get; set; }
    public required List<NodeDTO> Nodes { get; set; }
    public required List<EdgeDTO> Edges { get; set; }
}
