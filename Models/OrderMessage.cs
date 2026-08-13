namespace ABCRetail.Models
{
    // Represents a JSON message that is pushed onto / read from the
    // "order-processing" Azure Queue.
    public class OrderMessage
    {
        public string OrderId { get; set; } = Guid.NewGuid().ToString("N")[..8].ToUpper();
        public string ImageName { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public string Status { get; set; } = "Processing order";
        public DateTimeOffset CreatedOn { get; set; } = DateTimeOffset.UtcNow;

        // Populated only when the message is read back from the queue, so it
        // can be deleted / marked complete.
        public string? MessageId { get; set; }
        public string? PopReceipt { get; set; }
    }
}
