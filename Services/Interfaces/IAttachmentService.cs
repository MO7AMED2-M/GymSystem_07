namespace GymSystem_01.Services.Interfaces
{
    public interface IAttachmentService
    {
        Task<string?> UploadAsync(Stream fileStream, string fileName, string folderName, CancellationToken ct = default);
        bool Delete(string fileName, string folderName);
        (Stream stream, string ContentType)? GetFile(string fileName, string folderName);


    }
}
