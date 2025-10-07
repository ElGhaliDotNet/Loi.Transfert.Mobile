using LoiTransfert.Data;
using LoiTransfert.Models;
using Microsoft.EntityFrameworkCore;

namespace LoiTransfert.Services;

public class LawService : ILawService
{
    private readonly ApplicationDbContext _db;

    public LawService(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<bool> CreatePhaseLaw(Guid lawId)
    {
        Guid phaseId = Guid.Parse("487EB5EA-8A1E-4D2A-B276-08DB13F5E309");

        var phaselaw = new PhaseLawId
        {
            Statu = "CLOSED",
            LawId = lawId,
            PhaseId = phaseId
        };

        await _db.PhaseLawIds.AddAsync(phaselaw);
        var result = await _db.SaveChangesAsync();

        return result > 0;
    }

    public async Task<List<Document>> GetLawDocuments()
    {
        var documents = await _db.Documents
                 .Where(d =>
                     (d.Path.EndsWith(".doc") || d.Path.EndsWith(".docx")) &&
                     d.DocumentName == "الصيغة كما أحيلت على المجلس قراءة 1" &&
                     _db.Laws
                         .Where(l => !l.IsDeleted && l.IdEparlement != 0)
                         .Where(l => !_db.Nodes.Any(n => n.LawId == l.Id))
                         .Select(l => l.Id)
                         .Contains(d.LawId)
                 )
                 .ToListAsync();

        return documents;
    }

    public async Task<bool> UpdateLaw(Guid lawId)
    {
        var law = await _db.Laws.FirstOrDefaultAsync(l => l.Id == lawId);

        if (law == null)
        {
            return false;
        }

        law.IsTransfertMobile = true;
        law.DateTransfertMobile = DateOnly.FromDateTime(DateTime.Now);
        await _db.SaveChangesAsync();
        return true;
    }
}