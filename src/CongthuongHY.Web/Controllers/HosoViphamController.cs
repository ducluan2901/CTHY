using CongthuongHY.Core.Entities;
using CongthuongHY.Core.Interfaces;
using CongthuongHY.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CongthuongHY.Web.Controllers;

[Authorize(Roles = "Admin,GiamDoc,PhoGiamDoc,LanhDaoPhong,ChuyenVien")]
public class HosoViphamController : Controller
{
    private readonly IHosoViphamRepository _repo;
    private readonly INhatkyRepository _nhatky;
    private const int PageSize = 20;

    public HosoViphamController(IHosoViphamRepository repo, INhatkyRepository nhatky)
    {
        _repo = repo;
        _nhatky = nhatky;
    }

    public async Task<IActionResult> Index(
        string? loaiVipham, string? trangThai,
        DateTime? tuNgay, DateTime? denNgay, string? tuKhoa,
        int trang = 1)
    {
        var (items, total) = await _repo.GetPagedAsync(
            trang, PageSize, loaiVipham, trangThai, tuNgay, denNgay, tuKhoa);

        ViewBag.Page       = trang;
        ViewBag.PageSize   = PageSize;
        ViewBag.Total      = total;
        ViewBag.TotalPages = (int)Math.Ceiling(total / (double)PageSize);
        ViewBag.LoaiVipham = loaiVipham;
        ViewBag.TrangThai  = trangThai;
        ViewBag.TuNgay     = tuNgay?.ToString("yyyy-MM-dd");
        ViewBag.DenNgay    = denNgay?.ToString("yyyy-MM-dd");
        ViewBag.TuKhoa     = tuKhoa;

        return View(items);
    }

    public IActionResult Create()
        => View(new HosoViphamFormViewModel { NgayKiemTra = DateTime.Today });

    [HttpPost, ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin,LanhDaoPhong,ChuyenVien")]
    public async Task<IActionResult> Create(HosoViphamFormViewModel vm)
    {
        if (!ModelState.IsValid) return View(vm);

        var uid = int.Parse(User.Claims.First(c => c.Type == "UserId").Value);
        var entity = new HosoVipham
        {
            LoaiVipham     = vm.LoaiVipham,
            TenDonViViPham = vm.TenDonViViPham.Trim(),
            DiaChi         = vm.DiaChi?.Trim(),
            NoiDungVipham  = vm.NoiDungVipham.Trim(),
            NgayKiemTra    = vm.NgayKiemTra,
            HinhThucXuLy   = vm.HinhThucXuLy?.Trim(),
            SoTienPhat     = vm.SoTienPhat,
            TrangThai      = vm.TrangThai,
            IdNguoiTao     = uid,
            NgayTao        = DateTime.Now
        };

        await _repo.CreateAsync(entity);
        await _nhatky.GhiAsync(uid, "Them", "HosoVipham", entity.Id,
            $"Thêm hồ sơ vi phạm: {entity.TenDonViViPham}",
            HttpContext.Connection.RemoteIpAddress?.ToString());

        TempData["Success"] = $"Đã tạo hồ sơ vi phạm '{entity.TenDonViViPham}'.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var entity = await _repo.GetByIdAsync(id);
        if (entity == null) return NotFound();

        return View(new HosoViphamFormViewModel
        {
            Id             = entity.Id,
            LoaiVipham     = entity.LoaiVipham,
            TenDonViViPham = entity.TenDonViViPham,
            DiaChi         = entity.DiaChi,
            NoiDungVipham  = entity.NoiDungVipham,
            NgayKiemTra    = entity.NgayKiemTra,
            HinhThucXuLy   = entity.HinhThucXuLy,
            SoTienPhat     = entity.SoTienPhat,
            TrangThai      = entity.TrangThai
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin,LanhDaoPhong,ChuyenVien")]
    public async Task<IActionResult> Edit(int id, HosoViphamFormViewModel vm)
    {
        if (!ModelState.IsValid) return View(vm);

        var entity = await _repo.GetByIdAsync(id);
        if (entity == null) return NotFound();

        entity.LoaiVipham     = vm.LoaiVipham;
        entity.TenDonViViPham = vm.TenDonViViPham.Trim();
        entity.DiaChi         = vm.DiaChi?.Trim();
        entity.NoiDungVipham  = vm.NoiDungVipham.Trim();
        entity.NgayKiemTra    = vm.NgayKiemTra;
        entity.HinhThucXuLy   = vm.HinhThucXuLy?.Trim();
        entity.SoTienPhat     = vm.SoTienPhat;
        entity.TrangThai      = vm.TrangThai;

        await _repo.UpdateAsync(entity);

        var uid = int.Parse(User.Claims.First(c => c.Type == "UserId").Value);
        await _nhatky.GhiAsync(uid, "Sua", "HosoVipham", id,
            $"Sửa hồ sơ: {entity.TenDonViViPham} → {entity.TrangThai}",
            HttpContext.Connection.RemoteIpAddress?.ToString());

        TempData["Success"] = "Đã cập nhật hồ sơ vi phạm.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> ChiTiet(int id)
    {
        var entity = await _repo.GetByIdAsync(id);
        if (entity == null) return NotFound();
        return View(entity);
    }

    [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var entity = await _repo.GetByIdAsync(id);
        if (entity == null) return NotFound();

        await _repo.DeleteAsync(id);

        var uid = int.Parse(User.Claims.First(c => c.Type == "UserId").Value);
        await _nhatky.GhiAsync(uid, "Xoa", "HosoVipham", id,
            $"Xóa hồ sơ: {entity.TenDonViViPham}",
            HttpContext.Connection.RemoteIpAddress?.ToString());

        TempData["Success"] = "Đã xóa hồ sơ vi phạm.";
        return RedirectToAction(nameof(Index));
    }
}
