namespace Gateway.Application;

public interface IAnalyzeClient
{
    Task<ReportDto> AnalyzeAsync(Guid fileId);
    Task<ReportDto> GetReportAsync(Guid reportId);
    Task<ReportDto> GetLatestForFileAsync(Guid fileId);
    Task<List<ReportDto>> GetByAssignmentAsync(string assignmentId);
}
