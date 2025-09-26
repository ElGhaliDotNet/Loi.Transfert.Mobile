namespace LoiTransfert.Dtos;

public class PlfNoeudVm
{
    public Guid Id { get; set; }
    public Guid? NoeudParentId { get; set; }
    public string TitreAr { get; set; }
    public string? ContenuOriginalAr { get; set; }

}
