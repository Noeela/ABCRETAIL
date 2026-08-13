using System.Text.Json;
using ABCRetail.Models;
using Azure.Storage.Queues;

namespace ABCRetail.Services
{
    // Handles all Queue Storage interaction for the "order-processing" queue,
    // used to track order and inventory processing transactions.
    public class AzureQueueStorageService : IQueueStorageService
    {
        private readonly QueueClient _queueClient;

        public AzureQueueStorageService(string connectionString, string queueName)
        {
            _queueClient = new QueueClient(connectionString, queueName);
            _queueClient.CreateIfNotExists();
        }

        public async Task SendMessageAsync(OrderMessage message)
        {
            var json = JsonSerializer.Serialize(message);
            var bytes = System.Text.Encoding.UTF8.GetBytes(json);
            await _queueClient.SendMessageAsync(Convert.ToBase64String(bytes));
        }

        public async Task<IEnumerable<OrderMessage>> PeekMessagesAsync(int maxMessages = 20)
        {
            var results = new List<OrderMessage>();
            var response = await _queueClient.PeekMessagesAsync(Math.Min(maxMessages, 32));

            foreach (var msg in response.Value)
            {
                var json = System.Text.Encoding.UTF8.GetString(Convert.FromBase64String(msg.MessageText));
                var order = JsonSerializer.Deserialize<OrderMessage>(json);
                if (order != null)
                {
                    order.MessageId = msg.MessageId;
                    results.Add(order);
                }
            }
            return results;
        }

        public async Task<bool> CompleteNextMessageAsync()
        {
            var response = await _queueClient.ReceiveMessageAsync();
            if (response.Value == null) return false;

            await _queueClient.DeleteMessageAsync(response.Value.MessageId, response.Value.PopReceipt);
            return true;
        }
    }
}
