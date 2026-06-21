using CongthuongHY.Core.Entities;
using CongthuongHY.Core.Interfaces;
using CongthuongHY.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CongthuongHY.Web.Controllers;

[Authorize(Roles = "Admin,LanhDaoPhong,ChuyenVien")]
public class KyBaocaoController : Controller
{
    private readonly IKyBaocaoRepository _repo;
    private readonly INhatkyRepository _nhatky;
    private readonly IBaocaoRepository _baocaoRepo;
    private readonly IEmailService _email;

    public KyBaocaoController(
        IKyBaocaoRepository repo,
        INhatkyRepository nhatky,
        IBaocaoRepository baocaoRepo,
        IEmailService email)
    {
        _repo       = repo;
        _nhatky     = nhatky;
        _baocaoRepo = baocaoRepo;
        _email      = email;
    }

    public async Task<IActionResult> Index()
    {
        var items = await _repo.GetAllAsync();
        return View(items);
    }

    [Authorize(Roles = "Admin,LanhDaoPhong")]
    public IActionResult Create()
    {
        return View(new KyBaocaoFormViewModel());
    }

    [Authorize(Roles = "Admin,LanhDaoPhong")]
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(KyBaocaoFormViewModel vm)
    {
        if (vm.DenNgay < vm.TuNgay)
            ModelState.AddModelError(nameof(vm.DenNgay), "Đến ngày phải sau Từ ngày.");
        if (vm.HanNopBaocao < vm.TuNgay)
            ModelState.AddModelError(nameof(vm.HanNopBaocao), "Hạn nộp phải sau Từ ngày.");

        if (!ModelState.IsValid) return View(vm);

        var userId = int.Parse(User.Claims.First(c => c.Type == "UserId").Value);
        var entity = new KyBaocao
        {
            TenKy = vm.TenKy.Trim(),
            LoaiKy = vm.LoaiKy,
            TuNgay = vm.TuNgay,
            DenNgay = vm.DenNgay,
            HanNopBaocao = vm.HanNopBaocao,
            TrangThai = "Mo",
            IdNguoiTao = userId,
            NgayTao = DateTime.Now
        };

        await _repo.CreateAsync(entity);
        await _nhatky.GhiAsync(userId, "Them", "KyBaocao", entity.Id,
            $"Tạo kỳ báo cáo: {entity.TenKy}",
            HttpContext.Connection.RemoteIpAddress?.ToString());

        TempData["Success"] = $"Đã tạo kỳ báo cáo '{entity.TenKy}'.";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Admin,LanhDaoPhong")]
    public async Task<IActionResult> Edit(int id)
    {
        var entity = await _repo.GetByIdAsync(id);
        if (entity == null) return NotFound();

        return View(new KyBaocaoFormViewModel
        {
            Id = entity.Id,
            TenKy = entity.TenKy,
            LoaiKy = entity.LoaiKy,
            TuNgay = entity.TuNgay,
            DenNgay = entity.DenNgay,
            HanNopBaocao = entity.HanNopBaocao,
            TrangThai = entity.TrangThai
        });
    }

    [Authorize(Roles = "Admin,LanhDaoPhong")]
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, KyBaocaoFormViewModel vm)
    {
        if (vm.DenNgay < vm.TuNgay)
            ModelState.AddModelError(nameof(vm.DenNgay), "Đến ngày phải sau Từ ngày.");
        if (vm.HanNopBaocao < vm.TuNgay)
            ModelState.AddModelError(nameof(vm.HanNopBaocao), "Hạn nộp phải sau Từ ngày.");

        if (!ModelState.IsValid) return View(vm);

        var entity = await _repo.GetByIdAsync(id);
        if (entity == null) return NotFound();

        // Không cho phép mở lại kỳ đã đóng
        if (entity.TrangThai == "DaDong" && vm.TrangThai != "DaDong")
        {
            ModelState.AddModelError(nameof(vm.TrangThai), "Kỳ đã đóng không thể mở lại.");
            return View(vm);
        }

        entity.TenKy = vm.TenKy.Trim();
        entity.LoaiKy = vm.LoaiKy;
        entity.TuNgay = vm.TuNgay;
        entity.DenNgay = vm.DenNgay;
        entity.HanNopBaocao = vm.HanNopBaocao;
        entity.TrangThai = vm.TrangThai;

        await _repo.UpdateAsync(entity);

        var userId = int.Parse(User.Claims.First(c => c.Type == "UserId").Value);
        await _nhatky.GhiAsync(userId, "Sua", "KyBaocao", id,
            $"Cập nhật kỳ: {entity.TenKy} → {entity.TrangThai}",
            HttpContext.Connection.RemoteIpAddress?.ToString());

        TempData["Success"] = $"Đã cập nhật kỳ báo cáo '{entity.TenKy}'.";
        return RedirectToAction(nameof(Index));
    }

    // POST: chuyển trạng thái nhanh (Mo → DangThuThap → DaDong)
    [Authorize(Roles = "Admin,LanhDaoPhong")]
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ChuyenTrangThai(int id, string trangThai)
    {
        var entity = await _repo.GetByIdAsync(id);
        if (entity == null) return NotFound();

        var allowed = new Dictionary<string, string>
        {
            ["Mo"] = "DangThuThap",
            ["DangThuThap"] = "DaDong"
        };

        if (!allowed.TryGetValue(entity.TrangThai, out var next) || next != trangThai)
        {
            TempData["Error"] = "Chuyển trạng thái không hợp lệ.";
            return RedirectToAction(nameof(Index));
        }

        entity.TrangThai = trangThai;
        await _repo.UpdateAsync(entity);

        var userId = int.Parse(User.Claims.First(c => c.Type == "UserId").Value);
        await _nhatky.GhiAsync(userId, "Sua", "KyBaocao", id,
            $"Chuyển trạng thái: {entity.TenKy} → {trangThai}",
            HttpContext.Connection.RemoteIpAddress?.ToString());

        TempData["Success"] = $"Đã chuyển kỳ '{entity.TenKy}' sang trạng thái '{trangThai}'.";
        return RedirectToAction(nameof(Index));
    }

    // ── M25: Gửi email nhắc nhở đơn vị chưa nộp ─────────────────────────────

    [Authorize(Roles = "Admin,LanhDaoPhong")]
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> GuiNhacNho(int id)
    {
        var ky = await _repo.GetByIdAsync(id);
        if (ky == null) return NotFound();

        if (!_email.IsConfigured)
        {
            TempData["Error"] = "Chưa cấu hình SMTP. Vui lòng điền Email:SmtpHost trong appsettings.json.";
            return RedirectToAction(nameof(Index));
        }

        var chuaNop = await _baocaoRepo.GetChuaNopAsync(id);
        int soGui = 0, soBoQua = 0, soLoi = 0;

        foreach (var baocao in chuaNop)
        {
            var emailDonvi = baocao.Donvi?.Email;
            if (string.IsNullOrWhiteSpace(emailDonvi)) { soBoQua++; continue; }

            var body = BuildEmailNhacNho(baocao.Donvi!.TenDonvi, ky);
            bool ok = await _email.SendAsync(
                emailDonvi,
                $"[Nhắc nhở] Nộp báo cáo thống kê – {ky.TenKy}",
                body);
            if (ok) soGui++; else soLoi++;
        }

        var userId = int.Parse(User.Claims.First(c => c.Type == "UserId").Value);
        await _nhatky.GhiAsync(userId, "GuiEmail", "KyBaocao", id,
            $"Gửi email nhắc nhở kỳ {ky.TenKy}: {soGui} thành công, {soBoQua} không có email, {soLoi} lỗi",
            HttpContext.Connection.RemoteIpAddress?.ToString());

        TempData["Success"] =
            $"Gửi email nhắc nhở kỳ '{ky.TenKy}': {soGui} thành công" +
            (soBoQua > 0 ? $", {soBoQua} đơn vị không có email" : "") +
            (soLoi > 0 ? $", {soLoi} lỗi" : "") + ".";
        return RedirectToAction(nameof(Index));
    }

    private static string BuildEmailNhacNho(string tenDonvi, CongthuongHY.Core.Entities.KyBaocao ky)
    {
        var han = ky.HanNopBaocao.ToString("dd/MM/yyyy");
        var con = (int)(ky.HanNopBaocao - DateTime.Today).TotalDays;
        var conStr = con > 0 ? $"còn <strong>{con} ngày</strong>" : "<strong style='color:red'>đã quá hạn</strong>";
        return $"""
            <div style="font-family:Arial,sans-serif;max-width:600px;margin:0 auto;border:1px solid #ddd;border-radius:8px;overflow:hidden">
              <div style="background:#1a3c5e;color:#fff;padding:20px 24px">
                <h2 style="margin:0;font-size:18px">Nhắc nhở nộp báo cáo thống kê</h2>
                <p style="margin:4px 0 0;opacity:.8;font-size:13px">CSDL Ngành Công thương Hưng Yên</p>
              </div>
              <div style="padding:24px">
                <p>Kính gửi <strong>{tenDonvi}</strong>,</p>
                <p>Sở Công Thương tỉnh Hưng Yên trân trọng nhắc nhở đơn vị chưa nộp báo cáo thống kê:</p>
                <table style="border-collapse:collapse;width:100%;margin:16px 0">
                  <tr><td style="padding:6px 12px;background:#f5f7fa;border:1px solid #e0e0e0;width:140px">Kỳ báo cáo</td>
                      <td style="padding:6px 12px;border:1px solid #e0e0e0"><strong>{ky.TenKy}</strong></td></tr>
                  <tr><td style="padding:6px 12px;background:#f5f7fa;border:1px solid #e0e0e0">Hạn nộp</td>
                      <td style="padding:6px 12px;border:1px solid #e0e0e0"><strong>{han}</strong> ({conStr})</td></tr>
                </table>
                <p>Đề nghị đơn vị đăng nhập hệ thống và hoàn thành nộp báo cáo trước hạn.</p>
                <p style="margin-top:24px;color:#888;font-size:12px">
                  Email này được gửi tự động từ hệ thống CSDL Công thương Hưng Yên.<br/>
                  Vui lòng không trả lời email này.
                </p>
              </div>
            </div>
            """;
    }
}
