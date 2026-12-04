using Gateway.Domain;

namespace Gateway.Application;

public class SubmissionFacade
{
    private readonly IStoreClient _store;
    private readonly IAnalyzeClient _analyze;
    public SubmissionFacade(IStoreClient store, IAnalyzeClient analyze)
    {
        _store = store;
        _analyze = analyze;
    }

    public async Task<SubmissionResult> SubmitAsync(string? studentName, string? assignmentId, string? fileName, Stream content)
    {
        var info = new SubmissionInfo(studentName, assignmentId, fileName);
        var stored = await _store.UploadAsync(info, content);

        var report = await _analyze.AnalyzeAsync(stored.Id);

        return new SubmissionResult(
            stored.Id,
            report.Id,
            stored.StudentName,
            stored.AssignmentId,
            stored.FileName,
            stored.UploadedAt,
            report.Status,
            report.Success,
            report.Summary);
    }

    public Task<FileInfoDto> GetFileAsync(Guid fileId)
    {
        return _store.GetInfoAsync(fileId);
    }

    public Task<FileContentDto> DownloadAsync(Guid fileId)
    {
        return _store.DownloadAsync(fileId);
    }

    public Task<List<FileInfoDto>> ListFilesAsync(string? assignmentId)
    {
        return _store.ListAsync(assignmentId);
    }

    public Task<ReportDto> GetReportAsync(Guid reportId)
    {
        return _analyze.GetReportAsync(reportId);
    }

    public Task<ReportDto> GetReportForFileAsync(Guid fileId)
    {
        return _analyze.GetLatestForFileAsync(fileId);
    }

    public Task<List<ReportDto>> GetAssignmentReportsAsync(string assignmentId)
    {
        return _analyze.GetByAssignmentAsync(assignmentId);
    }

    public async Task<AssignmentSummaryDto> GetAssignmentSummaryAsync(string assignmentId)
    {
        var reports = await _analyze.GetByAssignmentAsync(assignmentId);
        var students = new List<StudentResultDto>();
        int successful = 0;

        for (int idx = 0; idx < reports.Count; idx++)
        {
            var report = reports[idx];
            int attempts = reports.Count(r => r.StudentName == report.StudentName);
            var last = reports.Last(r => r.StudentName == report.StudentName);

            if (last.Id != report.Id)
            {
                continue;
            }

            if (last.Success)
            {
                successful++;
            }

            students.Add(new StudentResultDto(last.StudentName, attempts, last.Status, last.CreatedAt));
        }

        return new AssignmentSummaryDto(assignmentId, reports.Count, successful, students.Count - successful, students);
    }
}
