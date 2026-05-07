namespace EventEase.Services
{
    public interface IBlobService
    {
        Task<string> UploadAsync(
            IFormFile file,
            string containerName = "venue-images");
    }
}