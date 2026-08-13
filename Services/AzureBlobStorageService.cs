using ABCRetail.Models;
using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;

namespace ABCRetail.Services
{
    public class AzureBlobStorageService : IBlobStorageService
    {
        private readonly BlobContainerClient _containerClient;

        public AzureBlobStorageService(
            string connectionString,
            string containerName)
        {
            _containerClient = new BlobContainerClient(
                connectionString,
                containerName);

            _containerClient.CreateIfNotExists();
        }

        public async Task<IEnumerable<MediaItem>> ListAsync()
        {
            var items = new List<MediaItem>();

            await foreach (var blob in _containerClient.GetBlobsAsync())
            {
                items.Add(new MediaItem
                {
                    Name = blob.Name,
                    Url = _containerClient
                        .GetBlobClient(blob.Name)
                        .Uri
                        .ToString(),

                    SizeBytes = blob.Properties.ContentLength ?? 0,
                    LastModified = blob.Properties.LastModified,
                    ContentType = blob.Properties.ContentType
                        ?? "application/octet-stream"
                });
            }

            return items
                .OrderByDescending(i => i.LastModified)
                .ToList();
        }

        public async Task<string> UploadAsync(
            Stream content,
            string fileName,
            string contentType)
        {
            var uniqueName = $"{Guid.NewGuid():N}-{fileName}";

            var blobClient = _containerClient.GetBlobClient(uniqueName);

            await blobClient.UploadAsync(
                content,
                new BlobHttpHeaders
                {
                    ContentType = contentType
                });

            return uniqueName;
        }

        public async Task DeleteAsync(string blobName)
        {
            await _containerClient
                .GetBlobClient(blobName)
                .DeleteIfExistsAsync();
        }

        public string GetBlobUrl(string blobName)
        {
            return _containerClient
                .GetBlobClient(blobName)
                .Uri
                .ToString();
        }
    }
}