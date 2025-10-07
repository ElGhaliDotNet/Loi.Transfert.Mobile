using ClosedXML.Excel;
using LoiTransfert.Models;
using LoiTransfert.Vms;
using Microsoft.VisualBasic;
using System.Net.Http.Headers;
using System.Text.RegularExpressions;
using System.Xml.Linq;

namespace LoiTransfert.Components.Pages;

public partial class SendAllLaws
{
    int counter = 0;
    string message = string.Empty;
    private bool isLoading = false;
    public List<Document> documents = new();

    public HashSet<Guid> lawIds = new();
    public static Dictionary<string, int> repetitionPhrases = new Dictionary<string, int>
        {
            { "المكرر إثنى عشر مرة", 12 },
            { "المكرر إحدى عشرة مرة", 11 },
            { "المكرر عشر مرات", 10 },
            { "المكرر تسع مرات", 9 },
            { "المكرر ثمان مرات", 8 },
            { "المكرر سبع مرات", 7 },
            { "المكرر ست مرات", 6 },
            { "المكرر خمس مرات", 5 },
            { "المكرر أربع مرات", 4 },
            { "المكرر ثلاث مرات", 3 },
            { "المكرر مرتين", 2 },
            { "المكرر", 1 }
        };

    public static Dictionary<string, int> numberMappings = new Dictionary<string, int>
    {
        {"الأول",1},
        {"أولا",1},
        {"الثاني",2},
        {"الثـاني",2},
        {"ثانيا",2},
        {"الثــــاني",2},
        {"ثالثا",3},
        {"الثالث",3},
        {"الثـالث",3},
        {"الثالـث",3},
        {"الثـالـث",3},
        {"رابعا",4},
        {"الرابـع",4},
        {"الـرابع",4},
        {"الرابع",4},
        {"خامسا",5},
        {"الخامس",5},
        {"سادسا",6},
        {"السادس",6},
        {"السابع",7},
        {"السـابع",7},
        {"سابعا",7},
        {"الثامن",8},
        {"الثـامـن",8},
        {"التاسع",9},
        {"العاشر",10},
        {"الحادي عشر",11},
        {"الثاني عشر",12}
    };

    public static Dictionary<string, int> numberNodeMappings = new Dictionary<string, int>
    {
        {"الأولى",1},
        {"الثانية",2},
        {"الثالثة",3},
        {"الرابعة",4},
        {"الخامسة",5},
        {"السادسة",6},
        {"السابعة",7},
        {"الثامنة",8},
        {"التاسعة",9},
        {"العاشرة",10},
    };


    private async Task ReadingExcelFileAsync()
    {

        string filePath = @"C:\Users\m.elghali\Documents\Projects Documents\E-loi\listes des lois.xlsx";
        using var workbook = new XLWorkbook(filePath);
        var worksheet = workbook.Worksheet(1);

        if (!worksheet.IsEmpty())
        {
            var dataRows = worksheet.RowsUsed().Skip(1);
            foreach (var row in dataRows)
            {
                Guid lawId = Guid.Parse(row.Cell(1).GetString());
                var result = await _lawService.UpdateLaw(lawId);
                if (!result)
                {
                    message += $"<p>{row.Cell(1).GetString()}</p>";
                }
            }
        }
    }


    private async Task CreateLawNodesAsync()
    {
        isLoading = true;
        var documents = await _lawService.GetLawDocuments();
        counter = documents.Count();
        foreach (var document in documents)
        {
            if (File.Exists(document.Path))
            {
                using var fileStream = System.IO.File.OpenRead(document.Path);
                using var content = new MultipartFormDataContent();

                var fileContent = new StreamContent(fileStream);
                fileContent.Headers.ContentType = new MediaTypeHeaderValue("application/vnd.openxmlformats-officedocument.wordprocessingml.document");
                content.Add(fileContent, "file", Path.GetFileName(document.Path));

                var bytes = await _xmlConversionService.ConvertContentToXmlAsync(content);

                if (bytes != null)
                {
                    string savedFileName = $"{Guid.NewGuid()}.xml";
                    string savePath = Path.Combine(_environment.WebRootPath, "XmlLaws", savedFileName);
                    System.IO.File.WriteAllBytes(savePath, bytes);
                    if (!string.IsNullOrEmpty(savePath))
                    {
                        await LoadLawXmlData(document.LawId, savePath);
                        await _lawService.CreatePhaseLaw(document.LawId);
                    }

                }
                else
                {
                    lawIds.Add(document.LawId);
                }
            }
            else
            {
                lawIds.Add(document.LawId);
            }
        }
        isLoading = false;
        StateHasChanged();
    }


    protected async Task LoadLawXmlData(Guid lawId, string path)
    {
        var law = await _context.Laws.FindAsync(lawId);
        XDocument xDocument = XDocument.Load(path);
        var root = xDocument.Root;
        await ProcessElement(root!, null, 0, law);
      //  System.IO.File.Delete(path);
    }



    public static int ExtractFirstNumber(string text)
    {
        var match = Regex.Match(text, @"\d+");
        return match.Success && int.TryParse(match.Value, out int result) ? result : 0;
    }


    protected async Task ProcessElement(XElement element, Guid? idParent, int order, Law law)
    {
        if (element.HasAttributes)
        {
            string label = element.FirstAttribute?.Value ?? string.Empty;
            string content = element.FirstNode?.ToString().Replace("&lt;", "<").Replace("&gt;", ">") ?? string.Empty;

            if (!content.StartsWith("<p"))
                content = string.Empty;

            int number = ExtractFirstNumber(label);

            string patternBold = @$"<p[^>]*?>\s*<b>المادة<\/b>\s*<b>({number}|الأولى|الثانية|الثالثة|الرابعة|الخامسة|السادسة|السابعة|الثامنة|التاسعة|العاشرة)<\/b>\s*<\/p>\s*";

            string patternText = @$"<p[^>]*?>\s*المادة\s+({number}|الأولى|الثانية|الثالثة|الرابعة|الخامسة|السادسة|السابعة|الثامنة|التاسعة|العاشرة)\s*<\/p>\s*";

            content = Regex.Replace(content, patternBold, "", RegexOptions.IgnoreCase | RegexOptions.Multiline);
            content = Regex.Replace(content, patternText, "", RegexOptions.IgnoreCase | RegexOptions.Multiline);

            string nodeType = element.Attribute("type")?.Value ?? string.Empty;

            Guid nodeId = await BuildNodeFromXmlAsync(
                law,
                idParent,
                order,
                label,
                content.Replace("style=\"direction: rtl; text-align: right;\"", string.Empty),
                nodeType
            );

            int childOrder = 1;
            foreach (XElement child in element.Elements())
            {
                await ProcessElement(child, nodeId, childOrder++, law);
            }
        }
    }

    public static bool IsSectionNode(string nodeType)
    {
        var sectionTypes = new[] { "الجزء", "الباب", "القسم", "العنوان" };
        return sectionTypes.Contains(nodeType);
    }


    private async Task<Guid> BuildNodeFromXmlAsync(Law law, Guid? parentNodeId, int order, string label, string content, string nodeType)
    {
        try
        {
            var phaseId = Guid.Parse("487EB5EA-8A1E-4D2A-B276-08DB13F5E309");
            Guid createdBy = Guid.Parse("045B070A-BB24-4033-B29F-77B2ED2DE140");
            var isSection = IsSectionNode(nodeType);

            Guid typeId = await RetrieveNodeTypeId(nodeType);
            var node = new CreateNodeVm
            {
                Label = typeId == Guid.Parse("8A194C79-B6B3-4CDA-67BD-08DA90C2D28B") ? law.Label : label,
                LawId = law.Id,
                TypeId = typeId,
                PhaseLawId = phaseId,
                Content = isSection ? string.Empty : content.Replace("&lt;", "<").Replace("&gt;", ">"),
                ParentNodeId = parentNodeId,
                CreatedBy = createdBy,
                Order = order,
                OriginalContent = string.Empty,
                Number = isSection ? GetNumberFromLabel(label) : ExtractFirstNumber(label) == 0 ? GetNodeNumberFromLabel(label) : ExtractFirstNumber(label),
                Bis = GetBis(label)
            };

            var createdNode = await _nodeService.CreateNode(node);
            return createdNode.Id;
        }
        catch (Exception ex)
        {
            throw;
        }
    }


    private async Task<Guid> RetrieveNodeTypeId(string nodeTypelabel)
    {
        if (nodeTypelabel == "text" || nodeTypelabel == "مقترح قانون" || nodeTypelabel == "مشروع قانون")
        {
            return Guid.Parse("8A194C79-B6B3-4CDA-67BD-08DA90C2D28B");
        }
        var nodeType = await _nodeService.RetrieveNodeTypeId(nodeTypelabel);
        return nodeType;
    }

    protected int GetNodeNumberFromLabel(string label) => numberNodeMappings.FirstOrDefault(n => label.Contains(n.Key)).Value;

    public int GetNumberFromLabel(string label) => numberMappings.FirstOrDefault(n => label.Contains(n.Key)).Value;
    public int GetBis(string titre)
    {
        foreach (var phrase in repetitionPhrases)
        {
            if (titre.Contains(phrase.Key))
            {
                return phrase.Value;
            }
        }
        return 0;
    }


}
