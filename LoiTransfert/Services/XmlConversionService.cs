namespace LoiTransfert.Services;

public class XmlConversionService
{
    private readonly HttpClient _httpClient;

    public XmlConversionService(IHttpClientFactory clientFactory)
    {
        _httpClient = clientFactory.CreateClient("ApiXml");
    }

    public async Task<byte[]?> ConvertContentToXmlAsync(MultipartFormDataContent content)
    {
        if (content == null)
        {
            return null;
        }

        try
        {
            var response = await _httpClient.PostAsync(string.Empty, content);

            if (!response.IsSuccessStatusCode)
            {
                var errorText = await response.Content.ReadAsStringAsync();
                return null;
            }
            return await response.Content.ReadAsByteArrayAsync();
        }
        catch (Exception ex)
        {
            return null;
        }
    }
}
