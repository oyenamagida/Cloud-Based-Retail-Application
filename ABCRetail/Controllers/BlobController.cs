using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using ABCRetail.Services;
using Microsoft.AspNetCore.Mvc;

namespace MediaApp25.Controllers
{
    public class BlobController : Controller
    {
       
        private readonly AzureBlobService _blobService;
        private readonly string _containerName;
       



        public BlobController(AzureBlobService blobService, IConfiguration config)
        {
            _blobService = blobService;
            _containerName = config["AzureStorage:ContainerName"];
        }

        public IActionResult Upload()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Upload(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                TempData["Error"] = "Please select a file";
                return View();
            }

            try
            {
                string blobUrl = await _blobService.UploadFileAsync(file, _containerName);
                TempData["Message"] = "File uploaded successfully!";
                TempData["BlobUrl"] = blobUrl;
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Upload failed: {ex.Message}";
            }

            return View();
        }
    
                
    

      


    }
}
