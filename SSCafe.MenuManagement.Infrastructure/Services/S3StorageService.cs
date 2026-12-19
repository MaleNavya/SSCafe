
using Amazon.S3;
using Amazon.S3.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using SSCafe.MenuManagement.Application.Interfaces;

namespace SSCafe.MenuManagement.Infrastructure.Services
{
    public class S3StorageService : IFileStorageService
    {
        private readonly IAmazonS3 _s3Client;
        private readonly string _bucketName;

        public S3StorageService(
            IAmazonS3 s3Client,
            IConfiguration configuration)
        {
            _s3Client = s3Client;

            _bucketName = configuration["AWS:BucketName"]
                ?? throw new ArgumentNullException("AWS:BucketName");
        }

        public async Task<string> UploadFileAsync(
            IFormFile file,
            string folderPath)
        {
            if (file == null || file.Length == 0)
                throw new ArgumentException("Invalid image file.");

            // Validate image extension
            var allowedExtensions = new[]
            {
                ".jpg", ".jpeg", ".png", ".webp"
            };

            var extension = Path.GetExtension(file.FileName)
                .ToLowerInvariant();

            if (!allowedExtensions.Contains(extension))
                throw new ArgumentException("Only JPG, JPEG, PNG and WEBP images are allowed.");

            // Maximum file size: 5 MB
            if (file.Length > 5 * 1024 * 1024)
                throw new ArgumentException("Image size cannot exceed 5 MB.");

            var cleanFileName = Path.GetFileName(file.FileName)
                .Replace(" ", "_");

            var fileKey =
                $"{folderPath}/{Guid.NewGuid()}_{cleanFileName}";

            using var stream = file.OpenReadStream();

            var request = new PutObjectRequest
            {
                BucketName = _bucketName,
                Key = fileKey,
                InputStream = stream,
                ContentType = file.ContentType
            };

            await _s3Client.PutObjectAsync(request);

            // Return S3 object URL
            var encodedFileKey = string.Join("/",
                fileKey.Split('/').Select(Uri.EscapeDataString));

            return $"https://{_bucketName}.s3.ap-southeast-2.amazonaws.com/{encodedFileKey}";
        }

        public async Task DeleteFileAsync(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
                return;

            if (!Uri.TryCreate(
                filePath,
                UriKind.Absolute,
                out var uri))
                return;

            var fileKey = Uri.UnescapeDataString(
                uri.AbsolutePath.TrimStart('/')
            );

            await _s3Client.DeleteObjectAsync(
                new DeleteObjectRequest
                {
                    BucketName = _bucketName,
                    Key = fileKey
                }
            );
        }
    }
}
