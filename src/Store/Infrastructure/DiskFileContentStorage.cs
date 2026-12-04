using Store.Application;

namespace Store.Infrastructure;

public class DiskFileContentStorage : IFileContentStorage
{
    private readonly string _root;

    public DiskFileContentStorage(string root)
    {
        _root = root;
        Directory.CreateDirectory(_root);
    }

    public void Save(Guid id, Stream content)
    {
        using var target = File.Create(PathFor(id));
        content.CopyTo(target);
    }

    public Stream Open(Guid id)
    {
        return File.OpenRead(PathFor(id));
    }

    public bool Exists(Guid id)
    {
        return File.Exists(PathFor(id));
    }

    private string PathFor(Guid id)
    {
        return Path.Combine(_root, id.ToString("N"));
    }
}
