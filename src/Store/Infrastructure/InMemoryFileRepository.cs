using Store.Domain;

namespace Store.Infrastructure;

public class InMemoryFileRepository : IFileRepository
{
    private readonly List<StoredFile> _files = new();
    private readonly object _lock = new();

    public void Add(StoredFile file)
    {
        lock (_lock)
        {
            _files.Add(file);
        }
    }

    public StoredFile? GetById(Guid id)
    {
        lock (_lock)
        {
            return _files.FirstOrDefault(f => f.Id == id);
        }
    }

    public List<StoredFile> GetAll()
    {
        lock (_lock)
        {
            return _files.ToList();
        }
    }
}
