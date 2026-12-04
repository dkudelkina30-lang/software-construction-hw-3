using System.Net;
using System.Text.Json;
using Analyze.Application;

namespace Analyze.Infrastructure;

public class StoreFileSource : IFileSource
{
    private static readonly JsonSerializerOptions Options = new() { PropertyNameCaseInsensitive = true };

    private readonly HttpClient _client;

    public StoreFileSource(HttpClient client)
    {
        _client = client;
    }

    public async Task<StoredFileData> GetAsync(Guid fileId)
    {
        var infoResponse = await SendAsync($"/files/{fileId}");
        var info = JsonSerializer.Deserialize<StoreFileInfo>(await infoResponse.Content.ReadAsStringAsync(), Options);

        if (info == null)
        {
            throw new ExternalServiceException(StatusCodes.Status502BadGateway, "Store Service вернул пустой ответ");
        }

        var contentResponse = await SendAsync($"/files/{fileId}/content");
        byte[] content = await contentResponse.Content.ReadAsByteArrayAsync();

        return new StoredFileData(info.Id, info.StudentName, info.AssignmentId, info.FileName, content);
    }

    private async Task<HttpResponseMessage> SendAsync(string url)
    {
        var response = await _client.GetAsync(url);

        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            throw new NotFoundException("Файл не найден в Store Service");
        }

        if (!response.IsSuccessStatusCode)
        {
            throw new ExternalServiceException(StatusCodes.Status502BadGateway, $"Store Service вернул ошибку {(int)response.StatusCode}");
        }

        return response;
    }

    private record StoreFileInfo(Guid Id, string StudentName, string AssignmentId, string FileName, long Size, DateTime UploadedAt);
}
