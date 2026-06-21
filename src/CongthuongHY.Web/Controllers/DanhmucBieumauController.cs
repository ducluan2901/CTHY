using CongthuongHY.Core.Entities;
using CongthuongHY.Core.Interfaces;
using CongthuongHY.Web.Extensions;
using CongthuongHY.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CongthuongHY.Web.Controllers;

[Authorize(Roles = "Admin,LanhDaoPhong,ChuyenVien")]
public class DanhmucBieumauController : Controller
{
    private readonly IDanhmucBieumauRepository _repo;
    private readonly ILinhvucNhomRepository _linhvucRepo;
    private readonly IFileUploadService _fileService;
    private readonly INhatkyRepository _nhatky;

    public DanhmucBieumauController(
        IDanhmucBieumauRepository repo,
        ILinhvucNhomRepository linhvucRepo,
        IFileUploadService fileService,
        INhatkyRepository nhatky)
    {
        _repo = repo;
        _linhvucRepo = linhvucRepo;
        _fileService = fileService;
        _nhatky = nhatky;
    }

    public async Task<IActionResult> Index(int? idLinhVuc, bool? isActive)
    {
        var items = await _repo.GetAllAsync(idLinhVuc, isActive);
        var linhvucs = await _linhvucRepo.GetAllLinhvucAsync();

        ViewBag.LinhvucList = new SelectList(linhvucs, "Id", "TenLinhVuc", idLinhVuc);
        ViewBag.IdLinhVuc = idLinhVuc;
        ViewBag.IsActive = isActive;
        return View(items);
    }

    [Authorize(Roles = "Admin,LanhDaoPhong")]
    public async Task<IActionResult> Create()
    {
        await LoadLinhvucAsync();
        return View(new DanhmucBieumauFormViewModel());
    }

    [Authorize(Roles = "Admin,LanhDaoPhong")]
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(DanhmucBieumauFormViewModel vm)
    {
        if (await _repo.ExistsMaAsync(vm.MaBieumau))
            ModelState.AddModelError(nameof(vm.MaBieumau), $"Mã '{vm.MaBieumau}' đã tồn tại.");

        if (!ModelState.IsValid) { await LoadLinhvucAsync(); return View(vm); }

        var entity = new DanhmucBieumau
        {
            MaBieumau = vm.MaBieumau.Trim(),
            TenBieumau = vm.TenBieumau.Trim(),
            LoaiBieumau = vm.LoaiBieumau,
            IdLinhVuc = vm.IdLinhVuc,
            MoTa = vm.MoTa?.Trim(),
            IsActive = true
        };

        await _repo.CreateAsync(entity);

        var userId = int.Parse(User.Claims.First(c => c.Type == "UserId").Value);
        await _nhatky.GhiAsync(userId, "Them", "DanhmucBieumau", entity.Id,
            $"Thêm biểu mẫu: {entity.MaBieumau}",
            HttpContext.Connection.RemoteIpAddress?.ToString());

        TempData["Success"] = $"Đã thêm biểu mẫu '{entity.TenBieumau}'.";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Admin,LanhDaoPhong")]
    public async Task<IActionResult> Edit(int id)
    {
        var entity = await _repo.GetByIdAsync(id);
        if (entity == null) return NotFound();

        await LoadLinhvucAsync(entity.IdLinhVuc);
        ViewBag.Vanbans = entity.BieumauVanbans.Where(v => v.IsActive).OrderByDescending(v => v.NgayHieuLuc).ToList();

        return View(new DanhmucBieumauFormViewModel
        {
            Id = entity.Id,
            MaBieumau = entity.MaBieumau,
            TenBieumau = entity.TenBieumau,
            LoaiBieumau = entity.LoaiBieumau,
            IdLinhVuc = entity.IdLinhVuc,
            MoTa = entity.MoTa,
            IsActive = entity.IsActive
        });
    }

    [Authorize(Roles = "Admin,LanhDaoPhong")]
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, DanhmucBieumauFormViewModel vm)
    {
        if (await _repo.ExistsMaAsync(vm.MaBieumau, id))
            ModelState.AddModelError(nameof(vm.MaBieumau), $"Mã '{vm.MaBieumau}' đã tồn tại.");

        if (!ModelState.IsValid)
        {
            await LoadLinhvucAsync(vm.IdLinhVuc);
            var entity0 = await _repo.GetByIdAsync(id);
            ViewBag.Vanbans = entity0?.BieumauVanbans.Where(v => v.IsActive).ToList() ?? new();
            return View(vm);
        }

        var entity = await _repo.GetByIdAsync(id);
        if (entity == null) return NotFound();

        entity.MaBieumau = vm.MaBieumau.Trim();
        entity.TenBieumau = vm.TenBieumau.Trim();
        entity.LoaiBieumau = vm.LoaiBieumau;
        entity.IdLinhVuc = vm.IdLinhVuc;
        entity.MoTa = vm.MoTa?.Trim();
        entity.IsActive = vm.IsActive;

        await _repo.UpdateAsync(entity);

        var userId = int.Parse(User.Claims.First(c => c.Type == "UserId").Value);
        await _nhatky.GhiAsync(userId, "Sua", "DanhmucBieumau", id,
            $"Sửa biểu mẫu: {entity.MaBieumau}",
            HttpContext.Connection.RemoteIpAddress?.ToString());

        TempData["Success"] = $"Đã cập nhật biểu mẫu '{entity.TenBieumau}'.";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Admin")]
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var entity = await _repo.GetByIdAsync(id);
        if (entity == null) return NotFound();

        await _repo.DeleteAsync(id);

        var userId = int.Parse(User.Claims.First(c => c.Type == "UserId").Value);
        await _nhatky.GhiAsync(userId, "Xoa", "DanhmucBieumau", id,
            $"Ẩn biểu mẫu: {entity.MaBieumau}",
            HttpContext.Connection.RemoteIpAddress?.ToString());

        TempData["Success"] = $"Đã ẩn biểu mẫu '{entity.TenBieumau}'.";
        return RedirectToAction(nameof(Index));
    }

    // POST: upload file mẫu đính kèm
    [Authorize(Roles = "Admin,LanhDaoPhong")]
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> UploadVanban(int idBieumau, IFormFile file, DateTime ngayHieuLuc)
    {
        var entity = await _repo.GetByIdAsync(idBieumau);
        if (entity == null) return NotFound();

        if (file == null || file.Length == 0)
        {
            TempData["Error"] = "Vui lòng chọn file để tải lên.";
            return RedirectToAction(nameof(Edit), new { id = idBieumau });
        }

        try
        {
            var userId = int.Parse(User.Claims.First(c => c.Type == "UserId").Value);
            var fileRecord = await _fileService.SaveAsync(file, userId);

            await _repo.AddVanbanAsync(new BieumauVanban
            {
                IdBieumau = idBieumau,
                TenFile = file.FileName,
                DuongDanFile = fileRecord.DuongDan,
                NgayHieuLuc = ngayHieuLuc,
                IsActive = true
            });

            await _nhatky.GhiAsync(userId, "Them", "BieumauVanban", idBieumau,
                $"Upload file mẫu: {file.FileName} cho biểu mẫu {entity.MaBieumau}",
                HttpContext.Connection.RemoteIpAddress?.ToString());

            TempData["Success"] = $"Đã tải lên file '{file.FileName}'.";
        }
        catch (InvalidOperationException ex)
        {
            TempData["Error"] = ex.Message;
        }

        return RedirectToAction(nameof(Edit), new { id = idBieumau });
    }

    // POST: xóa file đính kèm
    [Authorize(Roles = "Admin,LanhDaoPhong")]
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> RemoveVanban(int id, int idBieumau)
    {
        await _repo.RemoveVanbanAsync(id);

        var userId = int.Parse(User.Claims.First(c => c.Type == "UserId").Value);
        await _nhatky.GhiAsync(userId, "Xoa", "BieumauVanban", id, null,
            HttpContext.Connection.RemoteIpAddress?.ToString());

        TempData["Success"] = "Đã xóa file đính kèm.";
        return RedirectToAction(nameof(Edit), new { id = idBieumau });
    }

    // GET: tải file mẫu
    public async Task<IActionResult> TaiFile(int id)
    {
        var vanban = await _repo.GetVanbanByIdAsync(id);
        if (vanban == null || !System.IO.File.Exists(vanban.DuongDanFile))
            return NotFound("File không tồn tại.");

        var bytes = await System.IO.File.ReadAllBytesAsync(vanban.DuongDanFile);
        var contentType = "application/octet-stream";
        return File(bytes, contentType, vanban.TenFile);
    }

    private async Task LoadLinhvucAsync(int? selected = null)
    {
        var linhvucs = await _linhvucRepo.GetAllLinhvucAsync();
        ViewBag.LinhvucList = new SelectList(linhvucs, "Id", "TenLinhVuc", selected);
    }
}
