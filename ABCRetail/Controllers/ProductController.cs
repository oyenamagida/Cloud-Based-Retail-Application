using System.Reflection;
using Azure;
using Azure.Data.Tables;
using Azure.Storage.Blobs;
using ABCRetail.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace ABCRetail.Controllers
{
    [Authorize(Roles = "Admin")]
    public class ProductController : Controller
    {
       

        private readonly TableClient _tableClient;
        private readonly BlobServiceClient _blobServiceClient;
        private readonly string _containerName;

        public ProductController(TableServiceClient tableService, BlobServiceClient blobService, IConfiguration config)
        {

            _tableClient = tableService.GetTableClient(config["AzureStorage:Tables:Products"]);
            _tableClient.CreateIfNotExists();
            _blobServiceClient = blobService;
            _containerName = config["AzureStorage:BlobContainer"];
        
        }

        public async Task<IActionResult> Index()
        {
            var products = new List<Product>();
            await foreach (var product in _tableClient.QueryAsync<Product>())
            {
                products.Add(product);
            }
            return View(products);
        }



        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

            [HttpPost]
        public async Task<IActionResult> Create(Product product, IFormFile imageFile)
        {

            if (imageFile != null)
            {

                var containerClient = _blobServiceClient.GetBlobContainerClient(_containerName);
                var blobName = $"{Guid.NewGuid()}{Path.GetExtension(imageFile.FileName)}";

                await containerClient.UploadBlobAsync(blobName, imageFile.OpenReadStream());
                product.ImageUrl = $"{containerClient.Uri}/{blobName}";
            
            }

            await _tableClient.AddEntityAsync(product);
            return RedirectToAction("Index");

        }

        [HttpGet]
        public async Task<IActionResult> Edit(string partitionKey, string rowKey)
        {
            var product = await _tableClient.GetEntityAsync<Product>(partitionKey, rowKey);
            return View(product.Value);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Product product, IFormFile imageFile)
        {
            if (!ModelState.IsValid)
                return View(product);

            var existingProduct = (await _tableClient.GetEntityAsync<Product>(product.PartitionKey, product.RowKey)).Value;

            existingProduct.Name = product.Name;
            existingProduct.Category = product.Category;
            existingProduct.Price = product.Price; // Ensure this is set correctly
            existingProduct.Description = product.Description;
            existingProduct.StockQuantity = product.StockQuantity;

            // Check if a new image file is uploaded
            if (imageFile != null && imageFile.Length > 0)
            {
                var containerClient = _blobServiceClient.GetBlobContainerClient(_containerName);
                var blobName = $"{Guid.NewGuid()}{Path.GetExtension(imageFile.FileName)}";
                var blobClient = containerClient.GetBlobClient(blobName);

                await using var stream = imageFile.OpenReadStream();
                await blobClient.UploadAsync(stream, overwrite: true);

                existingProduct.ImageUrl = blobClient.Uri.ToString(); // Update the image URL only if a new image is uploaded
            }
            // If no new image is uploaded, keep the existing ImageUrl

            await _tableClient.UpdateEntityAsync(existingProduct, ETag.All, TableUpdateMode.Replace);

            return RedirectToAction(nameof(Index));
        }











        [HttpPost]
        public async Task<IActionResult> Delete(string partitionKey, string rowKey)
        {
            try
            {
                await _tableClient.DeleteEntityAsync(partitionKey, rowKey);
                TempData["Message"] = "Product deleted successfully";
            }
            catch (RequestFailedException ex) when (ex.Status == 404)
            {
                TempData["Error"] = "Product not found";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error deleting product";
            }

            return RedirectToAction(nameof(Index));
        }

    }
}
