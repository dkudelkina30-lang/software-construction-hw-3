namespace Analyze.Domain;

public enum BuildStatus
{
    Success,
    Failed
}

public record CheckResult(string Rule, bool Passed, string Message);

public class BuildReport
{
    public Guid Id { get; }
    public Guid FileId { get; }
    public string StudentName { get; }
    public string AssignmentId { get; }
    public string FileName { get; }
    public List<CheckResult> Checks { get; }
    public DateTime CreatedAt { get; }

    public BuildStatus Status => Checks.All(c => c.Passed) ? BuildStatus.Success : BuildStatus.Failed;

    public BuildReport(Guid fileId, string studentName, string assignmentId, string fileName, List<CheckResult> checks)
    {
        if (fileId == Guid.Empty)
        {
            throw new DomainException("Не указан файл для отчёта");
        }

        if (checks.Count == 0)
        {
            throw new DomainException("Отчёт без проверок невозможен");
        }

        Id = Guid.NewGuid();
        FileId = fileId;
        StudentName = studentName;
        AssignmentId = assignmentId;
        FileName = fileName;
        Checks = checks.ToList();
        CreatedAt = DateTime.UtcNow;
    }

    public string Summary()
    {
        int passed = Checks.Count(c => c.Passed);

        if (Status == BuildStatus.Success)
        {
            return $"Все проверки пройдены ({passed}/{Checks.Count})";
        }

        var failed = new List<string>();

        for (int idx = 0; idx < Checks.Count; idx++)
        {
            if (!Checks[idx].Passed)
            {
                failed.Add($"{Checks[idx].Rule}: {Checks[idx].Message}");
            }
        }

        return $"Пройдено {passed}/{Checks.Count}. " + string.Join("; ", failed);
    }
}
