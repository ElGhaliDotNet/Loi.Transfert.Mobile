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
    public string SelectedOption { get; set; } = string.Empty;
    private string projetLoi = "مشروع قانون";
    private string propositionLoi = "مقترح قانون";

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
        await Task.Delay(2000);
        laws = await _context.Laws
         .Include(l => l.PhaseLawIds)
         .ThenInclude(l => l.Phase)
         .Where(l => !l.IsDeleted).ToListAsync();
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

    private List<Law> FilterLaws()
    {
        if (SelectedOption == string.Empty)
        {
            return laws.ToList();
        }
        var data = laws.Where(l => l.Category == SelectedOption).ToList();
        return data;
    }

    private IEnumerable<Law> FilteredLaws => FilterLaws();
}
