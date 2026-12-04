namespace Store.Application;

public interface IFileContentStorage
{
    void Save(Guid id, Stream content);
    Stream Open(Guid id);
    bool Exists(Guid id);
}
