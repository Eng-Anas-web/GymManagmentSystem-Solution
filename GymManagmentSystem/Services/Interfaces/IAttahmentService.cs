namespace GymManagmentSystem.Services.Interfaces
{
    public interface IAttahmentService
    {
        Task<string?> UploadAsync(Stream fileStream, string fileName, string FolderName, CancellationToken ct = default);
        bool Delete(string fileName, string FolderName);
        (Stream fileStream, string contentType)? GetFile(string fileName, string FolderName);

    }
}
