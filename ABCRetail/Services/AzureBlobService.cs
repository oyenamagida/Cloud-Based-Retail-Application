using Azure.Storage.Blobs;

namespace ABCRetail.Services
{
    public class AzureBlobService
    {

        private readonly BlobServiceClient _blobServiceClient;
        public AzureBlobService(BlobServiceClient blobServiceClient)
        {

            _blobServiceClient = blobServiceClient;

        }

        public async Task<String> UploadFileAsync(IFormFile file, string containerName)
        {

            var containerClient = _blobServiceClient.GetBlobContainerClient(containerName);
            await containerClient.CreateIfNotExistsAsync();
            var blobClient = containerClient.GetBlobClient(file.FileName);

            await using (var stream = file.OpenReadStream())
            {

                await blobClient.UploadAsync(stream, true);

            }

            return blobClient.Uri.ToString();

        }
    }
}
