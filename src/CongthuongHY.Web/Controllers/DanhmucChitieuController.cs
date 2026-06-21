using CongthuongHY.Core.Entities;
using CongthuongHY.Core.Interfaces;
using CongthuongHY.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CongthuongHY.Web.Controllers;

[Authorize(Roles = "Admin,LanhDaoPhong,ChuyenVien")]
public class DanhmucChitieuController : Controller
{
    private readonly IDanhmucChitieuRepository _repo;
    private readonly ILinhvucNhomRepository _linhvucRepo;
    private readonly INhatkyRepository _nhatky;

    public DanhmucChitieuController(
        IDanhmucChitieuRepository repo,
        ILinhvucNhomRepository linhvucRepo,
        INhatkyRepository nhatky)
    {
        _repo = repo;
        _linhvucRepo = linhvucRepo;
        _nhatky = nhatky;
    }

    public async Task<IActionResult> Index(int? idLinhVuc, int? idNhomChitieu, bool? isActive)
    {
        var items = await _repo.GetAllAsync(idLinhVuc, idNhomChitieu, isActive);
        var linhvucs = await _linhvucRepo.GetAllLinhvucAsync();
        var nhoms = await _linhvucRepo.GetAllNhomAsync();

        ViewBag.LinhvucList = new SelectList(linhvucs, "Id", "TenLinhVuc", idLinhVuc);
        ViewBag.NhomList = new SelectList(nhoms, "Id", "TenNhom", idNhomChitieu);
        ViewBag.IdLinhVuc = idLinhVuc;
        ViewBag.IdNhomChitieu = idNhomChitieu;
        ViewBag.IsActive = isActive;

        return View(items);
    }

    // GET: DanhmucChitieu/Create
    [Authorize(Roles = "Admin,LanhDaoPhong")]
    public async Task<IActionResult> Create()
    {
        await LoadDropdownsAsync();
        return View(new DanhmucChitieuFormViewModel());
    }

    // POST: DanhmucChitieu/Create
    [Authorize(Roles = "Admin,LanhDaoPhong")]
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(DanhmucChitieuFormViewModel vm)
    {
        if (await _repo.ExistsMaAsync(vm.MaChitieu))
            ModelState.AddModelError(nameof(vm.MaChitieu), $"Mã chỉ tiêu '{vm.MaChitieu}' đã tồn tại.");

        if (!ModelState.IsValid)
        {
            await LoadDropdownsAsync(vm.IdLinhVuc);
            return View(vm);
        }

        var entity = new DanhmucChitieu
        {
            IdLinhVuc = vm.IdLinhVuc,
            IdNhomChitieu = vm.IdNhomChitieu,
            MaChitieu = vm.MaChitieu.Trim(),
            TenChitieu = vm.TenChitieu.Trim(),
            DonViTinh = vm.DonViTinh?.Trim(),
            LoaiDuLieu = vm.LoaiDuLieu,
            ThuTu = vm.ThuTu,
            GhiChu = vm.GhiChu?.Trim(),
            IsActive = true
        };

        await _repo.CreateAsync(entity);

        var userId = int.Parse(User.Claims.First(c => c.Type == "UserId").Value);
        await _nhatky.GhiAsync(userId, "Them", "DanhmucChitieu", entity.Id,
            $"Thêm chỉ tiêu: {entity.MaChitieu} - {entity.TenChitieu}",
            HttpContext.Connection.RemoteIpAddress?.ToString());

        TempData["Success"] = $"Đã thêm chỉ tiêu '{entity.TenChitieu}' thành công.";
        return RedirectToAction(nameof(Index));
    }

    // GET: DanhmucChitieu/Edit/5
    [Authorize(Roles = "Admin,LanhDaoPhong")]
    public async Task<IActionResult> Edit(int id)
    {
        var entity = await _repo.GetByIdAsync(id);
        if (entity == null) return NotFound();

        await LoadDropdownsAsync(entity.IdLinhVuc);
        return View(new DanhmucChitieuFormViewModel
        {
            Id = entity.Id,
            IdLinhVuc = entity.IdLinhVuc,
            IdNhomChitieu = entity.IdNhomChitieu,
            MaChitieu = entity.MaChitieu,
            TenChitieu = entity.TenChitieu,
            DonViTinh = entity.DonViTinh,
            LoaiDuLieu = entity.LoaiDuLieu,
            ThuTu = entity.ThuTu,
            GhiChu = entity.GhiChu,
            IsActive = entity.IsActive
        });
    }

    // POST: DanhmucChitieu/Edit/5
    [Authorize(Roles = "Admin,LanhDaoPhong")]
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, DanhmucChitieuFormViewModel vm)
    {
        if (await _repo.ExistsMaAsync(vm.MaChitieu, id))
            ModelState.AddModelError(nameof(vm.MaChitieu), $"Mã chỉ tiêu '{vm.MaChitieu}' đã tồn tại.");

        if (!ModelState.IsValid)
        {
            await LoadDropdownsAsync(vm.IdLinhVuc);
            return View(vm);
        }

        var entity = await _repo.GetByIdAsync(id);
        if (entity == null) return NotFound();

        entity.IdLinhVuc = vm.IdLinhVuc;
        entity.IdNhomChitieu = vm.IdNhomChitieu;
        entity.MaChitieu = vm.MaChitieu.Trim();
        entity.TenChitieu = vm.TenChitieu.Trim();
        entity.DonViTinh = vm.DonViTinh?.Trim();
        entity.LoaiDuLieu = vm.LoaiDuLieu;
        entity.ThuTu = vm.ThuTu;
        entity.GhiChu = vm.GhiChu?.Trim();
        entity.IsActive = vm.IsActive;

        await _repo.UpdateAsync(entity);

        var userId = int.Parse(User.Claims.First(c => c.Type == "UserId").Value);
        await _nhatky.GhiAsync(userId, "Sua", "DanhmucChitieu", id,
            $"Sửa chỉ tiêu: {entity.MaChitieu}",
            HttpContext.Connection.RemoteIpAddress?.ToString());

        TempData["Success"] = $"Đã cập nhật chỉ tiêu '{entity.TenChitieu}'.";
        return RedirectToAction(nameof(Index));
    }

    // POST: DanhmucChitieu/Delete/5
    [Authorize(Roles = "Admin")]
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var entity = await _repo.GetByIdAsync(id);
        if (entity == null) return NotFound();

        await _repo.DeleteAsync(id);

        var userId = int.Parse(User.Claims.First(c => c.Type == "UserId").Value);
        await _nhatky.GhiAsync(userId, "Xoa", "DanhmucChitieu", id,
            $"Ẩn chỉ tiêu: {entity.MaChitieu}",
            HttpContext.Connection.RemoteIpAddress?.ToString());

        TempData["Success"] = $"Đã ẩn chỉ tiêu '{entity.TenChitieu}'.";
        return RedirectToAction(nameof(Index));
    }

    // AJAX: lấy nhóm theo lĩnh vực để cascade dropdown
    [HttpGet]
    public async Task<IActionResult> GetNhomByLinhvuc(int idLinhVuc)
    {
        var nhoms = await _linhvucRepo.GetNhomByLinhvucAsync(idLinhVuc);
        return Json(nhoms.Select(n => new { n.Id, n.TenNhom }));
    }

    private async Task LoadDropdownsAsync(int? selectedLinhVuc = null)
    {
        var linhvucs = await _linhvucRepo.GetAllLinhvucAsync();
        ViewBag.LinhvucList = new SelectList(linhvucs, "Id", "TenLinhVuc", selectedLinhVuc);

        var nhoms = selectedLinhVuc.HasValue
            ? await _linhvucRepo.GetNhomByLinhvucAsync(selectedLinhVuc.Value)
            : await _linhvucRepo.GetAllNhomAsync();
        ViewBag.NhomList = new SelectList(nhoms, "Id", "TenNhom");
    }
}
