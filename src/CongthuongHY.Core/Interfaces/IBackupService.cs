namespace CongthuongHY.Core.Interfaces;

public interface IBackupService
{
    /// <summary>Thực hiện backup ngay lập tức. Trả về Id của BackupLog vừa tạo.</summary>
    Task<int> RunBackupAsync(string loaiBackup, string? ghiChu = null);

    /// <summary>Xóa file backup khỏi đĩa (không xóa log).</summary>
    Task DeleteFileAsync(int backupLogId);
}
