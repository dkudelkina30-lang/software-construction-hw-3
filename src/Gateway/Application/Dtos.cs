namespace Gateway.Application;

public record FileInfoDto(Guid Id, string StudentName, string AssignmentId, string FileName, long Size, DateTime UploadedAt);

public record FileContentDto(string FileName, byte[] Content);

public record CheckDto(string Rule, bool Passed, string Message);

public record ReportDto(
    Guid Id,
    Guid FileId,
    string StudentName,
    string AssignmentId,
    string FileName,
    bool Success,
    string Status,
    string Summary,
    List<CheckDto> Checks,
    DateTime CreatedAt);

public record SubmissionResult(
    Guid FileId,
    Guid ReportId,
    string StudentName,
    string AssignmentId,
    string FileName,
    DateTime UploadedAt,
    string Status,
    bool Success,
    string Summary);

public record StudentResultDto(string StudentName, int Attempts, string LastStatus, DateTime LastAttemptAt);

public record AssignmentSummaryDto(string AssignmentId, int TotalSubmissions, int Successful, int Failed, List<StudentResultDto> Students);
