namespace ABCRetail.Models
{
    // A lightweight view model representing a blob in the media container.
    public class MediaItem
    {
        public string Name { get; set; } = string.Empty;
        public string Url { get; set; } = string.Empty;
        public long SizeBytes { get; set; }
        public DateTimeOffset? LastModified { get; set; }
        public string ContentType { get; set; } = string.Empty;
    }
}
