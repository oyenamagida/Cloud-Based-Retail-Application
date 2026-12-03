using ABCRetail.Models;
using Azure.Data.Tables;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace ABCRetail.Controllers
{
    public class CustomerOrderController : Controller
    {

        private readonly TableClient _tableClient;
        private readonly UserManager<ApplicationUser> _userManager;

        public CustomerOrderController(TableServiceClient tableService, IConfiguration config, UserManager<ApplicationUser> userManager)
        {

            _tableClient = tableService.GetTableClient(config["AzureStorage:Tables:Orders"]);
            _userManager = userManager;

        }
        public async Task<IActionResult> Index()
        {
            if (!User.Identity.IsAuthenticated)
                return Redirect("/Identity/Account/Login");

            var user = await _userManager.GetUserAsync(User);
            var userEmail = user.Email;

            var orders = new List<Order>();

            // Query Azure Table for orders where BuyerEmail == userEmail
            await foreach (var order in _tableClient.QueryAsync<Order>(o => o.BuyerEmail == userEmail))
            {
                orders.Add(order);
            }

            return View(orders);
        }
    }
}
