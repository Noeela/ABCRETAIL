using ABCRetail.Models;

namespace ABCRetail.Services
{
    public interface IBlobStorageService
    {
        Task<IEnumerable<MediaItem>> ListAsync();
        Task<string> UploadAsync(Stream content, string fileName, string contentType);
        Task DeleteAsync(string blobName);
        string GetBlobUrl(string blobName);
    }
}
