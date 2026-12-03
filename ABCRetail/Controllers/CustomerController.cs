using Azure.Data.Tables;
using Microsoft.AspNetCore.Mvc;

namespace ABCRetail.Controllers
{
    public class CustomerController : Controller
    {
        
        private readonly TableClient _tableClient;

        public CustomerController(TableServiceClient tableService, IConfiguration config)
        {

            _tableClient = tableService.GetTableClient(config["AzureStorage:Tables:Customers"]);
            _tableClient.CreateIfNotExists();
                
        }

        public async Task<IActionResult> Index()
        {
            var customers = new List<Customer>();
            await foreach (var customer in _tableClient.QueryAsync<Customer>())
            {
                customers.Add(customer);
            }
            return View(customers);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Customer customer)
        {
            await _tableClient.AddEntityAsync(customer);
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Customer customer)
        { 
           
            return RedirectToAction("Index");
        
        }
    }
}
