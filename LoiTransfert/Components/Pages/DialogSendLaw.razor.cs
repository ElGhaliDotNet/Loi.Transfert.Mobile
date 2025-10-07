using LoiTransfert.Dtos;
using Microsoft.AspNetCore.Components;
using MudBlazor;
using System.Threading.Tasks;

namespace LoiTransfert.Components.Pages;

public partial class DialogSendLaw
{
    private bool startSend = false;

    [Parameter]
    public bool _visible { get; set; }

    [Parameter]
    public EventCallback<bool> VisibleChanged { get; set; }

    [Parameter]
    public EventCallback<bool> AfterSubmitedLaw { get; set; }

    [Parameter]
    public HashSet<LawWithPhaseDto> lawsWithPhases { get; set; } = new HashSet<LawWithPhaseDto>();
    private List<LawToSend> lawToSends = new List<LawToSend>();

    private List<Guid> lawNotHaseNodes = [];
    private List<Guid> lawFieldToSend = [];

    private readonly DialogOptions _dialogOptions = new() { MaxWidth = MaxWidth.Large, FullWidth = true };

    private async Task CloseDialog() => await VisibleChanged.InvokeAsync(false);


    private async Task Submit()
    {
        Snackbar.Configuration.PositionClass = Defaults.Classes.Position.BottomCenter;
        if (lawToSends.Count == 0)
        {
            Snackbar.Add("المرجوا تحديد المراحل", Severity.Error);
            return;
        }

        if (lawToSends.Count != lawsWithPhases.Count)
        {
            Snackbar.Add("المرجوا تحديد مرحلة لكل نص قانوني", Severity.Error);
            return;
        }
        startSend = true;

        foreach (var law in lawToSends)
        {
            var nodes = await _nodeService.getPlfNodes(law.lawId, law.phaseId);

            if (nodes.NoeudsVMs.Count == 0)
            {
                lawNotHaseNodes.Add(law.lawId);
            }
            else
            {
                //    var result =false;
                var result = await _sendLawService.SendLawAsync(nodes);
                if (!result)
                {
                    lawFieldToSend.Add(law.lawId);
                }
                else
                {
                   await _lawService.UpdateLaw(law.lawId);
                }
            }
        }
        startSend = false;
        lawToSends.Clear();
        if (lawFieldToSend.Count == 0 && lawNotHaseNodes.Count == 0)
        {
        }
        await AfterSubmitedLaw.InvokeAsync(true);

    }

    private void OnPhaseChanged(string value)
    {
        if (!string.IsNullOrWhiteSpace(value))
        {
            var parts = value.Split(';');
            if (parts.Length == 2 && Guid.TryParse(parts[0], out Guid phaseId) && Guid.TryParse(parts[1], out Guid lawId))
            {
                lawToSends.Add(new LawToSend { lawId = lawId, phaseId = phaseId });
            }
        }
    }


}
