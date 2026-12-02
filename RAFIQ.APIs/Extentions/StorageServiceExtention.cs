using Azure.Identity;
using Azure.Storage.Blobs;
using RAFIQ.Application.Services;
using RAFIQ.Infrastructure.Services;

namespace RAFIQ.APIs.Extentions
{
    public static class StorageServiceExtention
    {
        public static IServiceCollection AddStorageServices(this IServiceCollection services, IConfiguration configuration)
        {
            var accountUri = configuration["AzureStorage:AccountUri"];

            services.AddSingleton(new BlobServiceClient(new Uri(accountUri!),new VisualStudioCredential()));

            services.AddScoped<IVideoStorageService, AzureVideoStorageService>();

            services.AddScoped<IFileStorageService, LocalFileStorageService>();

            return services;
        }
    }
}
