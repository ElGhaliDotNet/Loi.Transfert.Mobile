using LoiTransfert.Dtos;
using static System.Net.WebRequestMethods;

namespace LoiTransfert.Services;

public interface ISendLawService
{
    Task<bool> SendLawAsync(PlfVM plf);
}
