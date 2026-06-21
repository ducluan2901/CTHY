using CongthuongHY.Core.Entities;
using CongthuongHY.Core.Interfaces;
using CongthuongHY.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CongthuongHY.Web.Controllers;

[Authorize(Roles = "Admin")]
public class TaikhoanNguoidungController : Controller
{
    private readonly ITaikhoanRepository _repo;
    private readonly IQuyentruycapRepository _quyenRepo;
    private readonly ICoquanDonviRepository _donviRepo;
    private readonly INhatkyRepository _nhatky;
    private readonly IPhanQuyenLinhVucRepository _phanQuyenRepo;
    private readonly ILinhvucThongkeRepository _linhvucRepo;

    public TaikhoanNguoidungController(
        ITaikhoanRepository repo,
        IQuyentruycapRepository quyenRepo,
        ICoquanDonviRepository donviRepo,
        INhatkyRepository nhatky,
        IPhanQuyenLinhVucRepository phanQuyenRepo,
        ILinhvucThongkeRepository linhvucRepo)
    {
        _repo          = repo;
        _quyenRepo     = quyenRepo;
        _donviRepo     = donviRepo;
        _nhatky        = nhatky;
        _phanQuyenRepo = phanQuyenRepo;
        _linhvucRepo   = linhvucRepo;
    }

    public async Task<IActionResult> Index(string? search, int? idDonvi, int page = 1)
    {
        const int pageSize = 20;
        var (items, total) = await _repo.GetPagedAsync(page, pageSize, search, idDonvi);

        var rows = new List<TaikhoanRowViewModel>();
        foreach (var u in items)
        {
            var quyens = await _repo.GetQuyenAsync(u.Id);
            rows.Add(new TaikhoanRowViewModel
            {
                Id = u.Id,
                TenDangNhap = u.TenDangNhap,
                HoTen = u.HoTen,
                Email = u.Email,
                SoDienThoai = u.SoDienThoai,
                TrangThai = u.TrangThai,
                TenDonvi = u.Donvi?.TenDonvi ?? "",
                NgayDangNhapCuoi = u.NgayDangNhapCuoi,
                Quyens = quyens
            });
        }

        ViewBag.DonviList = new SelectList(await _donviRepo.GetAllAsync(), "Id", "TenDonvi", idDonvi);

        return View(new TaikhoanIndexViewModel
        {
            Items = rows,
            Total = total,
            Page = page,
            PageSize = pageSize,
            Search = search,
            IdDonvi = idDonvi
        });
    }

    public async Task<IActionResult> Create()
    {
        await LoadSelectLists();
        return View(new TaikhoanCreateViewModel());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(TaikhoanCreateViewModel vm)
    {
        if (await _repo.ExistsTenDangNhapAsync(vm.TenDangNhap))
            ModelState.AddModelError("TenDangNhap", "Tên đăng nhập đã tồn tại trong hệ thống.");

        if (!ModelState.IsValid)
        {
            await LoadSelectLists();
            return View(vm);
        }

        var entity = new TaikhoanNguoidung
        {
            TenDangNhap = vm.TenDangNhap.Trim().ToLower(),
            HoTen = vm.HoTen.Trim(),
            IdDonvi = vm.IdDonvi,
            MatKhau = BCrypt.Net.BCrypt.HashPassword(vm.MatKhau),
            Email = vm.Email?.Trim(),
            SoDienThoai = vm.SoDienThoai?.Trim(),
            TrangThai = "HoatDong",
            BuocDoiMatKhau = vm.BuocDoiMatKhau
        };

        var created = await _repo.CreateAsync(entity);

        if (vm.QuyenIds.Any())
            await _quyenRepo.SetQuyenForNguoidungAsync(created.Id, vm.QuyenIds);

        await _nhatky.GhiAsync(GetCurrentUserId(), "Them", "TaikhoanNguoidung", created.Id,
            $"Tạo tài khoản: {created.TenDangNhap}", HttpContext.Connection.RemoteIpAddress?.ToString());

        TempData["Success"] = $"Đã tạo tài khoản \"{entity.TenDangNhap}\" thành công.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var entity = await _repo.GetByIdAsync(id);
        if (entity == null) return NotFound();

        var currentQuyens = await _quyenRepo.GetQuyenIdsByNguoidungAsync(id);
        await LoadSelectLists();

        return View(new TaikhoanEditViewModel
        {
            Id = entity.Id,
            TenDangNhap = entity.TenDangNhap,
            HoTen = entity.HoTen,
            IdDonvi = entity.IdDonvi,
            Email = entity.Email,
            SoDienThoai = entity.SoDienThoai,
            TrangThai = entity.TrangThai,
            QuyenIds = currentQuyens
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, TaikhoanEditViewModel vm)
    {
        if (await _repo.ExistsTenDangNhapAsync(vm.TenDangNhap, id))
            ModelState.AddModelError("TenDangNhap", "Tên đăng nhập đã được dùng bởi tài khoản khác.");

        // Chỉ validate mật khẩu nếu có nhập
        if (!string.IsNullOrEmpty(vm.MatKhauMoi) && vm.MatKhauMoi.Length < 8)
            ModelState.AddModelError("MatKhauMoi", "Mật khẩu tối thiểu 8 ký tự.");

        if (!ModelState.IsValid)
        {
            await LoadSelectLists();
            return View(vm);
        }

        var entity = await _repo.GetByIdAsync(id);
        if (entity == null) return NotFound();

        entity.TenDangNhap = vm.TenDangNhap.Trim().ToLower();
        entity.HoTen = vm.HoTen.Trim();
        entity.IdDonvi = vm.IdDonvi;
        entity.Email = vm.Email?.Trim();
        entity.SoDienThoai = vm.SoDienThoai?.Trim();
        entity.TrangThai = vm.TrangThai;

        if (!string.IsNullOrEmpty(vm.MatKhauMoi))
            entity.MatKhau = BCrypt.Net.BCrypt.HashPassword(vm.MatKhauMoi);

        await _repo.UpdateAsync(entity);
        await _quyenRepo.SetQuyenForNguoidungAsync(id, vm.QuyenIds);

        await _nhatky.GhiAsync(GetCurrentUserId(), "Sua", "TaikhoanNguoidung", id,
            $"Sửa tài khoản: {entity.TenDangNhap}", HttpContext.Connection.RemoteIpAddress?.ToString());

        TempData["Success"] = $"Đã cập nhật tài khoản \"{entity.TenDangNhap}\".";
        return RedirectToAction(nameof(Index));
    }

    // POST: Khóa/Mở khóa tài khoản
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleLock(int id)
    {
        var entity = await _repo.GetByIdAsync(id);
        if (entity == null) return NotFound();

        // Không cho khóa chính mình
        if (entity.Id == GetCurrentUserId())
        {
            TempData["Error"] = "Không thể khóa tài khoản đang đăng nhập.";
            return RedirectToAction(nameof(Index));
        }

        entity.TrangThai = entity.TrangThai == "Khoa" ? "HoatDong" : "Khoa";
        await _repo.UpdateAsync(entity);

        var action = entity.TrangThai == "Khoa" ? "Khóa" : "Mở khóa";
        await _nhatky.GhiAsync(GetCurrentUserId(), action + "TaiKhoan", "TaikhoanNguoidung", id,
            $"{action} tài khoản: {entity.TenDangNhap}", HttpContext.Connection.RemoteIpAddress?.ToString());

        TempData["Success"] = $"Đã {action.ToLower()} tài khoản \"{entity.TenDangNhap}\".";
        return RedirectToAction(nameof(Index));
    }

    // POST: Đặt lại mật khẩu về mặc định (Reset)
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ResetMatKhau(int id)
    {
        var entity = await _repo.GetByIdAsync(id);
        if (entity == null) return NotFound();

        // Mật khẩu mặc định: tên đăng nhập + @2026
        var defaultPass = entity.TenDangNhap + "@2026";
        entity.MatKhau = BCrypt.Net.BCrypt.HashPassword(defaultPass);
        entity.BuocDoiMatKhau = true; // Bắt buộc đổi mật khẩu khi đăng nhập lại
        await _repo.UpdateAsync(entity);

        await _nhatky.GhiAsync(GetCurrentUserId(), "ResetMatKhau", "TaikhoanNguoidung", id,
            $"Đặt lại mật khẩu mặc định: {entity.TenDangNhap}", HttpContext.Connection.RemoteIpAddress?.ToString());

        TempData["Success"] = $"Đã đặt lại mật khẩu cho \"{entity.TenDangNhap}\". Mật khẩu mới: <strong>{defaultPass}</strong>";
        return RedirectToAction(nameof(Index));
    }

    // ── M26: Phân quyền lĩnh vực cho ChuyenVien ─────────────────────────────

    public async Task<IActionResult> PhanQuyenLinhVuc(int id)
    {
        var user = await _repo.GetByIdAsync(id);
        if (user == null) return NotFound();

        var allLinhVucs   = await _linhvucRepo.GetAllAsync();
        var assigned      = await _phanQuyenRepo.GetByUserAsync(id);
        var assignedIds   = assigned.Select(l => l.Id).ToHashSet();

        ViewBag.UserId    = id;
        ViewBag.HoTen     = user.HoTen;
        ViewBag.AllLinhVucs = allLinhVucs;
        ViewBag.AssignedIds = assignedIds;

        return View();
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> PhanQuyenLinhVuc(int id, List<int> idLinhVucs)
    {
        var user = await _repo.GetByIdAsync(id);
        if (user == null) return NotFound();

        await _phanQuyenRepo.SetAsync(id, idLinhVucs ?? new List<int>());

        await _nhatky.GhiAsync(GetCurrentUserId(), "PhanQuyen", "TaikhoanNguoidung", id,
            $"Cập nhật phân quyền lĩnh vực cho {user.HoTen}: {idLinhVucs?.Count ?? 0} lĩnh vực",
            HttpContext.Connection.RemoteIpAddress?.ToString());

        TempData["Success"] = $"Đã cập nhật phân quyền lĩnh vực cho \"{user.HoTen}\".";
        return RedirectToAction(nameof(Index));
    }

    // Helpers
    private async Task LoadSelectLists(int? selectedDonvi = null)
    {
        ViewBag.DonviList = new SelectList(await _donviRepo.GetAllAsync(), "Id", "TenDonvi", selectedDonvi);
        ViewBag.AllQuyens = await _quyenRepo.GetAllAsync();
    }

    private int GetCurrentUserId()
    {
        var claim = User.Claims.FirstOrDefault(c => c.Type == "UserId");
        return claim != null ? int.Parse(claim.Value) : 0;
    }
}
