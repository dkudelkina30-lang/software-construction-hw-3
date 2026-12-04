namespace Store.Application;

public record StoredFileView(Guid Id, string StudentName, string AssignmentId, string FileName, long Size, DateTime UploadedAt);
