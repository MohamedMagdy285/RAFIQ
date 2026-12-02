using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;
using RAFIQ.Application.Services;
using RAFIQ.Domain.Enums;

namespace RAFIQ.Infrastructure.Services
{
    public class LocalFileStorageService : IFileStorageService
    {
        private readonly string _PrivateStoragePath;
        private readonly string _PublicStoragePath;

        public LocalFileStorageService(IWebHostEnvironment environment)
        {
            _PrivateStoragePath = Path.Combine(environment.ContentRootPath, "PrivateStorage");

            Directory.CreateDirectory(_PrivateStoragePath);

            _PublicStoragePath = environment.WebRootPath;

            Directory.CreateDirectory(_PublicStoragePath);
        }
        public async Task<string> UploadAsync(Stream resume, string folderName, string fileName, StorageType storageType)
        {
            var storagePath = (storageType == StorageType.Private) ? _PrivateStoragePath : _PublicStoragePath;

            var folderPath = Path.Combine(storagePath, folderName);

            Directory.CreateDirectory(folderPath);

            var extention = Path.GetExtension(fileName);

            var storgeKey = $"{Guid.NewGuid():N}{extention}";

            var filePath = Path.Combine(folderPath, storgeKey);

            await using (var resumeStream = new FileStream(filePath, FileMode.CreateNew))
            {
                await resume.CopyToAsync(resumeStream);
            }

            return storgeKey;
        }
        public async Task<bool> DeleteAsync(string storageKey, string folderName, StorageType storageType)
        {
            var storagePath = storageType == StorageType.Private ? _PrivateStoragePath : _PublicStoragePath;

            var folderPath = Path.Combine(storagePath, folderName);

            var filePath = Path.Combine(folderPath, storageKey);

            if (File.Exists(filePath))
                File.Delete(filePath);

            return true;  
        }
        public async Task<Stream?> GetFileAsync(string storageKey,string folderName, StorageType storageType)
        {
            var storagePath = storageType == StorageType.Private ? _PrivateStoragePath : _PublicStoragePath;

            var folderPath = Path.Combine(storagePath, folderName);

            var filePath = Path.Combine(folderPath, storageKey);

            if (!File.Exists(filePath))
                return null;

            return new FileStream(
                filePath,
                FileMode.Open,
                FileAccess.Read
            );
        }
    }
}
