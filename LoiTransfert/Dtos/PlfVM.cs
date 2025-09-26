namespace LoiTransfert.Dtos;

public class PlfVM
{
    public string TitreAr { get; set; }
    public List<PlfNoeudVm> NoeudsVMs { get; set; } = new();
}
