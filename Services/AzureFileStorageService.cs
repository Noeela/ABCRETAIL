using ABCRetail.Models;
using Azure.Storage.Files.Shares;

namespace ABCRetail.Services
{
    // Handles all Azure Files interaction for the "logs" file share,
    // used to store application/log files.
    public class AzureFileStorageService : IFileStorageService
    {
        private readonly ShareClient _shareClient;
        private readonly ShareDirectoryClient _rootDirectory;

        public AzureFileStorageService(string connectionString, string shareName)
        {
            _shareClient = new ShareClient(connectionString, shareName);
            _shareClient.CreateIfNotExists();
            _rootDirectory = _shareClient.GetRootDirectoryClient();
        }

        public async Task<IEnumerable<FileItem>> ListAsync()
        {
            var items = new List<FileItem>();
            await foreach (var item in _rootDirectory.GetFilesAndDirectoriesAsync())
            {
                if (item.IsDirectory) continue;

                var fileClient = _rootDirectory.GetFileClient(item.Name);
                items.Add(new FileItem
                {
                    Name = item.Name,
                    SizeBytes = item.FileSize ?? 0,
                    DownloadUrl = fileClient.Uri.ToString()
                });
            }
            return items.OrderBy(i => i.Name).ToList();
        }

        public async Task UploadAsync(Stream content, string fileName)
        {
            var fileClient = _rootDirectory.GetFileClient(fileName);

            using var memoryStream = new MemoryStream();
            await content.CopyToAsync(memoryStream);
            memoryStream.Position = 0;

            await fileClient.CreateAsync(memoryStream.Length);
            await fileClient.UploadRangeAsync(new Azure.HttpRange(0, memoryStream.Length), memoryStream);
        }

        public async Task<Stream?> DownloadAsync(string fileName)
        {
            var fileClient = _rootDirectory.GetFileClient(fileName);
            if (!await fileClient.ExistsAsync()) return null;

            var download = await fileClient.DownloadAsync();
            return download.Value.Content;
        }

        public async Task DeleteAsync(string fileName)
        {
            var fileClient = _rootDirectory.GetFileClient(fileName);
            await fileClient.DeleteIfExistsAsync();
        }
    }
}
