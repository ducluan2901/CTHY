using CongthuongHY.Core.Entities;
using CongthuongHY.Core.Interfaces;
using CongthuongHY.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CongthuongHY.Web.Controllers;

[Authorize(Roles = "Admin,LanhDaoPhong")]
public class NhomchitieuController : Controller
{
    private readonly INhomchtieuRepository _repo;
    private readonly ILinhvucNhomRepository _linhvucRepo;
    private readonly INhatkyRepository _nhatky;

    public NhomchitieuController(
        INhomchtieuRepository repo,
        ILinhvucNhomRepository linhvucRepo,
        INhatkyRepository nhatky)
    {
        _repo = repo;
        _linhvucRepo = linhvucRepo;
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

    public async Task<IActionResult> Create()
    {
        await LoadLinhvucAsync();
        return View(new NhomchtieuFormViewModel());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(NhomchtieuFormViewModel vm)
    {
        if (await _repo.ExistsMaAsync(vm.MaNhom))
            ModelState.AddModelError(nameof(vm.MaNhom), $"Mã nhóm '{vm.MaNhom}' đã tồn tại.");

        if (!ModelState.IsValid) { await LoadLinhvucAsync(); return View(vm); }

        var entity = new NhomchtieuThongke
        {
            IdLinhVuc = vm.IdLinhVuc,
            MaNhom    = vm.MaNhom.Trim().ToUpper(),
            TenNhom   = vm.TenNhom.Trim(),
            ThuTu     = vm.ThuTu,
            IsActive  = true
        };

        await _repo.CreateAsync(entity);

        var userId = int.Parse(User.Claims.First(c => c.Type == "UserId").Value);
        await _nhatky.GhiAsync(userId, "Them", "NhomchtieuThongke", entity.Id,
            $"Thêm nhóm: {entity.MaNhom} – {entity.TenNhom}",
            HttpContext.Connection.RemoteIpAddress?.ToString());

        TempData["Success"] = $"Đã thêm nhóm chỉ tiêu '{entity.TenNhom}'.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var entity = await _repo.GetByIdAsync(id);
        if (entity == null) return NotFound();

        await LoadLinhvucAsync(entity.IdLinhVuc);
        ViewBag.SoChitieu = entity.DanhmucChitieus.Count(x => x.IsActive);
        ViewBag.IsSystemRecord = entity.MaNhom.EndsWith("/SCT-BCT");

        return View(new NhomchtieuFormViewModel
        {
            Id        = entity.Id,
            IdLinhVuc = entity.IdLinhVuc,
            MaNhom    = entity.MaNhom,
            TenNhom   = entity.TenNhom,
            ThuTu     = entity.ThuTu,
            IsActive  = entity.IsActive
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, NhomchtieuFormViewModel vm)
    {
        if (await _repo.ExistsMaAsync(vm.MaNhom, id))
            ModelState.AddModelError(nameof(vm.MaNhom), $"Mã nhóm '{vm.MaNhom}' đã tồn tại.");

        if (!ModelState.IsValid) { await LoadLinhvucAsync(vm.IdLinhVuc); return View(vm); }

        var entity = await _repo.GetByIdAsync(id);
        if (entity == null) return NotFound();

        entity.IdLinhVuc = vm.IdLinhVuc;
        entity.MaNhom    = vm.MaNhom.Trim().ToUpper();
        entity.TenNhom   = vm.TenNhom.Trim();
        entity.ThuTu     = vm.ThuTu;
        entity.IsActive  = vm.IsActive;

        await _repo.UpdateAsync(entity);

        var userId = int.Parse(User.Claims.First(c => c.Type == "UserId").Value);
        await _nhatky.GhiAsync(userId, "Sua", "NhomchtieuThongke", id,
            $"Sửa nhóm: {entity.MaNhom}",
            HttpContext.Connection.RemoteIpAddress?.ToString());

        TempData["Success"] = $"Đã cập nhật nhóm '{entity.TenNhom}'.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var entity = await _repo.GetByIdAsync(id);
        if (entity == null) return NotFound();

        if (entity.MaNhom.EndsWith("/SCT-BCT"))
        {
            TempData["Error"] = $"Nhóm '{entity.MaNhom}' là nhóm chuẩn theo TT34/2022/TT-BCT, không thể ẩn.";
            return RedirectToAction(nameof(Index));
        }

        if (await _repo.HasChitieuAsync(id))
        {
            TempData["Error"] = $"Nhóm '{entity.TenNhom}' đang có chỉ tiêu, không thể ẩn.";
            return RedirectToAction(nameof(Index));
        }

        await _repo.DeleteAsync(id);

        var userId = int.Parse(User.Claims.First(c => c.Type == "UserId").Value);
        await _nhatky.GhiAsync(userId, "Xoa", "NhomchtieuThongke", id,
            $"Ẩn nhóm: {entity.MaNhom}",
            HttpContext.Connection.RemoteIpAddress?.ToString());

        TempData["Success"] = $"Đã ẩn nhóm '{entity.TenNhom}'.";
        return RedirectToAction(nameof(Index));
    }

    private async Task LoadLinhvucAsync(int? selected = null)
    {
        var linhvucs = await _linhvucRepo.GetAllLinhvucAsync();
        ViewBag.LinhvucList = new SelectList(linhvucs, "Id", "TenLinhVuc", selected);
    }
}
