using ABCRetail.Models;

namespace ABCRetail.Services
{
    public interface IFileStorageService
    {
        Task<IEnumerable<FileItem>> ListAsync();
        Task UploadAsync(Stream content, string fileName);
        Task<Stream?> DownloadAsync(string fileName);
        Task DeleteAsync(string fileName);
    }
}
