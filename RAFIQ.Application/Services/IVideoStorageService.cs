using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RAFIQ.Application.Services
{
    public interface IVideoStorageService
    {
        Task<string> UploadAsync(Stream video, string contentType, string fileName, CancellationToken cancellationToken = default);
        Task<bool> DeleteAsync(string storageKey, CancellationToken cancellationToken = default);
        Task<string> GenerateReadSasUrlAsync(string storageKey, string clientIp, int expirationMinutes = 15, CancellationToken cancellationToken = default);
    }
}
