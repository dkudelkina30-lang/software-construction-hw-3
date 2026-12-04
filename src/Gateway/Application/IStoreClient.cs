using Gateway.Domain;

namespace Gateway.Application;

public interface IStoreClient
{
    Task<FileInfoDto> UploadAsync(SubmissionInfo info, Stream content);
    Task<FileInfoDto> GetInfoAsync(Guid fileId);
    Task<FileContentDto> DownloadAsync(Guid fileId);
    Task<List<FileInfoDto>> ListAsync(string? assignmentId);
}
