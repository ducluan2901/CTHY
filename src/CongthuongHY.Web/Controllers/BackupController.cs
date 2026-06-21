using CongthuongHY.Core.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CongthuongHY.Web.Controllers;

[Authorize(Roles = "Admin")]
public class BackupController : Controller
{
    private readonly IBackupRepository _repo;
    private readonly IBackupService _svc;
    private readonly INhatkyRepository _nhatky;

    public BackupController(IBackupRepository repo, IBackupService svc, INhatkyRepository nhatky)
    {
        _repo = repo;
        _svc = svc;
        _nhatky = nhatky;
    }

    public async Task<IActionResult> Index()
    {
        var logs = await _repo.GetAllAsync(100);
        return View(logs);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ChayBackup(string loaiBackup = "Full", string? ghiChu = null)
    {
        if (!new[] { "Full", "Differential", "Incremental" }.Contains(loaiBackup))
        {
            TempData["Error"] = "Loại backup không hợp lệ.";
            return RedirectToAction(nameof(Index));
        }

        try
        {
            var idNguoidung = int.Parse(User.Claims.First(c => c.Type == "UserId").Value);
            var logId = await _svc.RunBackupAsync(loaiBackup, ghiChu);
            var log = await _repo.GetByIdAsync(logId);

            if (log?.KetQua == "ThanhCong")
            {
                TempData["Success"] = $"Backup {loaiBackup} thành công. File: {System.IO.Path.GetFileName(log.DuongDanFile)} ({FormatBytes(log.KichThuocBytes)})";
                await _nhatky.GhiAsync(idNguoidung, "BackupThanhCong", "BackupLog", logId, $"Backup {loaiBackup}", HttpContext.Connection.RemoteIpAddress?.ToString());
            }
            else
            {
                TempData["Error"] = $"Backup thất bại: {log?.GhiChu}";
                await _nhatky.GhiAsync(idNguoidung, "BackupThatBai", "BackupLog", logId, log?.GhiChu, HttpContext.Connection.RemoteIpAddress?.ToString());
            }
        }
        catch (Exception ex)
        {
            TempData["Error"] = "Lỗi khi thực hiện backup: " + ex.Message;
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> XoaFile(int id)
    {
        await _svc.DeleteFileAsync(id);
        TempData["Success"] = "Đã xóa file backup khỏi đĩa.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> TaiFile(int id)
    {
        var log = await _repo.GetByIdAsync(id);
        if (log?.DuongDanFile == null || !System.IO.File.Exists(log.DuongDanFile))
            return NotFound("File backup không tồn tại trên đĩa.");

        var fileName = System.IO.Path.GetFileName(log.DuongDanFile);
        var stream = new FileStream(log.DuongDanFile, FileMode.Open, FileAccess.Read, FileShare.Read);
        return File(stream, "application/octet-stream", fileName);
    }

    private static string FormatBytes(long? bytes)
    {
        if (!bytes.HasValue) return "N/A";
        if (bytes.Value >= 1_073_741_824) return $"{bytes.Value / 1_073_741_824.0:N2} GB";
        if (bytes.Value >= 1_048_576) return $"{bytes.Value / 1_048_576.0:N2} MB";
        return $"{bytes.Value / 1024.0:N1} KB";
    }
}
