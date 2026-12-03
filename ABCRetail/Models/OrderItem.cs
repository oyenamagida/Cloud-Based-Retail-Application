using System.ComponentModel.DataAnnotations.Schema;
using Azure;
using Azure.Data.Tables;

namespace ABCRetail.Models
{
    public class OrderItem : ITableEntity
    {

        public string PartitionKey { get; set; } = string.Empty;

        // RowKey is unique per item
        public string RowKey { get; set; } = Guid.NewGuid().ToString();

        public DateTimeOffset? Timestamp { get; set; }
        public ETag ETag { get; set; }

        
        public string OrderId { get; set; } = string.Empty; // Reference to the order
        public string ProductId { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public double UnitPrice { get; set; }

        // Computed property (not stored in table)
        [NotMapped]
        public double LineTotal => UnitPrice * Quantity;
    }
}
