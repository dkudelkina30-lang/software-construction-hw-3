namespace Analyze.Domain;

public interface IReportRepository
{
    void Add(BuildReport report);
    BuildReport? GetById(Guid id);
    BuildReport? GetLatestByFileId(Guid fileId);
    List<BuildReport> GetByAssignment(string assignmentId);
}
