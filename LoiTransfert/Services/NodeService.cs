using LoiTransfert.Data;
using LoiTransfert.Dtos;
using LoiTransfert.Models;
using LoiTransfert.Vms;
using Microsoft.EntityFrameworkCore;
using System.Text;

namespace LoiTransfert.Services;

public class NodeService(ApplicationDbContext _db) : INode
{
    public async Task<PlfVM> getPlfNodes(Guid LawId, Guid PhaseId)
    {
        var law = await _db.Laws.FindAsync(LawId);
        PlfVM plf = new();
        plf.TitreAr = law!.Label;

        var nodes = await GetFlatNodes(LawId, PhaseId, null);
        List<PlfNoeudVm> plfNodes = new();
        foreach (var node in nodes)
        {
            PlfNoeudVm plfNoeud = new();
            plfNoeud.Id = node.Id;
            plfNoeud.NoeudParentId = node.ParentNodeId;
            plfNoeud.TitreAr = await GetNodeLabel(node);

            plfNoeud.ContenuOriginalAr = node.Type.ContentType != "douaneTable" ? node.Content : generateHtmlFromJsonDtat(ReadJsonString(node.Content));
            plfNodes.Add(plfNoeud);
        }
        plf.NoeudsVMs = plfNodes;
        return plf;
    }


    public async Task<List<Node>> GetFlatNodes(Guid LawId, Guid PhaseLawId, Node? pNode)
    {

        List<Node> nodes = new();
        List<Node> nodes_ = new();
        if (pNode == null)
        {
            nodes = await _db.Nodes
                    .AsNoTracking()
                    .AsSplitQuery()
                    .Include(n => n.Law)
                    .Include(n => n.Type)
                    .Where(n => (n.LawId == LawId) && (n.ParentNodeId == null) && (n.PhaseLawId == PhaseLawId) && (!n.IsDeleted))
                    .OrderBy(n => n.Order)
                    .ToListAsync();
        }
        else
        {
            nodes = await _db.Nodes
                    .AsNoTracking()
                    .AsSingleQuery()
                    .Include(n => n.Law)
                    .Include(n => n.Type)
                    .Where(node => (node.ParentNodeId == pNode.Id) && (node.PhaseLawId == PhaseLawId) && (!node.IsDeleted))
                    .OrderBy(n => n.Order)
                    .ToListAsync();
        }
        if (pNode is not null)
            nodes_.Add(pNode);
        foreach (var node in nodes)
        {
            nodes_.AddRange(await GetFlatNodes(LawId, PhaseLawId, node));
        }
        return nodes_;
    }

    public async Task<string> GetNodeLabel(Node node)
    {
        var nodeType = await _db.NodeTypes.FirstOrDefaultAsync(t => t.Id == node.TypeId);
        return node.Law.Category.ToUpper() == "PLF" ? GetLabel(nodeType!.Label, node.Number, node.Label, node.Bis) : node.Label;
    }


    public Root ReadJsonString(string stringJson)
    {
        Root root = new();
        root = System.Text.Json.JsonSerializer.Deserialize<Root>(stringJson)!;
        return root;
    }
    public string generateHtmlFromJsonDtat(Root root)
    {
        StringBuilder stringBuilder = new StringBuilder();
        stringBuilder.Append("<style> .json-table, th, td {border: 1px solid #ddd;border-collapse: collapse;}table th{background-color: #ececec}</style><table class='json-table'>");
        stringBuilder.Append("<tr>");
        stringBuilder.Append("<th colspan='5' style='max-width:20%;vertical-align:middle;padding:10px text-align:center !important;'></th>");
        stringBuilder.Append("<th style='width:50%;vertical-align:middle;text-align:center !important;padding:10px'>اسم</th>");
        stringBuilder.Append("<th style='width:10%;vertical-align:middle;text-align:center !important;padding:10px'>الرسم</th>");
        stringBuilder.Append("<th style='width:10%;vertical-align:middle;text-align:center !important;padding:10px>الوحدة</th>");
        stringBuilder.Append("<th style='width:10%;vertical-align:middle;text-align:center !important;padding:10px'>الوحدة التكميلية</th>");
        stringBuilder.Append("</tr>");
        foreach (var row in root.rows)
        {
            stringBuilder.Append($"<tr><td style='vertical-align:middle;text-align:center !important;padding:5px'>{row.nomenclature_level_1}</td>");
            stringBuilder.Append($"<td style='vertical-align:middle;text-align:center !important;padding:5px'>{row.nomenclature_level_2}</td>");
            stringBuilder.Append($"<td style='vertical-align:middle;text-align:center !important;padding:5px'>{row.nomenclature_level_3}</td>");
            stringBuilder.Append($"<td style='vertical-align:middle;text-align:center !important;padding:5px'>{row.nomenclature_level_4}</td>");
            stringBuilder.Append($"<td style='vertical-align:middle;text-align:center !important;padding:5px'>{row.nomenclature_level_5}</td>");
            stringBuilder.Append($"<td style='vertical-align:middle;text-align:center !important;padding:5px'>{row.designation}</td>");
            stringBuilder.Append($"<td style='vertical-align:middle;text-align:center !important;padding:5px'>{row.tarif}</td>");
            stringBuilder.Append($"<td style='vertical-align:middle;text-align:center !important;padding:5px'>{row.unit}</td>");
            stringBuilder.Append($"<td style='vertical-align:middle;text-align:center !important;padding:5px'>{row.unit_complementary}</td></tr>");
        }
        stringBuilder.Append("</table>");
        return stringBuilder.ToString();
    }


    public static Dictionary<string, string> nodeTypes = new()
    {
        {"Law", "قانون"},
        {"Branch", "الفرع"},
        {"ArticleMitier", "مادة وظيفية"},
        {"Clause", "البند"},
        {"Anexxe", "الملحق"},
        {"Subject", "المادة"},
        {"Title", "عنوان"},
        {"Door", "الباب"},
        {"Paragraph", "الفقرة"},
        {"Section", "الجزء"},
        {"Chapitre", "فصل"},
        {"Book", "الكتــاب"},
        {"Division", "القسـم"},
        {"DivisionChild", "القسم الفرعي"},
        {"ListTarifaireDouanes", "جدول التعريفة الجمركية"}
    };

    public static string GetLabel(string nodeTypeLabel, int number, string nodeLabel, int bis)
    {
        string trimmedLabel = nodeTypeLabel.Trim();

        var basicTypes = new HashSet<string>
        {
            nodeTypes["Section"],
            nodeTypes["Door"],
            nodeTypes["Paragraph"],
            nodeTypes["Branch"],
            nodeTypes["Subject"],
            nodeTypes["Clause"],
            nodeTypes["Title"],
            nodeTypes["Anexxe"],
            nodeTypes["ListTarifaireDouanes"]
        };

        var repeatedTypes = new HashSet<string>
        {
            nodeTypes["ArticleMitier"],
            nodeTypes["Book"],
            nodeTypes["Division"],
            nodeTypes["DivisionChild"],
            nodeTypes["Chapitre"]
        };

        string repeated = bis > 0 ? $"مكرر {bis}" : string.Empty;
        string label;

        if (basicTypes.Contains(trimmedLabel))
        {
            label = $"{trimmedLabel} {number} : {nodeLabel}";
        }
        else if (repeatedTypes.Contains(trimmedLabel))
        {
            label = $"{trimmedLabel} {number} {repeated} : {nodeLabel}";
        }
        else
        {
            label = nodeLabel;
        }

        return label.Trim().TrimEnd(':').Trim();
    }

    public async Task<NodeDto[]> GetRecursiveChildren(Node pnode, Guid? IdLaw, Guid? PhaseLawId, bool IsPlf)
    {
        try
        {
            Node[] nodes;

            var query = _db.Nodes
                 .AsNoTracking()
                 .AsSplitQuery()
                 .Include(n => n.Law)
                 .Include(n => n.Law.Statu)
                 .Where(n => !n.IsDeleted && n.PhaseLawId == PhaseLawId && n.Status == "EDITABLE");

            if (pnode == null)
                query = query.Where(n => n.LawId == IdLaw && n.ParentNodeId == null);
            else
                query = query.Where(n => n.ParentNodeId == pnode.Id);




            nodes = await query.OrderBy(n => n.Order).ToArrayAsync();

            List<NodeDto> nodesDtos = [];
            if (nodes.Length == 0)
            {
                return nodesDtos.ToArray();
            }
            foreach (var node in nodes)
            {

                NodeDto[] getChildren = await GetRecursiveChildren(node, null, PhaseLawId, IsPlf);

                nodesDtos.Add(new NodeDto
                {
                    Id = node.Id,
                    Label = IsPlf ? await GetNodeLabel(node) : string.IsNullOrWhiteSpace(node.Label) ? await GetNodeLabel(node) : node.Label,
                    Children = getChildren.ToList(),

                });
            }
            return nodesDtos.ToArray();
        }
        catch (Exception ex)
        {
            return [];
        }
    }

    public async Task<string> GetNodeContent(Guid nodeId)
    {
        var node = await _db.Nodes.FirstOrDefaultAsync(n => n.Id == nodeId);
        return node is not null ? node.Content : string.Empty;
    }

    public async Task<Guid> RetrieveNodeTypeId(string nodeType)
    {
        var typeNode = await _db.NodeTypes.FirstOrDefaultAsync(nt => nt.Label == nodeType);
        return typeNode is not null ? typeNode.Id : Guid.Empty;
    }

    public async Task<Node> CreateNode(CreateNodeVm model)
    {
        Node node = await setNode(model);
        node.Label = model.Label ?? string.Empty;
        node.Number = model.Number;
        node.Bis = model.Bis;
        node.Status = "EDITABLE";
        await _db.Nodes.AddAsync(node);
        await _db.SaveChangesAsync();
        return node;
    }

    private async Task<Node> setNode(CreateNodeVm model)
    {
        Node node = new();
        if (model.Number == 0)
        {
            var type = await _db.NodeTypes.FirstOrDefaultAsync(l => l.Id == model.TypeId);
            node.Label = type?.Label == "المادة" ? "مادة تمهيدية" : "باب تمهيدي";
        }
        else
        {
            node.Label = model.Label!;
        }
        node.TypeId = model.TypeId ?? Guid.Empty;
        node.Content = model.Content!;
        node.OriginalContent = model.OriginalContent!;
        node.PresentationNote = model.PresentationNote ?? string.Empty;
        node.Counter = 0;
        node.PhaseLawId = model.PhaseLawId ?? Guid.Empty;
        node.ParentNodeId = model.ParentNodeId;
        node.LawId = model.LawId;
        node.Checked = false;
        node.Number = model.Number;
        node.Bis = model.Bis;
        node.IsDeleted = false;
        node.CreatedBy = model.CreatedBy;
        node.CreationDate = DateTime.Now;
        node.Order = model.Order;
        return node;
    }
}