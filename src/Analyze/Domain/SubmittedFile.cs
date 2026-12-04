namespace Analyze.Domain;

public record SubmittedFile
{
    public string FileName { get; }
    public byte[] Content { get; }

    public string Extension => Path.GetExtension(FileName).ToLowerInvariant();

    public SubmittedFile(string fileName, byte[] content)
    {
        if (string.IsNullOrWhiteSpace(fileName))
        {
            throw new DomainException("Имя файла не может быть пустым");
        }

        FileName = fileName.Trim();
        Content = content;
    }
}
