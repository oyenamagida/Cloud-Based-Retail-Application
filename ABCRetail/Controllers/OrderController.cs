using ABCRetail.Models;
using ABCRetail.Services;
using Azure;
using Azure.Data.Tables;
using Azure.Storage.Blobs;
using Microsoft.AspNetCore.Mvc;

namespace ABCRetail.Controllers
{
    public class OrderController : Controller
    {
        private readonly TableClient _tableClient;

        public OrderController(TableServiceClient tableService, IConfiguration config)
        {
            _tableClient = tableService.GetTableClient(config["AzureStorage:Tables:Orders"]);
        }
        public async Task<IActionResult> Index()
        {
            var orders = new List<Order>();
            await foreach (var order in _tableClient.QueryAsync<Order>())
            {
                orders.Add(order);
            }
            return View(orders);
        }
        [HttpGet]
        public async Task<IActionResult> Edit(string partitionKey, string rowKey)
        {
            var order = await _tableClient.GetEntityAsync<Order>(partitionKey, rowKey);
            return View(order.Value);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Order order)
        {
            if (!ModelState.IsValid)
                return View(order);

            var existingorder = (await _tableClient.GetEntityAsync<Order>(order.PartitionKey, order.RowKey)).Value;

            existingorder.OrderStatus = order.OrderStatus;

            await _tableClient.UpdateEntityAsync(existingorder, ETag.All, TableUpdateMode.Replace);

            return RedirectToAction(nameof(Index));
        }
    }
}
