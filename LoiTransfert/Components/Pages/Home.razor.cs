using LoiTransfert.Dtos;
using LoiTransfert.Models;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.EntityFrameworkCore;
using MudBlazor;
using static MudBlazor.Colors;

namespace LoiTransfert.Components.Pages;

public partial class Home
{
    private IEnumerable<Law> laws = [];
    private HashSet<Law> lawToSend = [];
    private HashSet<LawWithPhaseDto> lawWithPhaseDtos = [];
    private HashSet<Law> _previousSelectedItems = new();
    private string _searchString = string.Empty;
    private bool _sortNameByLength = false;
    private bool visible = false;
    private bool visibleLawContent = false;
    private bool isLoading = false;
    private bool visibleDialogCreateLaw = false;
    public string filterCategory { get; set; } = string.Empty;
    private string Existed = string.Empty;

    private List<string> categories = [];
    private List<PhaseDto> phasesDto = [];

    private Guid selectedId;
    private Func<Law, object> _sortBy => x =>
    {
        if (_sortNameByLength)
            return x.Label.Length;
        else
            return x.Label;
    };

    private Func<Law, bool> _quickFilter => x =>
    {
        if (string.IsNullOrWhiteSpace(_searchString))
            return true;

        if (x.Label.Contains(_searchString, StringComparison.OrdinalIgnoreCase))
            return true;

        if (x.Number.Contains(_searchString, StringComparison.OrdinalIgnoreCase))
            return true;

        if ($"{x.Year}".Contains(_searchString))
            return true;

        return false;
    };

    protected override async Task OnInitializedAsync()
    {
        isLoading = true;


        //laws = await _context.Laws
        // .Include(l => l.PhaseLawIds)
        // .ThenInclude(l => l.Phase)
        // .Where(l => !l.IsDeleted).ToListAsync();
        laws = await _context.Laws
                .Include(l => l.PhaseLawIds)
                .ThenInclude(l => l.Phase)
                .Where(l => _context.Nodes.Any(n => n.LawId == l.Id))
                .ToListAsync();


        categories = laws.Select(l => l.Category).Distinct().ToList();

        isLoading = false;
    }

    void RowClicked(DataGridRowClickEventArgs<Law> args) { }

    void RowRightClicked(DataGridRowClickEventArgs<Law> args) { }

    void SelectedItemsChanged(HashSet<Law> currentSelectedItems)
    {
        var added = currentSelectedItems.Except(_previousSelectedItems).ToList();
        var removed = _previousSelectedItems.Except(currentSelectedItems).ToList();

        foreach (var law in added)
        {
            if (!lawToSend.Contains(law))
                lawToSend.Add(law);
        }

        foreach (var law in removed)
        {
            lawToSend.Remove(law);
        }
        _previousSelectedItems = new HashSet<Law>(currentSelectedItems);
    }

    private void OpenDialogCreateLaw()=> visibleDialogCreateLaw=true;

    private void OpenDialog()
    {
        lawWithPhaseDtos = new HashSet<LawWithPhaseDto>(_previousSelectedItems.Select(law => new LawWithPhaseDto
        {
            LawId = law.Id,
            LawName = law.Label,
            Phases = law.PhaseLawIds
                .Where(pl => pl.Phase != null)
                .OrderBy(p => p.Phase?.Order)
                .Select(pl => new PhaseDto
                {
                    PhaseId = pl.Phase!.Id,
                    PhaseName = pl.Phase.Title,
                }).ToList()
        }));
        if (lawWithPhaseDtos.Count == 0)
        {
            Snackbar.Configuration.PositionClass = Defaults.Classes.Position.BottomCenter;
            Snackbar.Add("يرجى تحديد نصوص قانونية لإرسالها", Severity.Error);
            return;
        }
        visible = true;
        visibleLawContent = false;
    }

    private void OpenDialogLawContent(Law law)
    {
        selectedId = law.Id;

        phasesDto = law.PhaseLawIds
               .Where(pl => pl.Phase != null)
               .OrderBy(p => p.Phase?.Order)
               .Select(pl => new PhaseDto
               {
                   PhaseId = pl.Phase!.Id,
                   PhaseName = pl.Phase.Title,
               }).ToList();

        visibleLawContent = phasesDto.Any();
        visible = false;
    }

    private void CloseDialog()
    {
        lawToSend.Clear();
        _previousSelectedItems = new();
        visible = false;
        visibleLawContent = false;
        visibleDialogCreateLaw=false;
        selectedId =Guid.Empty;
        phasesDto.Clear();
        StateHasChanged();
    }

    private void AfterSendSuccess()
    {
        lawToSend.Clear();
        _previousSelectedItems = new();
        visible = false;
        Snackbar.Configuration.PositionClass = Defaults.Classes.Position.BottomCenter;
        Snackbar.Add("تمت عملية ارسال بنجاح", Severity.Success);
    }

    private bool MatchesFilter(string filterValue, string propertyValue, bool isPartialMatch)
    {
        if (string.IsNullOrWhiteSpace(filterValue))
            return true;

        return isPartialMatch
            ? propertyValue.Contains(filterValue)
            : propertyValue.Equals(filterValue);
    }

    private List<Law> FilterLaws()
    {

        IEnumerable<Law> query = laws;

        if (!string.IsNullOrWhiteSpace(filterCategory))
            query = query.Where(l => l.Category == filterCategory);

        if (Existed == "Ok")
            query = query.Where(l => l.IsTransfertMobile);
        else if (Existed == "No")
            query = query.Where(l => !l.IsTransfertMobile);

        return query.ToList();
    }



    private IEnumerable<Law> FilteredLaws => FilterLaws();
}
