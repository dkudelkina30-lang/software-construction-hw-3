using Analyze.Domain;

namespace Analyze.Application;

public class AnalysisService
{
    private readonly IReportRepository _reports;
    private readonly BuildAnalyzer _analyzer;
    private readonly IFileSource _files;

    public AnalysisService(IReportRepository reports, BuildAnalyzer analyzer, IFileSource files)
    {
        _reports = reports;
        _analyzer = analyzer;
        _files = files;
    }

    public async Task<ReportView> AnalyzeAsync(Guid fileId)
    {
        if (fileId == Guid.Empty)
        {
            throw new DomainException("Не указан fileId");
        }

        var data = await _files.GetAsync(fileId);
        var checks = _analyzer.Analyze(new SubmittedFile(data.FileName, data.Content));
        var report = new BuildReport(data.Id, data.StudentName, data.AssignmentId, data.FileName, checks);
        _reports.Add(report);
        
        return ToView(report);
    }

    public ReportView GetReport(Guid id)
    {
        var report = _reports.GetById(id);

        if (report == null)
        {
            throw new NotFoundException("Отчёт не найден");
        }

        return ToView(report);
    }

    public ReportView GetLatestForFile(Guid fileId)
    {
        var report = _reports.GetLatestByFileId(fileId);

        if (report == null)
        {
            throw new NotFoundException("Для этого файла ещё нет отчёта");
        }

        return ToView(report);
    }

    public List<ReportView> GetByAssignment(string assignmentId)
    {
        var reports = _reports.GetByAssignment(assignmentId.Trim());
        var result = new List<ReportView>();

        for (int idx = 0; idx < reports.Count; idx++)
        {
            result.Add(ToView(reports[idx]));
        }

        return result;
    }

    private static ReportView ToView(BuildReport report)
    {
        var checks = new List<CheckView>();

        for (int idx = 0; idx < report.Checks.Count; idx++)
        {
            var c = report.Checks[idx];
            checks.Add(new CheckView(c.Rule, c.Passed, c.Message));
        }

        bool success = report.Status == BuildStatus.Success;

        return new ReportView(
            report.Id,
            report.FileId,
            report.StudentName,
            report.AssignmentId,
            report.FileName,
            success,
            success ? "Собралось" : "Не собралось",
            report.Summary(),
            checks,
            report.CreatedAt);
    }
}
