using Microsoft.AspNetCore.Mvc;
using ABCRetail.Services;
using Microsoft.Extensions.Configuration;

namespace ABCRetail.Controllers
{
    [Route("queue")]
    public class QueueController : Controller
    {
        private readonly AzureQueueService _queueService;
        private readonly IConfiguration _config;

        public QueueController(AzureQueueService queueService, IConfiguration config)
        {
            _queueService = queueService;
            _config = config;
        }

        [HttpPost("orders")]
        public async Task<IActionResult> EnqueueOrder([FromBody] object orderPayload)
        {
            var queueName = _config["AzureStorage:Queues:Orders"] ?? "orderqueue";
            await _queueService.SendMessageAsync(queueName, orderPayload);
            return Ok(new { queued = true, queue = queueName });
        }

        [HttpPost("inventory")]
        public async Task<IActionResult> EnqueueInventory([FromBody] object inventoryPayload)
        {
            var queueName = _config["AzureStorage:Queues:Inventory"] ?? "inventory-updates";
            await _queueService.SendMessageAsync(queueName, inventoryPayload);
            return Ok(new { queued = true, queue = queueName });
        }
    }
}
