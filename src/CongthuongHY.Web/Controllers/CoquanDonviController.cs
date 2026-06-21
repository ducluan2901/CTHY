using CongthuongHY.Core.Entities;
using CongthuongHY.Core.Interfaces;
using CongthuongHY.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CongthuongHY.Web.Controllers;

[Authorize(Roles = "Admin")]
public class CoquanDonviController : Controller
{
    private readonly ICoquanDonviRepository _repo;
    private readonly INhatkyRepository _nhatky;

    public CoquanDonviController(ICoquanDonviRepository repo, INhatkyRepository nhatky)
    {
        _repo = repo;
        _nhatky = nhatky;
    }

    public async Task<IActionResult> Index()
    {
        var tree = await _repo.GetTreeAsync();
        var all = await _repo.GetAllAsync();

        // Build tree view model
        var roots = all.Where(x => x.IdParent == null)
            .Select(x => MapToViewModel(x, all))
            .ToList();
        return View(roots);
    }

    public async Task<IActionResult> Create()
    {
        await LoadParentSelectList();
        return View(new CoquanDonviViewModel());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CoquanDonviViewModel vm)
    {
        if (await _repo.ExistsMaAsync(vm.MaDonvi))
            ModelState.AddModelError("MaDonvi", "Mã đơn vị đã tồn tại");

        if (!ModelState.IsValid)
        {
            await LoadParentSelectList(vm.IdParent);
            return View(vm);
        }

        var entity = new CoquanDonvi
        {
            MaDonvi = vm.MaDonvi.Trim(),
            TenDonvi = vm.TenDonvi.Trim(),
            IdParent = vm.IdParent,
            CapDonvi = vm.CapDonvi,
            DiaChi = vm.DiaChi?.Trim(),
            DienThoai = vm.DienThoai?.Trim(),
            Email = vm.Email?.Trim(),
            IsActive = true
        };

        var created = await _repo.CreateAsync(entity);
        var userId = GetCurrentUserId();
        await _nhatky.GhiAsync(userId, "Them", "CoquanDonvi", created.Id, $"Thêm đơn vị: {created.TenDonvi}", HttpContext.Connection.RemoteIpAddress?.ToString());

        TempData["Success"] = $"Đã thêm đơn vị \"{entity.TenDonvi}\" thành công.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var entity = await _repo.GetByIdAsync(id);
        if (entity == null) return NotFound();

        await LoadParentSelectList(entity.IdParent, id);
        return View(new CoquanDonviViewModel
        {
            Id = entity.Id,
            MaDonvi = entity.MaDonvi,
            TenDonvi = entity.TenDonvi,
            IdParent = entity.IdParent,
            CapDonvi = entity.CapDonvi,
            DiaChi = entity.DiaChi,
            DienThoai = entity.DienThoai,
            Email = entity.Email,
            IsActive = entity.IsActive,
            TenParent = entity.Parent?.TenDonvi
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, CoquanDonviViewModel vm)
    {
        if (await _repo.ExistsMaAsync(vm.MaDonvi, id))
            ModelState.AddModelError("MaDonvi", "Mã đơn vị đã tồn tại");
        // Không cho đặt parent là chính mình hoặc con của mình
        if (vm.IdParent == id)
            ModelState.AddModelError("IdParent", "Không thể chọn chính đơn vị này làm đơn vị cha");

        if (!ModelState.IsValid)
        {
            await LoadParentSelectList(vm.IdParent, id);
            return View(vm);
        }

        var entity = await _repo.GetByIdAsync(id);
        if (entity == null) return NotFound();

        entity.MaDonvi = vm.MaDonvi.Trim();
        entity.TenDonvi = vm.TenDonvi.Trim();
        entity.IdParent = vm.IdParent;
        entity.CapDonvi = vm.CapDonvi;
        entity.DiaChi = vm.DiaChi?.Trim();
        entity.DienThoai = vm.DienThoai?.Trim();
        entity.Email = vm.Email?.Trim();
        entity.IsActive = vm.IsActive;

        await _repo.UpdateAsync(entity);
        var userId = GetCurrentUserId();
        await _nhatky.GhiAsync(userId, "Sua", "CoquanDonvi", id, $"Sửa đơn vị: {entity.TenDonvi}", HttpContext.Connection.RemoteIpAddress?.ToString());

        TempData["Success"] = $"Đã cập nhật đơn vị \"{entity.TenDonvi}\" thành công.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var entity = await _repo.GetByIdAsync(id);
        if (entity == null) return NotFound();

        if (entity.Children.Any(x => x.IsActive))
        {
            TempData["Error"] = "Không thể xóa đơn vị đang có đơn vị con. Hãy xóa/ẩn các đơn vị con trước.";
            return RedirectToAction(nameof(Index));
        }

        await _repo.DeleteAsync(id);
        var userId = GetCurrentUserId();
        await _nhatky.GhiAsync(userId, "Xoa", "CoquanDonvi", id, $"Ẩn đơn vị: {entity.TenDonvi}", HttpContext.Connection.RemoteIpAddress?.ToString());

        TempData["Success"] = $"Đã ẩn đơn vị \"{entity.TenDonvi}\".";
        return RedirectToAction(nameof(Index));
    }

    // Helpers
    private static CoquanDonviViewModel MapToViewModel(CoquanDonvi e, List<CoquanDonvi> all)
    {
        var vm = new CoquanDonviViewModel
        {
            Id = e.Id,
            MaDonvi = e.MaDonvi,
            TenDonvi = e.TenDonvi,
            CapDonvi = e.CapDonvi,
            DiaChi = e.DiaChi,
            DienThoai = e.DienThoai,
            Email = e.Email,
            IsActive = e.IsActive,
            IdParent = e.IdParent
        };
        vm.Children = all.Where(x => x.IdParent == e.Id && x.IsActive)
            .Select(x => MapToViewModel(x, all))
            .ToList();
        return vm;
    }

    private async Task LoadParentSelectList(int? selectedId = null, int? excludeId = null)
    {
        var all = await _repo.GetAllAsync();
        if (excludeId.HasValue)
            all = all.Where(x => x.Id != excludeId.Value).ToList();
        ViewBag.ParentList = new SelectList(all, "Id", "TenDonvi", selectedId);
    }

    private int GetCurrentUserId()
    {
        var claim = User.Claims.FirstOrDefault(c => c.Type == "UserId");
        return claim != null ? int.Parse(claim.Value) : 0;
    }
}
