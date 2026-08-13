using ABCRetail.Models;

namespace ABCRetail.Services
{
    public interface IQueueStorageService
    {
        Task SendMessageAsync(OrderMessage message);
        Task<IEnumerable<OrderMessage>> PeekMessagesAsync(int maxMessages = 20);
        Task<bool> CompleteNextMessageAsync();
    }
}
