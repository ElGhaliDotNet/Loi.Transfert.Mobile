using LoiTransfert.Models;

namespace LoiTransfert.Services;

public interface ILawService
{
    Task<bool> UpdateLaw(Guid lawId);
    Task<List<Document>> GetLawDocuments();
    Task<bool> CreatePhaseLaw(Guid lawId);
}
