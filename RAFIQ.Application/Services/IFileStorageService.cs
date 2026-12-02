using RAFIQ.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RAFIQ.Application.Services
{
    public interface IFileStorageService
    {
        Task<string> UploadAsync(Stream resume, string folderName, string fileName, StorageType storageType);
        Task<bool> DeleteAsync(string storageKey, string folderName, StorageType storageType);
        Task<Stream?> GetFileAsync(string storageKey,string folderName, StorageType storageType);
    }
}
