using CongthuongHY.Core.Entities;

namespace CongthuongHY.Core.Interfaces;

public interface IFileUploadService
{
    /// <summary>Kiểm tra và lưu file an toàn. Trả về entity FileUpload đã lưu vào DB.</summary>
    Task<FileUpload> SaveAsync(Stream fileStream, string fileName, string contentType, long fileSize, int idNguoiUpload);

    /// <summary>Trả về FileStream để tải về. Null nếu không tìm thấy.</summary>
    Task<(Stream? Stream, string ContentType, string FileName)> GetAsync(int id);

    /// <summary>Xóa file vật lý + bản ghi DB.</summary>
    Task DeleteAsync(int id);
}
