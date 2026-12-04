namespace Store.Domain;

public interface IFileRepository
{
    void Add(StoredFile file);
    StoredFile? GetById(Guid id);
    List<StoredFile> GetAll();
}
