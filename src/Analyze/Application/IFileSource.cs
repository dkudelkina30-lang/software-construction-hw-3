namespace Analyze.Application;

public record StoredFileData(Guid Id, string StudentName, string AssignmentId, string FileName, byte[] Content);

public interface IFileSource
{
    Task<StoredFileData> GetAsync(Guid fileId);
}
