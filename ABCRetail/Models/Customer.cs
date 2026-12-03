using Azure;
using Azure.Data.Tables;

public class Customer : ITableEntity
{
    public string PartitionKey { get; set; } = "customer";
    public string RowKey { get; set; } = Guid.NewGuid().ToString();
    public DateTimeOffset? Timestamp { get; set; }
    public ETag ETag { get; set; }

    public string Email { get; set; }
    public string Name { get; set; }
    public string PhoneNumber { get; set; }
    
}