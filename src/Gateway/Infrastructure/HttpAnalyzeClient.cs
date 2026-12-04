using Gateway.Application;

namespace Gateway.Infrastructure;

public class HttpAnalyzeClient : IAnalyzeClient
{
    private const string Service = "Analyze Service";

    private readonly HttpClient _client;

    public HttpAnalyzeClient(HttpClient client)
    {
        _client = client;
    }

    public async Task<ReportDto> AnalyzeAsync(Guid fileId)
    {
        var response = await DownstreamHttp.SendAsync(() => _client.PostAsJsonAsync("/reports", new { fileId }), Service);
        return await DownstreamHttp.ReadAsync<ReportDto>(response, Service);
    }

    public async Task<ReportDto> GetReportAsync(Guid reportId)
    {
        var response = await DownstreamHttp.SendAsync(() => _client.GetAsync($"/reports/{reportId}"), Service);
        return await DownstreamHttp.ReadAsync<ReportDto>(response, Service);
    }

    public async Task<ReportDto> GetLatestForFileAsync(Guid fileId)
    {
        var response = await DownstreamHttp.SendAsync(() => _client.GetAsync($"/files/{fileId}/report"), Service);
        return await DownstreamHttp.ReadAsync<ReportDto>(response, Service);
    }

    public async Task<List<ReportDto>> GetByAssignmentAsync(string assignmentId)
    {
        var response = await DownstreamHttp.SendAsync(() => _client.GetAsync($"/assignments/{Uri.EscapeDataString(assignmentId)}/reports"), Service);
        return await DownstreamHttp.ReadAsync<List<ReportDto>>(response, Service);
    }
}
