namespace ABCRetail.Models
{
    // A lightweight view model representing a file in the Azure File Share.
    public class FileItem
    {
        public string Name { get; set; } = string.Empty;
        public long SizeBytes { get; set; }
        public string DownloadUrl { get; set; } = string.Empty;
    }
}
