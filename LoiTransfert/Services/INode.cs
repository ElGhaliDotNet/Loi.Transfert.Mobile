using LoiTransfert.Dtos;
using LoiTransfert.Models;
using LoiTransfert.Vms;

namespace LoiTransfert.Services;

public interface INode
{
    Task<PlfVM> getPlfNodes(Guid LawId, Guid PhaseId);
    Task<List<Node>> GetFlatNodes(Guid LawId, Guid PhaseLawId, Node? pNode);
    Task<NodeDto[]> GetRecursiveChildren(Node pnode, Guid? IdLaw, Guid? PhaseLawId, bool IsPlf);
    Task<string> GetNodeContent(Guid nodeId);
    Task<Guid> RetrieveNodeTypeId(string nodeType);
    Task<Node> CreateNode(CreateNodeVm model);
}
