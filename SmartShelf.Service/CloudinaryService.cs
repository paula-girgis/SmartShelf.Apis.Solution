using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CloudinaryDotNet;
using CloudinaryDotNet.Actions;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using SmartShelf.Core.Interfaces;

namespace SmartShelf.Service
{
    public class CloudinaryService : IPhotoService
    {
        private readonly IConfiguration configuration;

        private readonly ILogger<CloudinaryService> logger;

        public CloudinaryService(IConfiguration configuration, ILogger<CloudinaryService> logger)
        {
            this.configuration = configuration;
            this.logger = logger;
        }

        public async Task<string?> UploadImageAsync(IFormFile file)
        {
            if (file == null || file.Length < 1)
                return "https://res.cloudinary.com/dsjbd6pvb/image/upload/v1744402722/sdavkcox1b0jhov66un6.jpg";
            var account = new Account(
                configuration["Cloudinary:CloudName"] ?? throw new InvalidOperationException("Cloudinary cloud name is required."),
                configuration["Cloudinary:ApiKey"] ?? throw new InvalidOperationException("Cloudinary API key is required."),
                configuration["Cloudinary:ApiSecret"] ?? throw new InvalidOperationException("Cloudinary API secret is required."));
            var cloudinary = new Cloudinary(account);
            cloudinary.Api.Secure = true;
            await using var stream = file.OpenReadStream();
            var UploadImage = new ImageUploadParams()
            {
                File = new FileDescription(file.FileName, stream),
                Transformation = new Transformation().Width(300).Height(300).Crop("fill")
            };
            ImageUploadResult uploadResult = await cloudinary.UploadAsync(UploadImage);
            if (uploadResult.SecureUrl is null)
            {
                var message = uploadResult.Error?.Message ?? string.Empty;
                var reason = message.Contains("invalid signature", StringComparison.OrdinalIgnoreCase)
                    ? "invalid-signature"
                    : message.Contains("api key", StringComparison.OrdinalIgnoreCase)
                        ? "api-key-rejected"
                        : message.Contains("cloud name", StringComparison.OrdinalIgnoreCase)
                            ? "cloud-name-rejected"
                            : "unclassified";
                logger.LogWarning(
                    new EventId(7301, "CloudinaryUploadRejected"),
                    "Cloudinary upload rejected. Provider status {ProviderStatus}; reason {Reason}.",
                    (int)uploadResult.StatusCode, reason);
                throw new CloudinaryUploadException((int)uploadResult.StatusCode, reason);
            }

            return uploadResult.SecureUrl?.AbsoluteUri;

        }
    }
}
