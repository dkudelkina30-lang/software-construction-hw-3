using Gateway.Application;
using Gateway.Infrastructure;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

string storeUrl = builder.Configuration["STORE_URL"] ?? "http://localhost:5001";
string analyzeUrl = builder.Configuration["ANALYZE_URL"] ?? "http://localhost:5002";
int timeout = int.Parse(builder.Configuration["DOWNSTREAM_TIMEOUT_SECONDS"] ?? "10");

builder.Services.AddHttpClient<IStoreClient, HttpStoreClient>(c =>
{
    c.BaseAddress = new Uri(storeUrl);
    c.Timeout = TimeSpan.FromSeconds(timeout);
});

builder.Services.AddHttpClient<IAnalyzeClient, HttpAnalyzeClient>(c =>
{
    c.BaseAddress = new Uri(analyzeUrl);
    c.Timeout = TimeSpan.FromSeconds(timeout);
});

builder.Services.AddScoped<SubmissionFacade>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c => c.SwaggerDoc("v1", new() { Title = "VyshBuild API Gateway", Version = "v1", Description = "Единая точка входа: сдача работ, отчёты о сборке, визуализация" }));

var app = builder.Build();

app.UseMiddleware<ErrorHandlingMiddleware>();
app.UseSwagger();
app.UseSwaggerUI();

app.MapGet("/", () => Results.Redirect("/swagger")).ExcludeFromDescription();

app.MapPost("/submissions", async ([FromForm] string? studentName, [FromForm] string? assignmentId, IFormFile? file, SubmissionFacade facade) =>
{
    using var stream = file?.OpenReadStream() ?? Stream.Null;
    return Results.Ok(await facade.SubmitAsync(studentName, assignmentId, file?.FileName, stream));
})
.DisableAntiforgery()
.WithTags("Submissions")
.WithSummary("Сдать работу: файл сохраняется в Store, затем Analyze проверяет сборку");

app.MapGet("/submissions", async (string? assignmentId, SubmissionFacade facade) => Results.Ok(await facade.ListFilesAsync(assignmentId)))
    .WithTags("Submissions")
    .WithSummary("Список сданных файлов (можно по заданию)");

app.MapGet("/submissions/{fileId:guid}", async (Guid fileId, SubmissionFacade facade) => Results.Ok(await facade.GetFileAsync(fileId)))
    .WithTags("Submissions")
    .WithSummary("Метаданные сдачи");

app.MapGet("/submissions/{fileId:guid}/content", async (Guid fileId, SubmissionFacade facade) =>
{
    var file = await facade.DownloadAsync(fileId);
    return Results.File(file.Content, "application/octet-stream", file.FileName);
})
.WithTags("Submissions")
.WithSummary("Скачать сданный файл");

app.MapGet("/submissions/{fileId:guid}/report", async (Guid fileId, SubmissionFacade facade) => Results.Ok(await facade.GetReportForFileAsync(fileId)))
    .WithTags("Reports")
    .WithSummary("Последний отчёт по сдаче");

app.MapGet("/reports/{reportId:guid}", async (Guid reportId, SubmissionFacade facade) => Results.Ok(await facade.GetReportAsync(reportId)))
    .WithTags("Reports")
    .WithSummary("Отчёт по id");

app.MapGet("/assignments/{assignmentId}/reports", async (string assignmentId, SubmissionFacade facade) =>
    Results.Ok(await facade.GetAssignmentReportsAsync(assignmentId)))
    .WithTags("Reports")
    .WithSummary("Все отчёты по заданию");

app.MapGet("/assignments/{assignmentId}/summary", async (string assignmentId, SubmissionFacade facade) =>
    Results.Ok(await facade.GetAssignmentSummaryAsync(assignmentId)))
    .WithTags("Reports")
    .WithSummary("Сводка по заданию для преподавателя");

app.MapGet("/health", () => Results.Ok(new { status = "ok", service = "gateway" })).WithTags("Health");

app.Run();
