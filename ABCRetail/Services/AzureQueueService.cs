using System.Text.Json;
using Azure.Storage.Queues;

namespace ABCRetail.Services
{
    public class AzureQueueService
    {
        private readonly string _connectionString;

        public AzureQueueService(string connectionString)
        {
            _connectionString = connectionString ?? throw new ArgumentNullException(nameof(connectionString));
        }

        private QueueClient GetQueueClient(string queueName)
        {
            if (string.IsNullOrWhiteSpace(queueName))
                throw new ArgumentException("Queue name must be provided.", nameof(queueName));

            var client = new QueueClient(_connectionString, queueName);
            client.CreateIfNotExists();
            return client;
        }

        public async Task SendMessageAsync<T>(string queueName, T message)
        {
            var client = GetQueueClient(queueName);
            if (await client.ExistsAsync())
            {
                string payload = JsonSerializer.Serialize(message);
                // Align with WebToQueue: base64 the JSON
                await client.SendMessageAsync(Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(payload)));
            }
        }
    }
}
