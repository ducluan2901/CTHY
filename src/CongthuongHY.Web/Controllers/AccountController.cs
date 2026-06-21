using CongthuongHY.Core.Interfaces;
using CongthuongHY.Web.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using BCrypt.Net;

namespace CongthuongHY.Web.Controllers;

public class AccountController : Controller
{
    private readonly ITaikhoanRepository _repo;
    private readonly INhatkyRepository _nhatky;

    public AccountController(ITaikhoanRepository repo, INhatkyRepository nhatky)
    {
        _repo = repo;
        _nhatky = nhatky;
    }

    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true)
            return RedirectToAction("Index", "Home");
        ViewBag.ReturnUrl = returnUrl;
        return View();
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(string tenDangNhap, string matKhau, string? returnUrl = null)
    {
        var user = await _repo.GetByTenDangNhapAsync(tenDangNhap);

        if (user == null || !BCrypt.Net.BCrypt.Verify(matKhau, user.MatKhau))
        {
            ModelState.AddModelError("", "Tên đăng nhập hoặc mật khẩu không đúng.");
            return View();
        }

        if (user.TrangThai == "Khoa")
        {
            ModelState.AddModelError("", "Tài khoản đã bị khóa. Vui lòng liên hệ quản trị viên.");
            return View();
        }

        var quyens = await _repo.GetQuyenAsync(user.Id);
        var claims = new List<Claim>
        {
            new(ClaimTypes.Name, user.HoTen),
            new(ClaimTypes.NameIdentifier, user.TenDangNhap),
            new("UserId", user.Id.ToString()),
            new("DonviId", user.IdDonvi.ToString()),
            new("TenDonvi", user.Donvi?.TenDonvi ?? "")
        };
        foreach (var q in quyens)
            claims.Add(new Claim(ClaimTypes.Role, q));

        var identity = new ClaimsIdentity(claims, "CookieAuth");
        var principal = new ClaimsPrincipal(identity);
        await HttpContext.SignInAsync("CookieAuth", principal);

        // Cập nhật ngày đăng nhập cuối
        user.NgayDangNhapCuoi = DateTime.Now;
        await _repo.UpdateAsync(user);
        await _nhatky.GhiAsync(user.Id, "DangNhap", "TaikhoanNguoidung", user.Id, null, HttpContext.Connection.RemoteIpAddress?.ToString());

        if (user.BuocDoiMatKhau)
            return RedirectToAction("DoiMatKhau");

        if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            return Redirect(returnUrl);
        return RedirectToAction("Index", "Home");
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync("CookieAuth");
        return RedirectToAction("Login");
    }

    [Microsoft.AspNetCore.Authorization.Authorize]
    public IActionResult DoiMatKhau() => View();

    [Microsoft.AspNetCore.Authorization.Authorize]
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DoiMatKhau(string matKhauCu, string matKhauMoi, string xacNhan)
    {
        if (matKhauMoi != xacNhan)
        {
            ModelState.AddModelError("", "Mật khẩu mới và xác nhận không khớp.");
            return View();
        }
        if (matKhauMoi.Length < 8)
        {
            ModelState.AddModelError("", "Mật khẩu mới tối thiểu 8 ký tự.");
            return View();
        }

        var userId = int.Parse(User.Claims.First(c => c.Type == "UserId").Value);
        var user = await _repo.GetByIdAsync(userId);
        if (user == null || !BCrypt.Net.BCrypt.Verify(matKhauCu, user.MatKhau))
        {
            ModelState.AddModelError("", "Mật khẩu hiện tại không đúng.");
            return View();
        }

        user.MatKhau = BCrypt.Net.BCrypt.HashPassword(matKhauMoi);
        user.BuocDoiMatKhau = false;
        await _repo.UpdateAsync(user);
        await _nhatky.GhiAsync(userId, "DoiMatKhau", "TaikhoanNguoidung", userId, null,
            HttpContext.Connection.RemoteIpAddress?.ToString());

        TempData["Success"] = "Đổi mật khẩu thành công!";
        return RedirectToAction("Index", "Home");
    }

    public IActionResult AccessDenied() => View();

    // ── M16: Hồ sơ cá nhân ───────────────────────────────────────────────

    [Authorize]
    public async Task<IActionResult> HoSoCaNhan()
    {
        var userId = int.Parse(User.Claims.First(c => c.Type == "UserId").Value);
        var user = await _repo.GetByIdAsync(userId);
        if (user == null) return RedirectToAction("Login");

        var roles = await _repo.GetQuyenAsync(userId);
        var (nkItems, _) = await _nhatky.GetPagedAsync(1, 10, idNguoidung: userId);

        var vm = new ProfileViewModel
        {
            TenDangNhap      = user.TenDangNhap,
            HoTen            = user.HoTen,
            Email            = user.Email,
            SoDienThoai      = user.SoDienThoai,
            TenDonvi         = user.Donvi?.TenDonvi ?? "",
            TrangThai        = user.TrangThai,
            NgayTao          = user.NgayTao,
            NgayDangNhapCuoi = user.NgayDangNhapCuoi,
            VaiTros          = roles,
            HoatDongGanDay   = nkItems
        };
        return View(vm);
    }

    [Authorize, HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> HoSoCaNhan(ProfileViewModel vm)
    {
        var userId = int.Parse(User.Claims.First(c => c.Type == "UserId").Value);
        var user = await _repo.GetByIdAsync(userId);
        if (user == null) return RedirectToAction("Login");

        if (!ModelState.IsValid)
        {
            var roles = await _repo.GetQuyenAsync(userId);
            var (nkItems, _) = await _nhatky.GetPagedAsync(1, 10, idNguoidung: userId);
            vm.TenDangNhap    = user.TenDangNhap;
            vm.TenDonvi       = user.Donvi?.TenDonvi ?? "";
            vm.TrangThai      = user.TrangThai;
            vm.NgayTao        = user.NgayTao;
            vm.NgayDangNhapCuoi = user.NgayDangNhapCuoi;
            vm.VaiTros        = roles;
            vm.HoatDongGanDay = nkItems;
            return View(vm);
        }

        bool hoTenChanged = user.HoTen != vm.HoTen;
        user.HoTen      = vm.HoTen;
        user.Email       = vm.Email;
        user.SoDienThoai = vm.SoDienThoai;
        await _repo.UpdateAsync(user);
        await _nhatky.GhiAsync(userId, "CapNhatHoSo", "TaikhoanNguoidung", userId, null,
            HttpContext.Connection.RemoteIpAddress?.ToString());

        // Làm mới cookie nếu HoTen thay đổi
        if (hoTenChanged)
        {
            var allRoles = await _repo.GetQuyenAsync(userId);
            var claims = new List<Claim>
            {
                new(ClaimTypes.Name, user.HoTen),
                new(ClaimTypes.NameIdentifier, user.TenDangNhap),
                new("UserId", user.Id.ToString()),
                new("DonviId", user.IdDonvi.ToString()),
                new("TenDonvi", user.Donvi?.TenDonvi ?? "")
            };
            foreach (var r in allRoles) claims.Add(new Claim(ClaimTypes.Role, r));
            var principal = new ClaimsPrincipal(new ClaimsIdentity(claims, "CookieAuth"));
            await HttpContext.SignInAsync("CookieAuth", principal);
        }

        TempData["Success"] = "Cập nhật thông tin thành công!";
        return RedirectToAction(nameof(HoSoCaNhan));
    }
}
