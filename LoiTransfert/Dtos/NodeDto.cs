namespace LoiTransfert.Dtos;

public class NodeDto
{
    public Guid Id { get; set; }
    public string Label { get; set; } = string.Empty;
    public List<NodeDto> Children { get; set; } = new List<NodeDto>();
}
