using Azure;
using Azure.Data.Tables;

namespace ABCRetail.Models
{
    // Represents a row in the "Products" Azure Table.
    public class Product : ITableEntity
    {
        public string PartitionKey { get; set; } = "Product";
        public string RowKey { get; set; } = Guid.NewGuid().ToString();

        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public double Price { get; set; }
        public int StockQuantity { get; set; }
        public string Category { get; set; } = string.Empty;

        // File name of the associated image stored in Blob Storage (optional).
        public string? ImageBlobName { get; set; }

        public DateTimeOffset? Timestamp { get; set; }
        public ETag ETag { get; set; }
    }
}
