using System.ComponentModel.DataAnnotations;
using Azure;
using Azure.Data.Tables;



namespace ABCRetail.Models
{
    public class Product : ITableEntity
    {

        public string PartitionKey { get; set; } = "product";
        public string RowKey { get; set; } = Guid.NewGuid().ToString();
        public DateTimeOffset? Timestamp { get; set; }
        public ETag ETag { get; set; }

        [Required]
        public string Name { get; set; }

        public string Description { get; set; }

        [Required]
        public string Category { get; set; }
        
        [Required]
        [DataType(DataType.Currency)]
        public Double Price { get; set; }
        
        [Required]
        public int StockQuantity { get; set; }

        [Required]
        public string ImageUrl { get; set; }
    }
}
