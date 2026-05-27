using Microsoft.AspNetCore.Http;

namespace BGVApp.Services
{
    public interface IFileService
    {
        Task<string?> SaveFileAsync(IFormFile? file, string subFolder);
        void DeleteFile(string? filePath);
        string GetFileUrl(string? filePath);
    }

    public class FileService : IFileService
    {
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _config;

        public FileService(IWebHostEnvironment env, IConfiguration config)
        {
            _env = env;
            _config = config;
        }

        public async Task<string?> SaveFileAsync(IFormFile? file, string subFolder)
        {
            if (file == null || file.Length == 0) return null;

            var maxMb = _config.GetValue<int>("FileStorage:MaxFileSizeMB", 10);
            if (file.Length > maxMb * 1024 * 1024)
                throw new InvalidOperationException($"File size exceeds {maxMb}MB limit.");

            var allowed = new[] { ".pdf", ".jpg", ".jpeg", ".png", ".doc", ".docx" };
            var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!allowed.Contains(ext))
                throw new InvalidOperationException("File type not allowed.");

            var uploadRoot = Path.Combine(_env.WebRootPath, "uploads", subFolder);
            Directory.CreateDirectory(uploadRoot);

            var fileName = $"{Guid.NewGuid()}{ext}";
            var fullPath = Path.Combine(uploadRoot, fileName);

            using var stream = new FileStream(fullPath, FileMode.Create);
            await file.CopyToAsync(stream);

            return Path.Combine("uploads", subFolder, fileName).Replace("\\", "/");
        }

        public void DeleteFile(string? filePath)
        {
            if (string.IsNullOrEmpty(filePath)) return;
            var fullPath = Path.Combine(_env.WebRootPath, filePath.TrimStart('/'));
            if (File.Exists(fullPath)) File.Delete(fullPath);
        }

        public string GetFileUrl(string? filePath)
        {
            if (string.IsNullOrEmpty(filePath)) return string.Empty;
            return "/" + filePath.Replace("\\", "/");
        }
    }
}
