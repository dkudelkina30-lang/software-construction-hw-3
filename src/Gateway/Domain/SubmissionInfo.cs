namespace Gateway.Domain;

public record SubmissionInfo
{
    public string StudentName { get; }
    public string AssignmentId { get; }
    public string FileName { get; }

    public SubmissionInfo(string? studentName, string? assignmentId, string? fileName)
    {
        if (string.IsNullOrWhiteSpace(studentName))
        {
            throw new DomainException("Укажите имя студента");
        }

        if (string.IsNullOrWhiteSpace(assignmentId))
        {
            throw new DomainException("Укажите задание");
        }

        if (string.IsNullOrWhiteSpace(fileName))
        {
            throw new DomainException("Приложите файл");
        }

        StudentName = studentName.Trim();
        AssignmentId = assignmentId.Trim();
        FileName = Path.GetFileName(fileName.Trim());
    }
}
