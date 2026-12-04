namespace Store.Domain;

public class StoredFile
{
    public Guid Id { get; }
    public string StudentName { get; }
    public string AssignmentId { get; }
    public string FileName { get; }
    public long Size { get; }
    public DateTime UploadedAt { get; }

    public StoredFile(string studentName, string assignmentId, string fileName, long size)
    {
        if (string.IsNullOrWhiteSpace(studentName))
        {
            throw new DomainException("Имя студента не может быть пустым");
        }

        if (string.IsNullOrWhiteSpace(assignmentId))
        {
            throw new DomainException("Задание не указано");
        }

        if (string.IsNullOrWhiteSpace(fileName))
        {
            throw new DomainException("Имя файла не может быть пустым");
        }

        Id = Guid.NewGuid();
        StudentName = studentName.Trim();
        AssignmentId = assignmentId.Trim();
        FileName = Path.GetFileName(fileName.Trim());
        Size = size;
        UploadedAt = DateTime.UtcNow;
    }
}

public record FileSizeLimit
{
    public long MaxBytes { get; }

    public FileSizeLimit(long maxBytes)
    {
        if (maxBytes <= 0)
        {
            throw new DomainException("Лимит размера файла должен быть больше нуля");
        }

        MaxBytes = maxBytes;
    }

    public void Check(long size)
    {
        if (size > MaxBytes)
        {
            throw new DomainException($"Файл больше допустимого размера ({MaxBytes / 1024 / 1024} МБ)");
        }
    }
}
