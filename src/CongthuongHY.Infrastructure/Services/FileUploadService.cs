using CongthuongHY.Core.Entities;
using CongthuongHY.Core.Interfaces;
using CongthuongHY.Infrastructure.Data;
using Microsoft.Extensions.Configuration;

namespace CongthuongHY.Infrastructure.Services;

public class FileUploadService : IFileUploadService
{
    private readonly ApplicationDbContext _db;
    private readonly string _storagePath;
    private readonly long _maxBytes;

    // Whitelist: extension → allowed MIME types
    private static readonly Dictionary<string, string[]> AllowedTypes = new(StringComparer.OrdinalIgnoreCase)
    {
        [".pdf"]  = ["application/pdf"],
        [".doc"]  = ["application/msword"],
        [".docx"] = ["application/vnd.openxmlformats-officedocument.wordprocessingml.document"],
        [".xls"]  = ["application/vnd.ms-excel"],
        [".xlsx"] = ["application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"],
        [".jpg"]  = ["image/jpeg"],
        [".jpeg"] = ["image/jpeg"],
        [".png"]  = ["image/png"],
    };

    // Magic bytes signatures
    private static readonly Dictionary<string, byte[][]> MagicBytes = new(StringComparer.OrdinalIgnoreCase)
    {
        [".pdf"]  = [[0x25, 0x50, 0x44, 0x46]],
        [".doc"]  = [[0xD0, 0xCF, 0x11, 0xE0]],
        [".docx"] = [[0x50, 0x4B, 0x03, 0x04]],
        [".xls"]  = [[0xD0, 0xCF, 0x11, 0xE0]],
        [".xlsx"] = [[0x50, 0x4B, 0x03, 0x04]],
        [".jpg"]  = [[0xFF, 0xD8, 0xFF]],
        [".jpeg"] = [[0xFF, 0xD8, 0xFF]],
        [".png"]  = [[0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A]],
    };

    public FileUploadService(ApplicationDbContext db, IConfiguration config)
    {
        _db = db;
        _storagePath = config["FileUpload:StoragePath"] ?? @"D:\uploads\congthuong";
        _maxBytes = (long.TryParse(config["FileUpload:MaxFileSizeMB"], out var mb) ? mb : 10) * 1024 * 1024;
    }

    public async Task<FileUpload> SaveAsync(Stream fileStream, string fileName, string contentType, long fileSize, int idNguoiUpload)
    {
        if (fileStream == null || fileSize == 0)
            throw new InvalidOperationException("File rỗng hoặc không hợp lệ.");

        if (fileSize > _maxBytes)
            throw new InvalidOperationException($"File vượt quá kích thước cho phép ({_maxBytes / 1024 / 1024} MB).");

        // Strip path separator từ client (phòng path traversal trong tên gốc)
        var safeName = Path.GetFileName(fileName);
        var ext = Path.GetExtension(safeName).ToLowerInvariant();

        if (!AllowedTypes.TryGetValue(ext, out var allowedMimes))
            throw new InvalidOperationException($"Loại file '{ext}' không được phép tải lên.");

        var mime = contentType?.ToLowerInvariant() ?? "";
        if (!allowedMimes.Contains(mime))
            throw new InvalidOperationException("Loại MIME của file không khớp với phần mở rộng.");

        using var ms = new MemoryStream();
        await fileStream.CopyToAsync(ms);
        var bytes = ms.ToArray();

        if (MagicBytes.TryGetValue(ext, out var signatures))
        {
            bool valid = signatures.Any(sig =>
                bytes.Length >= sig.Length && bytes.Take(sig.Length).SequenceEqual(sig));
            if (!valid)
                throw new InvalidOperationException("Nội dung file không hợp lệ (magic bytes không khớp).");
        }

        var tenLuuTru = $"{Guid.NewGuid():N}{ext}";
        var yearMonth = DateTime.Now.ToString("yyyyMM");
        var dir = Path.Combine(_storagePath, yearMonth);
        Directory.CreateDirectory(dir);
        var fullPath = Path.Combine(dir, tenLuuTru);
        await File.WriteAllBytesAsync(fullPath, bytes);

        var record = new FileUpload
        {
            TenGoc = safeName,
            TenLuuTru = tenLuuTru,
            DuongDan = fullPath,
            KieuFile = mime,
            PhanMoRong = ext,
            KichThuoc = fileSize,
            IdNguoiUpload = idNguoiUpload,
            NgayUpload = DateTime.Now
        };

        _db.FileUploads.Add(record);
        await _db.SaveChangesAsync();
        return record;
    }

    public async Task<(Stream? Stream, string ContentType, string FileName)> GetAsync(int id)
    {
        var record = await _db.FileUploads.FindAsync(id);
        if (record == null || !File.Exists(record.DuongDan))
            return (null, "", "");

        var stream = new FileStream(record.DuongDan, FileMode.Open, FileAccess.Read);
        return (stream, record.KieuFile, record.TenGoc);
    }

    public async Task DeleteAsync(int id)
    {
        var record = await _db.FileUploads.FindAsync(id);
        if (record == null) return;

        if (File.Exists(record.DuongDan))
            File.Delete(record.DuongDan);

        _db.FileUploads.Remove(record);
        await _db.SaveChangesAsync();
    }
}
