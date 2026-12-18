using GymManagmentSystem.Services.Interfaces;

namespace GymManagmentSystem.Services.Classces
{
    public class AtthementService : IAttahmentService
    {

        private const long MaxLength = 5 * 1024 * 1024; //5MB
        private static readonly string[] AllowedExtension = [".jpg", ".jpeg", ".png"];
        private readonly IWebHostEnvironment _env;
        private readonly ILogger<AtthementService> _logger;

        public AtthementService(IWebHostEnvironment env , ILogger<AtthementService> logger)
        {
            _env = env;
            _logger = logger;
        }

        //Upload File 
        public async Task<string?> UploadAsync(Stream fileStream, string fileName, string FolderName, CancellationToken ct = default)
        {
            if (fileStream is null || !fileStream.CanRead) return null;
            if (fileName.Length == 0) return null; 
            if(fileStream.Length > MaxLength)
            {
                _logger.LogWarning($"Rejected upload file large fot 5MB");
                return null;
            }
            var extension = Path.GetExtension(fileName).ToLowerInvariant(); 
            if(string.IsNullOrEmpty(extension) || !AllowedExtension.Contains(extension))
            {
                _logger.LogWarning($"Rejected upload file not contains .png . jpg  .jpeg");
                return null;
            }
            //////////////////////////////////
            var uploadFolder = Path.Combine(_env.ContentRootPath, FolderName);
            Directory.CreateDirectory(uploadFolder);
            /////////////////////////////////
            var storedFileName = $"{Guid.NewGuid()} {extension}";
            var pathFile = Path.Combine(storedFileName, uploadFolder);

            try
            {
                await using var fs = new FileStream(pathFile, FileMode.Create, FileAccess.Write, FileShare.None);
                await fileStream.CopyToAsync(fs , ct);
                return storedFileName;
            }catch(Exception ex)
            {
                _logger.LogError(ex, "Error file");
                return null;
            }

        }
        
        //Delete File
        public bool Delete(string fileName, string FolderName)
        {
            if (string.IsNullOrEmpty(fileName) || string.IsNullOrEmpty(FolderName)) return false;

            try
            {
                var filePath = Path.Combine(
                    _env.ContentRootPath,
                    FolderName,
                    Path.GetFileName(fileName)
                );
                if (!File.Exists(filePath)) return false;
                File.Delete(filePath);
                return true;
            }
            catch(Exception ex)
            {
                _logger.LogError(ex ,"faild to delted to Atthement {file} ", fileName);
                return false;
            }
        }

        //GetFile To (Index  -- Details)
        public (Stream fileStream, string contentType)? GetFile(string fileName, string FolderName)
        {
            if (string.IsNullOrEmpty(fileName) || string.IsNullOrEmpty(FolderName)) return null;
            var fullPath = Path.Combine(_env.ContentRootPath, FolderName, Path.Combine(fileName)); 
            if(!File.Exists(fullPath))  return null;

            var contentType = Path.GetExtension(fullPath).ToLowerInvariant() switch
            {
                ".jpg" or ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                _ => "application/octet-stream"
            }; 
           var sream = new FileStream(fullPath , FileMode.Open , FileAccess.Read, FileShare.Read);
            return (sream, contentType);
             
        }

       
    }
}
