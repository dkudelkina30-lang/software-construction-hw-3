using Microsoft.AspNetCore.Mvc;
using Store.Application;
using Store.Domain;
using Store.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

string dataDir = builder.Configuration["DATA_DIR"] ?? Path.Combine(AppContext.BaseDirectory, "data");
long maxMb = long.Parse(builder.Configuration["MAX_FILE_MB"] ?? "20");

builder.Services.AddSingleton<IFileRepository, InMemoryFileRepository>();
builder.Services.AddSingleton<IFileContentStorage>(_ => new DiskFileContentStorage(Path.Combine(dataDir, "content")));
builder.Services.AddSingleton(new FileSizeLimit(maxMb * 1024 * 1024));
builder.Services.AddSingleton<FileService>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c => c.SwaggerDoc("v1", new() { Title = "VyshBuild Store Service", Version = "v1" }));

var app = builder.Build();

app.UseMiddleware<ErrorHandlingMiddleware>();
app.UseSwagger();
app.UseSwaggerUI();

app.MapPost("/files", ([FromForm] string studentName, [FromForm] string assignmentId, IFormFile file, FileService service) =>
{
    using var stream = file.OpenReadStream();
    var saved = service.Upload(studentName, assignmentId, file.FileName, file.Length, stream);
    return Results.Created($"/files/{saved.Id}", saved);
})
.DisableAntiforgery()
.WithTags("Files")
.WithSummary("Сохранить файл сдачи и метаданные");

app.MapGet("/files", (string? assignmentId, FileService service) => Results.Ok(service.GetAll(assignmentId)))
    .WithTags("Files")
    .WithSummary("Список сохранённых файлов, можно отфильтровать по заданию");

app.MapGet("/files/{id:guid}", (Guid id, FileService service) => Results.Ok(service.GetInfo(id)))
    .WithTags("Files")
    .WithSummary("Метаданные файла");

app.MapGet("/files/{id:guid}/content", (Guid id, FileService service) =>
{
    var (info, content) = service.Open(id);
    return Results.File(content, "application/octet-stream", info.FileName);
})
.WithTags("Files")
.WithSummary("Скачать содержимое файла");

app.MapGet("/health", () => Results.Ok(new { status = "ok", service = "store" })).WithTags("Health");

app.Run();
