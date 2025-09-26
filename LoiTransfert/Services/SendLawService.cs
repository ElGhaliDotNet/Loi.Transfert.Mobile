using LoiTransfert.Dtos;

namespace LoiTransfert.Services;

public class SendLawService : ISendLawService
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly HttpClient _http;
    private readonly ILogger<SendLawService> _logger;


    public SendLawService(IHttpClientFactory httpClientFactory, ILogger<SendLawService> logger)
    {
        _httpClientFactory = httpClientFactory;
        _http = _httpClientFactory.CreateClient("UriBase");
        _logger = logger;
    }

    public async Task<bool> SendLawAsync(PlfVM plf)
    {
        try
        {
            var response = await _http.PostAsJsonAsync("Noeuds/SendTexteLoi", plf);
            if (response.IsSuccessStatusCode)
            {
                _logger.LogInformation("Law sent successfully.");
                return true;
            }
            else
            {
                var errorMessage = await response.Content.ReadAsStringAsync();
                _logger.LogError($"Failed to send law. Status Code: {response.StatusCode}, Error: {errorMessage}");
                return false;
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while sending the law.");
            return false;
        }
    }
}