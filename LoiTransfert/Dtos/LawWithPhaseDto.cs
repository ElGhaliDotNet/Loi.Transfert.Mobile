namespace LoiTransfert.Dtos;

public class LawWithPhaseDto
{
    public Guid LawId { get; set; }
    public string LawName { get; set; } = string.Empty;
    public List<PhaseDto> Phases { get; set; } = new List<PhaseDto>();
}
