using Analyze.Domain;

namespace Analyze.Infrastructure;

public class InMemoryReportRepository : IReportRepository
{
    private readonly List<BuildReport> _reports = new();
    private readonly object _lock = new();

    public void Add(BuildReport report)
    {
        lock (_lock)
        {
            _reports.Add(report);
        }
    }

    public BuildReport? GetById(Guid id)
    {
        lock (_lock)
        {
            return _reports.FirstOrDefault(r => r.Id == id);
        }
    }

    public BuildReport? GetLatestByFileId(Guid fileId)
    {
        lock (_lock)
        {
            return _reports.LastOrDefault(r => r.FileId == fileId);
        }
    }

    public List<BuildReport> GetByAssignment(string assignmentId)
    {
        lock (_lock)
        {
            return _reports.Where(r => r.AssignmentId == assignmentId).ToList();
        }
    }
}
