using System.Net.Http.Headers;
using Gateway.Application;
using Gateway.Domain;

namespace Gateway.Infrastructure;

public class HttpStoreClient : IStoreClient
{
    private const string Service = "Store Service";

    private readonly HttpClient _client;

    public HttpStoreClient(HttpClient client)
    {
        _client = client;
    }

    public async Task<FileInfoDto> UploadAsync(SubmissionInfo info, Stream content)
    {
        using var form = new MultipartFormDataContent();
        form.Add(new StringContent(info.StudentName), "studentName");
        form.Add(new StringContent(info.AssignmentId), "assignmentId");

        var file = new StreamContent(content);
        file.Headers.ContentType = new MediaTypeHeaderValue("application/octet-stream");
        form.Add(file, "file", info.FileName);

        var response = await DownstreamHttp.SendAsync(() => _client.PostAsync("/files", form), Service);
        return await DownstreamHttp.ReadAsync<FileInfoDto>(response, Service);
    }

    public async Task<FileInfoDto> GetInfoAsync(Guid fileId)
    {
        var response = await DownstreamHttp.SendAsync(() => _client.GetAsync($"/files/{fileId}"), Service);
        return await DownstreamHttp.ReadAsync<FileInfoDto>(response, Service);
    }

    public async Task<FileContentDto> DownloadAsync(Guid fileId)
    {
        var info = await GetInfoAsync(fileId);
        var response = await DownstreamHttp.SendAsync(() => _client.GetAsync($"/files/{fileId}/content"), Service);
        return new FileContentDto(info.FileName, await response.Content.ReadAsByteArrayAsync());
    }

    public async Task<List<FileInfoDto>> ListAsync(string? assignmentId)
    {
        string url = string.IsNullOrWhiteSpace(assignmentId) ? "/files" : $"/files?assignmentId={Uri.EscapeDataString(assignmentId)}";
        var response = await DownstreamHttp.SendAsync(() => _client.GetAsync(url), Service);
        return await DownstreamHttp.ReadAsync<List<FileInfoDto>>(response, Service);
    }
}
