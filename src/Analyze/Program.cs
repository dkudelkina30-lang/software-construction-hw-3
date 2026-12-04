using Analyze.Application;
using Analyze.Domain;
using Analyze.Domain.Rules;
using Analyze.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

string storeUrl = builder.Configuration["STORE_URL"] ?? "http://localhost:5001";

builder.Services.AddHttpClient<IFileSource, StoreFileSource>(client =>
{
    client.BaseAddress = new Uri(storeUrl);
    client.Timeout = TimeSpan.FromSeconds(5);
});

builder.Services.AddSingleton<IReportRepository, InMemoryReportRepository>();

builder.Services.AddSingleton<IBuildRule, NotEmptyRule>();
builder.Services.AddSingleton<IBuildRule, ExtensionRule>();
builder.Services.AddSingleton<IBuildRule, ArchiveIntegrityRule>();
builder.Services.AddSingleton<IBuildRule, ProjectFileRule>();
builder.Services.AddSingleton<IBuildRule, SourceFilesRule>();
builder.Services.AddSingleton<IBuildRule, EntryPointRule>();
builder.Services.AddSingleton<BuildAnalyzer>();
builder.Services.AddScoped<AnalysisService>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c => c.SwaggerDoc("v1", new() { Title = "VyshBuild Analyze Service", Version = "v1" }));

var app = builder.Build();

app.UseMiddleware<ErrorHandlingMiddleware>();
app.UseSwagger();
app.UseSwaggerUI();

app.MapPost("/reports", async (AnalyzeRequest request, AnalysisService service) =>
{
    var report = await service.AnalyzeAsync(request.FileId);
    return Results.Created($"/reports/{report.Id}", report);
})
.WithTags("Reports")
.WithSummary("Проанализировать файл из Store и сохранить отчёт");

app.MapGet("/reports/{id:guid}", (Guid id, AnalysisService service) => Results.Ok(service.GetReport(id)))
    .WithTags("Reports")
    .WithSummary("Отчёт по id");

app.MapGet("/files/{fileId:guid}/report", (Guid fileId, AnalysisService service) => Results.Ok(service.GetLatestForFile(fileId)))
    .WithTags("Reports")
    .WithSummary("Последний отчёт по файлу");

app.MapGet("/assignments/{assignmentId}/reports", (string assignmentId, AnalysisService service) => Results.Ok(service.GetByAssignment(assignmentId)))
    .WithTags("Reports")
    .WithSummary("Все отчёты по заданию");

app.MapGet("/health", () => Results.Ok(new { status = "ok", service = "analyze" })).WithTags("Health");

app.Run();
