using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;

namespace EventEase.Services
{
    public class BlobService : IBlobService
    {
        private readonly string _connectionString;

        public BlobService(IConfiguration configuration)
        {
            _connectionString =
                configuration.GetConnectionString("AzureBlobStorage")
                ?? "UseDevelopmentStorage=true";
        }

        public async Task<string> UploadAsync(
            IFormFile file,
            string containerName = "venue-images")
        {
            if (file == null || file.Length == 0)
            {
                return string.Empty;
            }

            var blobServiceClient =
                new BlobServiceClient(_connectionString);

            var containerClient =
                blobServiceClient.GetBlobContainerClient(containerName);

            await containerClient.CreateIfNotExistsAsync(
                PublicAccessType.Blob);

            string fileName =
                $"{Guid.NewGuid()}-{file.FileName}";

            var blobClient =
                containerClient.GetBlobClient(fileName);

            using var stream = file.OpenReadStream();

            await blobClient.UploadAsync(stream, overwrite: true);

            return blobClient.Uri.ToString();
        }
    }
}