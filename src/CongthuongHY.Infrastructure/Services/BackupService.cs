using CongthuongHY.Core.Entities;
using CongthuongHY.Core.Interfaces;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace CongthuongHY.Infrastructure.Services;

public class BackupService : IBackupService
{
    private readonly IBackupRepository _repo;
    private readonly string _connectionString;
    private readonly string _storagePath;

    public BackupService(IBackupRepository repo, IConfiguration config)
    {
        _repo = repo;
        _connectionString = config.GetConnectionString("DefaultConnection")!;
        _storagePath = config["Backup:StoragePath"] ?? @"D:\backups\congthuong";
    }

    public async Task<int> RunBackupAsync(string loaiBackup, string? ghiChu = null)
    {
        Directory.CreateDirectory(_storagePath);

        var stamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
        var fileName = $"CongthuongHY_{loaiBackup}_{stamp}.bak";
        var fullPath = Path.Combine(_storagePath, fileName);

        var log = await _repo.CreateAsync(new BackupLog
        {
            LoaiBackup  = loaiBackup,
            ThoiGianBatDau = DateTime.Now,
            KetQua      = "DangChay",
            DuongDanFile = fullPath,
            GhiChu      = ghiChu
        });

        try
        {
            using var conn = new SqlConnection(_connectionString);
            await conn.OpenAsync();

            var dbName = conn.Database;

            string sql = loaiBackup switch
            {
                "Incremental"  => $"BACKUP LOG [{dbName}] TO DISK = N'{fullPath}' WITH NOFORMAT, INIT, SKIP, STATS = 10",
                "Differential" => $"BACKUP DATABASE [{dbName}] TO DISK = N'{fullPath}' WITH DIFFERENTIAL, NOFORMAT, INIT, SKIP, STATS = 10",
                _              => $"BACKUP DATABASE [{dbName}] TO DISK = N'{fullPath}' WITH NOFORMAT, INIT, NAME = N'Full Backup', SKIP, STATS = 10"
            };

            using var cmd = new SqlCommand(sql, conn)
            {
                CommandTimeout = 600  // 10 phút
            };
            await cmd.ExecuteNonQueryAsync();

            var fileInfo = new FileInfo(fullPath);
            log.KetQua          = "ThanhCong";
            log.ThoiGianKetThuc = DateTime.Now;
            log.KichThuocBytes  = fileInfo.Exists ? fileInfo.Length : null;
        }
        catch (Exception ex)
        {
            log.KetQua          = "ThatBai";
            log.ThoiGianKetThuc = DateTime.Now;
            var msg = ex.Message.Length > 900 ? ex.Message[..900] : ex.Message;
            log.GhiChu = (ghiChu != null ? ghiChu + " | " : "") + "Lỗi: " + msg;
        }

        await _repo.UpdateAsync(log);
        return log.Id;
    }

    public async Task DeleteFileAsync(int backupLogId)
    {
        var log = await _repo.GetByIdAsync(backupLogId);
        if (log?.DuongDanFile == null) return;

        if (File.Exists(log.DuongDanFile))
            File.Delete(log.DuongDanFile);

        log.DuongDanFile   = null;
        log.KichThuocBytes = null;
        await _repo.UpdateAsync(log);
    }
}
