
using Amazon.S3;
using Amazon.S3.Model;
using Microsoft.Extensions.Configuration;
using SSCafe.MenuManagement.Application.Interfaces;
using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace SSCafe.MenuManagement.Infrastructure.Services
{
    public class S3Service : IS3Service
    {
        private readonly IAmazonS3 _s3Client;
        private readonly IConfiguration _configuration;

        private const long MaxFileSize = 5 * 1024 * 1024;

        private static readonly HashSet<string> AllowedExtensions =
            new(StringComparer.OrdinalIgnoreCase)
            {
                ".jpg",
                ".jpeg",
                ".png",
                ".webp"
            };

        public S3Service(
            IAmazonS3 s3Client,
            IConfiguration configuration)
        {
            _s3Client = s3Client;
            _configuration = configuration;
        }

        public async Task<string> UploadImageAsync(
            Stream fileStream,
            string fileName,
            string contentType,
            CancellationToken cancellationToken = default)
        {
            // Validate file stream
            if (fileStream == null || !fileStream.CanRead)
            {
                throw new ArgumentException("Invalid image stream.");
            }

            // Validate filename
            if (string.IsNullOrWhiteSpace(fileName))
            {
                throw new ArgumentException("File name is required.");
            }

            // Validate file extension
            var extension =
                Path.GetExtension(fileName).ToLowerInvariant();

            if (!AllowedExtensions.Contains(extension))
            {
                throw new ArgumentException(
                    "Only JPG, JPEG, PNG and WEBP images are allowed.");
            }

            // Validate content type
            var expectedContentType = extension switch
            {
                ".jpg" or ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                ".webp" => "image/webp",
                _ => throw new ArgumentException(
                    "Unsupported image format.")
            };

            if (!string.Equals(
                contentType,
                expectedContentType,
                StringComparison.OrdinalIgnoreCase))
            {
                throw new ArgumentException(
                    "Invalid image content type.");
            }

            // Validate file size
            if (fileStream.CanSeek &&
                fileStream.Length > MaxFileSize)
            {
                throw new ArgumentException(
                    "Image must not exceed 5 MB.");
            }

            // Get bucket name from appsettings.json
            var bucketName =
                _configuration["BucketSettings:BucketName"];

            if (string.IsNullOrWhiteSpace(bucketName))
            {
                throw new InvalidOperationException(
                    "AWS S3 bucket name is not configured.");
            }

            // Generate unique S3 object key
            var key =
                $"menu-images/{Guid.NewGuid()}{extension}";

            // Create S3 upload request
            var request = new PutObjectRequest
            {
                BucketName = bucketName,
                Key = key,
                InputStream = fileStream,
                ContentType = expectedContentType
            };

            // Upload image to AWS S3
            await _s3Client.PutObjectAsync(
                request,
                cancellationToken);

            // Return uploaded image key
            return key;
        }
    }
}
