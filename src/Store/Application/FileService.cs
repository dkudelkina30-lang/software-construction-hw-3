using Store.Domain;

namespace Store.Application;

public class FileService
{
    private readonly IFileRepository _files;
    private readonly IFileContentStorage _storage;
    private readonly FileSizeLimit _limit;

    public FileService(IFileRepository files, IFileContentStorage storage, FileSizeLimit limit)
    {
        _files = files;
        _storage = storage;
        _limit = limit;
    }

    public StoredFileView Upload(string studentName, string assignmentId, string fileName, long size, Stream content)
    {
        _limit.Check(size);
        var file = new StoredFile(studentName, assignmentId, fileName, size);
        _storage.Save(file.Id, content);
        _files.Add(file);
        return ToView(file);
    }

    public StoredFileView GetInfo(Guid id)
    {
        return ToView(Find(id));
    }

    public (StoredFileView Info, Stream Content) Open(Guid id)
    {
        var file = Find(id);

        if (!_storage.Exists(id))
        {
            throw new NotFoundException("Содержимое файла не найдено в хранилище");
        }

        return (ToView(file), _storage.Open(id));
    }

    public List<StoredFileView> GetAll(string? assignmentId)
    {
        var result = new List<StoredFileView>();
        var all = _files.GetAll();

        for (int idx = 0; idx < all.Count; idx++)
        {
            if (string.IsNullOrWhiteSpace(assignmentId) || all[idx].AssignmentId == assignmentId.Trim())
            {
                result.Add(ToView(all[idx]));
            }
        }

        return result;
    }

    private StoredFile Find(Guid id)
    {
        var file = _files.GetById(id);

        if (file == null)
        {
            throw new NotFoundException("Файл не найден");
        }

        return file;
    }

    private static StoredFileView ToView(StoredFile f)
    {
        return new StoredFileView(f.Id, f.StudentName, f.AssignmentId, f.FileName, f.Size, f.UploadedAt);
    }
}
