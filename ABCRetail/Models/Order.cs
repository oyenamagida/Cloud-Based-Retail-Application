using Azure;
using Azure.Data.Tables;

namespace ABCRetail.Models
{
    public class Order : ITableEntity
    {
        public string PartitionKey { get; set; } = "order";

        // RowKey is unique per order
        public string RowKey { get; set; } = Guid.NewGuid().ToString();

        public DateTimeOffset? Timestamp { get; set; }
        public ETag ETag { get; set; }

        // Order properties
        public string BuyerEmail { get; set; }
        public string BuyerName { get; set; } 
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public string OrderStatus { get; set; } = ("Processing");

        public required string DeliveryAddress { get; set; }
        public double Total { get; set; }
    
   

    }
}
