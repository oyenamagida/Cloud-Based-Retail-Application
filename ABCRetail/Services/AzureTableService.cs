using Azure.Data.Tables;
using ABCRetail.Models;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;

namespace ABCRetail.Services
{
    public class AzureTableService
    {
        private readonly TableServiceClient _tableServiceClient;
        private readonly string _customerTableName;
        private readonly string _productTableName;
        private readonly string _orderTableName;
        private readonly string _orderItemTableName;

        public AzureTableService(IConfiguration config)
        {
            _tableServiceClient = new TableServiceClient(config["AzureStorage:ConnectionString"]);

            _customerTableName = config["AzureStorage:Tables:Customers"];
            _productTableName = config["AzureStorage:Tables:Products"];
            _orderTableName = config["AzureStorage:Tables:Orders"];
            _orderItemTableName = config["AzureStorage:Tables:OrderItems"];
        }

        // ---------------- Customers ----------------
        public async Task AddCustomerAsync(Customer customer)
        {
            var tableClient = _tableServiceClient.GetTableClient(_customerTableName);
            await tableClient.CreateIfNotExistsAsync();
            await tableClient.AddEntityAsync(customer);
        }

        public async Task<List<Customer>> GetCustomersAsync()
        {
            var tableClient = _tableServiceClient.GetTableClient(_customerTableName);
            return await tableClient.QueryAsync<Customer>(c => c.PartitionKey == "customer").ToListAsync();
        }

        // ---------------- Products ----------------
        public async Task AddProductAsync(Product product)
        {
            var tableClient = _tableServiceClient.GetTableClient(_productTableName);
            await tableClient.CreateIfNotExistsAsync();
            await tableClient.AddEntityAsync(product);
        }

        public async Task<Product> GetProductAsync(string productId)
        {
            var tableClient = _tableServiceClient.GetTableClient(_productTableName);
            return await tableClient.GetEntityAsync<Product>("product", productId);
        }

        public async Task<List<Product>> GetAllProductsAsync()
        {
            var tableClient = _tableServiceClient.GetTableClient(_productTableName);
            return await tableClient.QueryAsync<Product>(
             p => p.PartitionKey == "product"
            ).ToListAsync();
        }

        // ---------------- Orders ----------------
        public async Task AddOrderAsync(Order order)
        {
            var tableClient = _tableServiceClient.GetTableClient(_orderTableName);
            await tableClient.CreateIfNotExistsAsync();
            await tableClient.AddEntityAsync(order);
        }

        public async Task<Order> GetOrderAsync(string orderId)
        {
            var tableClient = _tableServiceClient.GetTableClient(_orderTableName);
            return await tableClient.GetEntityAsync<Order>("order", orderId);
        }

        public async Task<List<Order>> GetOrdersByCustomerAsync(string email)
        {
            var tableClient = _tableServiceClient.GetTableClient(_orderTableName);
            return await tableClient.QueryAsync<Order>(
                o => o.PartitionKey == "order" && o.BuyerEmail == email
            ).ToListAsync();
        }

        // ---------------- OrderItems ----------------
        public async Task AddOrderItemAsync(OrderItem orderItem)
        {
            var tableClient = _tableServiceClient.GetTableClient(_orderItemTableName);
            await tableClient.CreateIfNotExistsAsync();
            await tableClient.AddEntityAsync(orderItem);
        }

        public async Task<List<OrderItem>> GetOrderItemsByOrderAsync(string orderId)
        {
            var tableClient = _tableServiceClient.GetTableClient(_orderItemTableName);
            return await tableClient.QueryAsync<OrderItem>(
                oi => oi.PartitionKey == orderId
            ).ToListAsync();
        }
    }
}
