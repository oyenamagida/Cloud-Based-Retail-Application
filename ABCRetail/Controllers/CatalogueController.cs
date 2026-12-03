using ABCRetail.Data;
using ABCRetail.Services;
using Azure;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;


namespace ABCRetail.Controllers
{
    public class CatalogueController : Controller
    {

        private readonly AzureTableService _tableService;

        public CatalogueController(AzureTableService tableService)
        {
            _tableService = tableService;
        }

        public async Task<IActionResult> Index()
        {
            // Get all products
            var products = await _tableService.GetAllProductsAsync();
            return View(products);
        }

        // GET: /Catalogue/Details/{id}
        [AllowAnonymous]
        public async Task<IActionResult> Details(string id)
        {
            if (string.IsNullOrEmpty(id))
                return BadRequest("Product ID is required.");

            try
            {
                var product = await _tableService.GetProductAsync(id);
                return View(product);
            }
            catch (RequestFailedException)
            {
                return NotFound("Product not found.");
            }
        }
    }
}
