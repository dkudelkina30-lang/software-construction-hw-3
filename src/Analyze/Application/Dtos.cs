namespace Analyze.Application;

public record AnalyzeRequest(Guid FileId);

public record CheckView(string Rule, bool Passed, string Message);

public record ReportView(
    Guid Id,
    Guid FileId,
    string StudentName,
    string AssignmentId,
    string FileName,
    bool Success,
    string Status,
    string Summary,
    List<CheckView> Checks,
    DateTime CreatedAt);
