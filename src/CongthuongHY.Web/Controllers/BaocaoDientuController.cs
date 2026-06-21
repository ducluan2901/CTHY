using CongthuongHY.Core.Entities;
using CongthuongHY.Core.Interfaces;
using CongthuongHY.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CongthuongHY.Web.Controllers;

[Authorize]
public class BaocaoDientuController : Controller
{
    private readonly IBaocaoRepository _baocaoRepo;
    private readonly IKyBaocaoRepository _kyRepo;
    private readonly IDanhmucChitieuRepository _chitieuRepo;
    private readonly INhatkyRepository _nhatky;
    private readonly IPhanQuyenLinhVucRepository _phanQuyenRepo;

    public BaocaoDientuController(
        IBaocaoRepository baocaoRepo,
        IKyBaocaoRepository kyRepo,
        IDanhmucChitieuRepository chitieuRepo,
        INhatkyRepository nhatky,
        IPhanQuyenLinhVucRepository phanQuyenRepo)
    {
        _baocaoRepo   = baocaoRepo;
        _kyRepo       = kyRepo;
        _chitieuRepo  = chitieuRepo;
        _nhatky       = nhatky;
        _phanQuyenRepo = phanQuyenRepo;
    }

    // Trang chủ M09: cán bộ cơ sở xem trạng thái báo cáo của đơn vị mình
    [Authorize(Roles = "CanBoCoso,ChuyenVien,LanhDaoPhong,GiamDoc,PhoGiamDoc,Admin")]
    public async Task<IActionResult> Index()
    {
        var donviId = int.Parse(User.Claims.First(c => c.Type == "DonviId").Value);
        var isCanBo = User.IsInRole("CanBoCoso");

        List<BaocaoDientu> baocaos;
        if (isCanBo)
        {
            // Cán bộ cơ sở chỉ xem báo cáo của đơn vị mình
            baocaos = await _baocaoRepo.GetByDonviAsync(donviId);
        }
        else
        {
            // Cán bộ Sở xem kỳ đang mở (M10 sẽ mở rộng)
            var ky = await _kyRepo.GetDangMoAsync();
            baocaos = ky != null ? await _baocaoRepo.GetByKyAsync(ky.Id) : new();
        }

        var vms = baocaos.Select(b => new BaocaoIndexViewModel
        {
            Id        = b.Id,
            TenDonvi  = b.Donvi?.TenDonvi ?? "",
            TenKy     = b.KyBaocao?.TenKy ?? "",
            LoaiKy    = b.KyBaocao?.LoaiKy ?? "",
            TrangThai = b.TrangThai,
            NgayGui   = b.NgayGui,
            NgayDuyet = b.NgayDuyet,
            HanNop    = b.KyBaocao?.HanNopBaocao ?? DateTime.MaxValue,
            LanGui    = b.LanGui
        }).ToList();

        // Kỳ đang mở để hiển thị thông tin
        ViewBag.KyDangMo = await _kyRepo.GetDangMoAsync();
        ViewBag.IsCanBo  = isCanBo;
        ViewBag.DonviId  = donviId;
        return View(vms);
    }

    // Tạo bản nháp hoặc mở bản nháp đã có
    [Authorize(Roles = "CanBoCoso,ChuyenVien")]
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> TaoBanNhap(int idKy)
    {
        var donviId = int.Parse(User.Claims.First(c => c.Type == "DonviId").Value);
        var userId  = int.Parse(User.Claims.First(c => c.Type == "UserId").Value);

        var ky = await _kyRepo.GetByIdAsync(idKy);
        if (ky == null || ky.TrangThai == "DaDong")
        {
            TempData["Error"] = "Kỳ báo cáo không tồn tại hoặc đã đóng.";
            return RedirectToAction(nameof(Index));
        }

        var existing = await _baocaoRepo.GetByDonviKyAsync(donviId, idKy);
        if (existing != null)
            return RedirectToAction(nameof(NhapSolieu), new { id = existing.Id });

        var baocao = await _baocaoRepo.CreateAsync(new BaocaoDientu
        {
            IdDonvi    = donviId,
            IdKyBaocao = idKy,
            TrangThai  = "DuThao",
            IdNguoiGui = userId,
            NgayTao    = DateTime.Now,
            LanGui     = 1
        });

        await _nhatky.GhiAsync(userId, "Them", "BaocaoDientu", baocao.Id,
            $"Tạo bản nháp kỳ: {ky.TenKy}",
            HttpContext.Connection.RemoteIpAddress?.ToString());

        return RedirectToAction(nameof(NhapSolieu), new { id = baocao.Id });
    }

    // GET: form nhập số liệu
    [Authorize(Roles = "CanBoCoso,ChuyenVien")]
    public async Task<IActionResult> NhapSolieu(int id)
    {
        var baocao = await _baocaoRepo.GetByIdAsync(id);
        if (baocao == null) return NotFound();

        var donviId = int.Parse(User.Claims.First(c => c.Type == "DonviId").Value);
        if (baocao.IdDonvi != donviId && !User.IsInRole("Admin"))
            return Forbid();

        if (baocao.TrangThai != "DuThao" && baocao.TrangThai != "YeuCauLaiLai")
        {
            TempData["Info"] = "Báo cáo đã gửi, không thể chỉnh sửa.";
            return RedirectToAction(nameof(XemBaocao), new { id });
        }

        var vm = await BuildNhapViewModel(baocao);
        return View(vm);
    }

    // POST: lưu số liệu (bản nháp)
    [Authorize(Roles = "CanBoCoso,ChuyenVien")]
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> LuuNhap(int id)
    {
        var baocao = await _baocaoRepo.GetByIdAsync(id);
        if (baocao == null) return NotFound();

        var donviId = int.Parse(User.Claims.First(c => c.Type == "DonviId").Value);
        if (baocao.IdDonvi != donviId && !User.IsInRole("Admin"))
            return Forbid();

        if (baocao.TrangThai != "DuThao" && baocao.TrangThai != "YeuCauLaiLai")
        {
            TempData["Error"] = "Báo cáo đã gửi, không thể chỉnh sửa.";
            return RedirectToAction(nameof(Index));
        }

        var userId = int.Parse(User.Claims.First(c => c.Type == "UserId").Value);
        await SaveSolieuCotFromForm(id, userId, "Luu", baocao.LanGui);

        await _nhatky.GhiAsync(userId, "Sua", "BaocaoDientu", id,
            "Lưu bản nháp số liệu",
            HttpContext.Connection.RemoteIpAddress?.ToString());

        TempData["Success"] = "Đã lưu bản nháp.";
        return RedirectToAction(nameof(NhapSolieu), new { id });
    }

    // POST: gửi báo cáo
    [Authorize(Roles = "CanBoCoso,ChuyenVien")]
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> GuiBaocao(int id)
    {
        var baocao = await _baocaoRepo.GetByIdAsync(id);
        if (baocao == null) return NotFound();

        var donviId = int.Parse(User.Claims.First(c => c.Type == "DonviId").Value);
        if (baocao.IdDonvi != donviId && !User.IsInRole("Admin"))
            return Forbid();

        if (baocao.TrangThai != "DuThao" && baocao.TrangThai != "YeuCauLaiLai")
        {
            TempData["Error"] = "Trạng thái báo cáo không hợp lệ để gửi.";
            return RedirectToAction(nameof(Index));
        }

        var userId = int.Parse(User.Claims.First(c => c.Type == "UserId").Value);
        await SaveSolieuCotFromForm(id, userId, "Gui", baocao.LanGui);

        baocao.TrangThai  = "DaGui";
        baocao.NgayGui    = DateTime.Now;
        baocao.IdNguoiGui = userId;
        if (baocao.LanGui < 1) baocao.LanGui = 1;
        await _baocaoRepo.UpdateAsync(baocao);

        await _nhatky.GhiAsync(userId, "Them", "BaocaoDientu", id,
            $"Gửi báo cáo lần {baocao.LanGui}",
            HttpContext.Connection.RemoteIpAddress?.ToString());

        TempData["Success"] = "Đã gửi báo cáo thành công!";
        return RedirectToAction(nameof(Index));
    }

    private async Task SaveSolieuCotFromForm(int idBaocao, int userId, string hanhDong = "Luu", int lanGui = 1)
    {
        var form = Request.Form;
        var solieuCots = new List<CongthuongHY.Core.Entities.ChitieuSolieuCot>();
        var solieuLegacy = new List<ChitieuSolieu>();

        // Parse "sol_{chitieuId}_{cotName}" fields
        var firstCotPerChitieu = new Dictionary<int, decimal?>();
        foreach (var key in form.Keys.Where(k => k.StartsWith("sol_")))
        {
            var parts = key.Split('_');
            if (parts.Length != 3) continue;
            if (!int.TryParse(parts[1], out var chitieuId)) continue;
            var cotName = parts[2];
            decimal? val = null;
            var raw = form[key].FirstOrDefault();
            if (!string.IsNullOrWhiteSpace(raw) && decimal.TryParse(raw,
                System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture, out var parsed))
                val = parsed;

            solieuCots.Add(new CongthuongHY.Core.Entities.ChitieuSolieuCot
            {
                IdChitieu = chitieuId,
                MaCot = cotName,
                GiaTri = val,
                IdNguoiCapNhat = userId
            });

            // track first input col for legacy ChitieuSolieu
            if (!firstCotPerChitieu.ContainsKey(chitieuId) && val.HasValue)
                firstCotPerChitieu[chitieuId] = val;
        }

        // Snapshot existing values for diff BEFORE delete+insert
        var existing = await _baocaoRepo.GetSolieuCotAsync(idBaocao);
        var existingMap = existing.ToDictionary(x => (x.IdChitieu, x.MaCot), x => x.GiaTri);

        await _baocaoRepo.SaveSolieuCotAsync(idBaocao, solieuCots);

        // Compute and persist diffs
        var now = DateTime.Now;
        var histories = solieuCots
            .Where(c =>
            {
                existingMap.TryGetValue((c.IdChitieu, c.MaCot), out var old);
                return old != c.GiaTri;
            })
            .Select(c =>
            {
                existingMap.TryGetValue((c.IdChitieu, c.MaCot), out var old);
                return new ChitieuSolieuHistory
                {
                    IdBaocao   = idBaocao,
                    IdChitieu  = c.IdChitieu,
                    MaCot      = c.MaCot,
                    GiaTriCu   = old,
                    GiaTriMoi  = c.GiaTri,
                    IdNguoiSua = userId,
                    NgaySua    = now,
                    HanhDong   = hanhDong,
                    LanGui     = lanGui
                };
            }).ToList();

        await _baocaoRepo.SaveSolieuHistoryAsync(histories);

        // Keep ChitieuSolieu in sync for M15 TongHop backward compat
        foreach (var (ctId, v) in firstCotPerChitieu)
            solieuLegacy.Add(new ChitieuSolieu
            {
                IdChitieu = ctId,
                SoLieuHienTrang = v,
                IdNguoiCapNhat = userId,
                NgayCapNhat = DateTime.Now
            });
        await _baocaoRepo.SaveSolieuAsync(idBaocao, solieuLegacy);
    }

    // GET: lịch sử thay đổi số liệu
    [Authorize(Roles = "CanBoCoso,ChuyenVien,LanhDaoPhong,GiamDoc,PhoGiamDoc,Admin")]
    public async Task<IActionResult> LichSuSolieu(int id)
    {
        var baocao = await _baocaoRepo.GetByIdAsync(id);
        if (baocao == null) return NotFound();

        var donviId = int.Parse(User.Claims.First(c => c.Type == "DonviId").Value);
        bool isSo = !User.IsInRole("CanBoCoso");
        if (baocao.IdDonvi != donviId && !isSo) return Forbid();

        var history = await _baocaoRepo.GetSolieuHistoryAsync(id);
        var nhatky  = await _nhatky.GetByBanghiAsync("BaocaoDientu", id);

        ViewBag.Baocao = baocao;
        ViewBag.Nhatky = nhatky;
        return View(history);
    }

    // GET: xem báo cáo đã gửi (read-only)
    public async Task<IActionResult> XemBaocao(int id)
    {
        var baocao = await _baocaoRepo.GetByIdAsync(id);
        if (baocao == null) return NotFound();

        // Chỉ cho phép xem đơn vị mình hoặc Sở
        var donviId = int.Parse(User.Claims.First(c => c.Type == "DonviId").Value);
        bool isSo   = User.IsInRole("Admin") || User.IsInRole("GiamDoc") || User.IsInRole("PhoGiamDoc")
                   || User.IsInRole("LanhDaoPhong") || User.IsInRole("ChuyenVien");
        if (baocao.IdDonvi != donviId && !isSo)
            return Forbid();

        var vm      = await BuildNhapViewModel(baocao);
        ViewBag.ReadOnly = true;
        return View("NhapSolieu", vm);
    }

    // ── M10: Duyệt báo cáo tại Sở ────────────────────────────────────────────

    // GET: danh sách báo cáo cần duyệt
    [Authorize(Roles = "Admin,GiamDoc,PhoGiamDoc,LanhDaoPhong,ChuyenVien")]
    public async Task<IActionResult> DanhSachDuyet(int? idKy, string? trangThai)
    {
        var allKy = await _kyRepo.GetAllAsync();

        // Mặc định chọn kỳ đang mở hoặc kỳ mới nhất
        var kyChon = idKy.HasValue
            ? allKy.FirstOrDefault(k => k.Id == idKy)
            : allKy.FirstOrDefault(k => k.TrangThai != "DaDong") ?? allKy.FirstOrDefault();

        // M26: ChuyenVien có phân quyền lĩnh vực → chỉ xem báo cáo của lĩnh vực phụ trách
        List<int> linhVucFilter = new();
        if (User.IsInRole("ChuyenVien") && !User.IsInRole("Admin"))
        {
            var userIdStr = User.Claims.FirstOrDefault(c => c.Type == "UserId")?.Value;
            if (int.TryParse(userIdStr, out var uid))
            {
                var lvs = await _phanQuyenRepo.GetByUserAsync(uid);
                linhVucFilter = lvs.Select(l => l.Id).ToList();
            }
        }

        List<BaocaoDientu> baocaos = new();
        if (kyChon != null)
        {
            baocaos = linhVucFilter.Any()
                ? await _baocaoRepo.GetByKyAndLinhVucAsync(kyChon.Id, linhVucFilter, trangThai)
                : await _baocaoRepo.GetByKyFilterAsync(kyChon.Id, trangThai);
        }

        // Tổng đơn vị trong kỳ chưa nộp
        var chuaNop = kyChon != null ? await _baocaoRepo.GetChuaNopAsync(kyChon.Id) : new();

        var vms = baocaos.Select(b => new BaocaoIndexViewModel
        {
            Id             = b.Id,
            TenDonvi       = b.Donvi?.TenDonvi ?? "",
            TenKy          = b.KyBaocao?.TenKy ?? kyChon?.TenKy ?? "",
            LoaiKy         = b.KyBaocao?.LoaiKy ?? "",
            TrangThai      = b.TrangThai,
            NgayGui        = b.NgayGui,
            NgayDuyet      = b.NgayDuyet,
            HanNop         = b.KyBaocao?.HanNopBaocao ?? DateTime.MaxValue,
            LanGui         = b.LanGui,
            LyDoTraLai     = b.LyDoTraLai,
            TenNguoiGui    = b.NguoiGui?.HoTen,
            TenNguoiDuyet  = b.NguoiDuyet?.HoTen
        }).ToList();

        ViewBag.AllKy         = allKy;
        ViewBag.KyChon        = kyChon;
        ViewBag.TrangThai     = trangThai;
        ViewBag.SoChuaNop     = chuaNop.Count;
        ViewBag.LinhVucFilter = linhVucFilter;
        return View(vms);
    }

    // GET: chi tiết báo cáo để duyệt
    [Authorize(Roles = "Admin,GiamDoc,PhoGiamDoc,LanhDaoPhong,ChuyenVien")]
    public async Task<IActionResult> DuyetChitiet(int id)
    {
        var baocao = await _baocaoRepo.GetByIdAsync(id);
        if (baocao == null) return NotFound();

        var vm = await BuildNhapViewModel(baocao);
        ViewBag.ReadOnly    = true;
        ViewBag.ChoPhepDuyet = true;
        ViewBag.TenNguoiGui  = baocao.NguoiGui?.HoTen;
        ViewBag.TenDonvi     = baocao.Donvi?.TenDonvi;
        return View(vm);
    }

    // POST: chuyển trạng thái duyệt (dùng chung cho tất cả bước)
    [Authorize(Roles = "Admin,GiamDoc,PhoGiamDoc,LanhDaoPhong,ChuyenVien")]
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ChuyenTrangThai(int id, string trangThaiMoi, string? lyDo, int? idKy)
    {
        var baocao = await _baocaoRepo.GetByIdAsync(id);
        if (baocao == null) return NotFound();

        var userId = int.Parse(User.Claims.First(c => c.Type == "UserId").Value);

        // Luồng hợp lệ: từ trạng thái hiện tại được phép chuyển sang trạng thái nào
        bool hop_le = (baocao.TrangThai, trangThaiMoi) switch
        {
            ("DaGui",   "TiepNhan")      => User.IsInRole("ChuyenVien") || User.IsInRole("Admin"),
            ("TiepNhan","KiemTra")       => User.IsInRole("ChuyenVien") || User.IsInRole("Admin"),
            ("KiemTra", "ChoDuyet")      => User.IsInRole("LanhDaoPhong") || User.IsInRole("Admin"),
            ("KiemTra", "YeuCauLaiLai")  => User.IsInRole("ChuyenVien") || User.IsInRole("LanhDaoPhong") || User.IsInRole("Admin"),
            ("ChoDuyet","DaDuyet")       => User.IsInRole("GiamDoc") || User.IsInRole("PhoGiamDoc") || User.IsInRole("Admin"),
            ("ChoDuyet","YeuCauLaiLai")  => User.IsInRole("GiamDoc") || User.IsInRole("PhoGiamDoc") || User.IsInRole("Admin"),
            _ => false
        };

        if (!hop_le)
        {
            TempData["Error"] = "Không có quyền thực hiện thao tác này.";
            return RedirectToAction(nameof(DanhSachDuyet), new { idKy });
        }

        if (trangThaiMoi == "YeuCauLaiLai" && string.IsNullOrWhiteSpace(lyDo))
        {
            TempData["Error"] = "Vui lòng nhập lý do trả lại.";
            return RedirectToAction(nameof(DuyetChitiet), new { id });
        }

        baocao.TrangThai = trangThaiMoi;
        if (trangThaiMoi == "YeuCauLaiLai")
        {
            baocao.LyDoTraLai = lyDo;
            baocao.LanGui++;
        }
        else
        {
            baocao.LyDoTraLai = null;
        }

        if (trangThaiMoi == "DaDuyet")
        {
            baocao.NgayDuyet    = DateTime.Now;
            baocao.IdNguoiDuyet = userId;
        }

        await _baocaoRepo.UpdateAsync(baocao);

        var tenTT = trangThaiMoi switch {
            "TiepNhan"     => "Tiếp nhận",
            "KiemTra"      => "Kiểm tra",
            "ChoDuyet"     => "Trình duyệt",
            "DaDuyet"      => "Phê duyệt",
            "YeuCauLaiLai" => "Trả lại",
            _              => trangThaiMoi
        };

        await _nhatky.GhiAsync(userId, tenTT, "BaocaoDientu", id,
            $"{tenTT} báo cáo của {baocao.Donvi?.TenDonvi} – {baocao.KyBaocao?.TenKy}. {lyDo}",
            HttpContext.Connection.RemoteIpAddress?.ToString());

        TempData["Success"] = $"Đã {tenTT} báo cáo thành công.";
        return RedirectToAction(nameof(DanhSachDuyet), new { idKy });
    }

    // ── M27: Tìm kiếm & lọc nâng cao ────────────────────────────────────────

    [Authorize(Roles = "Admin,GiamDoc,PhoGiamDoc,LanhDaoPhong,ChuyenVien")]
    public async Task<IActionResult> TimKiem(
        int? idKy, string? q, string? trangThai, DateTime? ngayTu, DateTime? ngayDen)
    {
        var allKy = await _kyRepo.GetAllAsync();

        List<BaocaoDientu>? results = null;
        bool daTimKiem = idKy.HasValue || !string.IsNullOrWhiteSpace(q)
                      || !string.IsNullOrWhiteSpace(trangThai)
                      || ngayTu.HasValue || ngayDen.HasValue;

        if (daTimKiem)
            results = await _baocaoRepo.SearchAsync(idKy, q, trangThai, ngayTu, ngayDen);

        var vms = results?.Select(b => new BaocaoIndexViewModel
        {
            Id            = b.Id,
            TenDonvi      = b.Donvi?.TenDonvi ?? "",
            TenKy         = b.KyBaocao?.TenKy ?? "",
            LoaiKy        = b.KyBaocao?.LoaiKy ?? "",
            TrangThai     = b.TrangThai,
            NgayGui       = b.NgayGui,
            NgayDuyet     = b.NgayDuyet,
            HanNop        = b.KyBaocao?.HanNopBaocao ?? DateTime.MaxValue,
            LanGui        = b.LanGui,
            LyDoTraLai    = b.LyDoTraLai,
            TenNguoiGui   = b.NguoiGui?.HoTen
        }).ToList();

        ViewBag.AllKy     = allKy;
        ViewBag.Q         = q;
        ViewBag.IdKy      = idKy;
        ViewBag.TrangThai = trangThai;
        ViewBag.NgayTu    = ngayTu?.ToString("yyyy-MM-dd");
        ViewBag.NgayDen   = ngayDen?.ToString("yyyy-MM-dd");
        ViewBag.DaTimKiem = daTimKiem;
        return View(vms);
    }

    // ── Helpers ──────────────────────────────────────────────────────────────

    private async Task<NhapBaocaoViewModel> BuildNhapViewModel(BaocaoDientu baocao)
    {
        var allChitieus = await _chitieuRepo.GetAllAsync(isActive: true);
        var solieuCots  = await _baocaoRepo.GetSolieuCotAsync(baocao.Id);
        var cotConfigs  = await _baocaoRepo.GetAllCotConfigsAsync();

        // (chitieuId, MaCot) → GiaTri
        var solieuCotMap = solieuCots
            .ToDictionary(x => (x.IdChitieu, x.MaCot), x => x.GiaTri);

        var groups = allChitieus
            .GroupBy(ct => ct.LinhVuc)
            .Select(lv => new LinhvucNhapGroup
            {
                IdLinhVuc  = lv.Key?.Id ?? 0,
                MaLinhVuc  = lv.Key?.MaLinhVuc ?? "",
                TenLinhVuc = lv.Key?.TenLinhVuc ?? "Khác",
                Nhoms = lv.GroupBy(ct => ct.NhomChitieu)
                    .Select(nh =>
                    {
                        var maNhom = nh.Key?.MaNhom ?? "";
                        var cols   = cotConfigs.TryGetValue(maNhom, out var c)
                            ? c.Select(x => new CotConfigViewModel
                              {
                                  MaCot = x.MaCot, TenCot = x.TenCot,
                                  ThuTu = x.ThuTu, IsCalculated = x.IsCalculated,
                                  Formula = x.Formula
                              }).ToList()
                            : new List<CotConfigViewModel>();

                        return new NhomNhapGroup
                        {
                            IdNhom     = nh.Key?.Id ?? 0,
                            MaNhom     = maNhom,
                            TenNhom    = nh.Key?.TenNhom ?? "Khác",
                            CotConfigs = cols,
                            Chitieus   = nh.Select(ct =>
                            {
                                var row = new ChitieuNhapRow
                                {
                                    IdChitieu  = ct.Id,
                                    MaChitieu  = ct.MaChitieu,
                                    TenChitieu = ct.TenChitieu,
                                    DonViTinh  = ct.DonViTinh,
                                    LoaiDuLieu = ct.LoaiDuLieu
                                };
                                foreach (var col in cols.Where(x => !x.IsCalculated))
                                {
                                    solieuCotMap.TryGetValue((ct.Id, col.MaCot), out var v);
                                    row.SolieuCots[col.MaCot] = v;
                                }
                                return row;
                            }).OrderBy(r => r.MaChitieu).ToList()
                        };
                    }).OrderBy(n => n.MaNhom).ToList()
            }).OrderBy(lv => lv.MaLinhVuc).ToList();

        return new NhapBaocaoViewModel
        {
            IdBaocao      = baocao.Id,
            TenDonvi      = baocao.Donvi?.TenDonvi ?? "",
            TenKy         = baocao.KyBaocao?.TenKy ?? "",
            HanNop        = baocao.KyBaocao?.HanNopBaocao ?? DateTime.MaxValue,
            TrangThai     = baocao.TrangThai,
            LyDoTraLai    = baocao.LyDoTraLai,
            LanGui        = baocao.LanGui,
            LinhvucGroups = groups
        };
    }

    // ── M15: Tổng hợp số liệu ─────────────────────────────────────────

    [Authorize(Roles = "Admin,GiamDoc,PhoGiamDoc,LanhDaoPhong,ChuyenVien")]
    public async Task<IActionResult> TongHop(int? idKy, string trangThai = "DaDuyet")
    {
        var allKy = await _kyRepo.GetAllAsync();
        if (!allKy.Any())
        {
            TempData["Error"] = "Chưa có kỳ báo cáo nào.";
            return RedirectToAction(nameof(Index));
        }

        KyBaocao ky;
        if (idKy.HasValue)
            ky = allKy.FirstOrDefault(k => k.Id == idKy.Value) ?? allKy.First();
        else
            ky = allKy.FirstOrDefault(k => k.TrangThai == "DangThuThap") ?? allKy.First();

        // Lấy toàn bộ số liệu của kỳ theo trạng thái lọc
        var solieus = await _baocaoRepo.GetSolieuByKyAsync(ky.Id, trangThai == "TatCa" ? null : trangThai);
        var baocaos = await _baocaoRepo.GetByKyFilterAsync(ky.Id, trangThai == "TatCa" ? null : trangThai);
        var chuaNopList = await _baocaoRepo.GetChuaNopAsync(ky.Id);

        // Xây dựng aggregation
        var grouped = solieus
            .Where(s => s.Chitieu != null && s.Chitieu.LinhVuc != null && s.Chitieu.NhomChitieu != null)
            .GroupBy(s => s.Chitieu!.LinhVuc!)
            .OrderBy(g => g.Key.ThuTu)
            .Select(linhvucGrp => new TongHopLinhvucRow
            {
                MaLinhVuc  = linhvucGrp.Key.MaLinhVuc,
                TenLinhVuc = linhvucGrp.Key.TenLinhVuc,
                ThuTu      = linhvucGrp.Key.ThuTu,
                Nhoms = linhvucGrp
                    .GroupBy(s => s.Chitieu!.NhomChitieu!)
                    .OrderBy(g => g.Key.ThuTu)
                    .Select(nhomGrp => new TongHopNhomRow
                    {
                        MaNhom  = nhomGrp.Key.MaNhom,
                        TenNhom = nhomGrp.Key.TenNhom,
                        ThuTu   = nhomGrp.Key.ThuTu,
                        Chitieus = nhomGrp
                            .GroupBy(s => s.Chitieu!)
                            .OrderBy(g => g.Key.ThuTu)
                            .Select(ctGrp => {
                                var vals = ctGrp.Where(s => s.SoLieuHienTrang.HasValue).ToList();
                                var qhVals = ctGrp.Where(s => s.SoLieuQuyHoach.HasValue).ToList();
                                return new TongHopChitieuRow
                                {
                                    IdChitieu          = ctGrp.Key.Id,
                                    MaChitieu          = ctGrp.Key.MaChitieu,
                                    TenChitieu         = ctGrp.Key.TenChitieu,
                                    DonViTinh          = ctGrp.Key.DonViTinh,
                                    ThuTu              = ctGrp.Key.ThuTu,
                                    SoDonViCoSoLieu    = vals.Count,
                                    TongHienTrang      = vals.Any() ? vals.Sum(s => s.SoLieuHienTrang!.Value) : null,
                                    TrungBinhHienTrang = vals.Any() ? vals.Average(s => s.SoLieuHienTrang!.Value) : null,
                                    TongQuyHoach       = qhVals.Any() ? qhVals.Sum(s => s.SoLieuQuyHoach!.Value) : null
                                };
                            }).ToList()
                    }).ToList()
            }).ToList();

        var vm = new TongHopViewModel
        {
            Ky              = ky,
            AllKy           = allKy,
            TrangThaiFilter = trangThai,
            SoDaDuyet       = baocaos.Count,
            SoTong          = baocaos.Count + chuaNopList.Count,
            LinhvucGroups   = grouped,
            DonViChuaNop    = chuaNopList.Select(x => x.Donvi!).Where(x => x != null).ToList(),
            DsDaDuyet       = baocaos
        };

        ViewBag.AllKy = allKy;
        return View(vm);
    }

    [Authorize(Roles = "Admin,GiamDoc,PhoGiamDoc,LanhDaoPhong,ChuyenVien")]
    public async Task<IActionResult> XuatExcel(int idKy, string trangThai = "DaDuyet")
    {
        var ky = await _kyRepo.GetByIdAsync(idKy);
        if (ky == null) return NotFound();

        var solieus = await _baocaoRepo.GetSolieuByKyAsync(idKy, trangThai == "TatCa" ? null : trangThai);
        var baocaos = await _baocaoRepo.GetByKyFilterAsync(idKy, trangThai == "TatCa" ? null : trangThai);

        using var wb = new ClosedXML.Excel.XLWorkbook();

        // ── Sheet 1: Tổng hợp số liệu ──
        var ws = wb.Worksheets.Add("Tổng hợp");
        ws.Cell(1, 1).Value = $"TỔNG HỢP SỐ LIỆU BÁO CÁO – {ky.TenKy.ToUpper()}";
        ws.Range(1, 1, 1, 7).Merge();
        ws.Cell(1, 1).Style.Font.Bold = true;
        ws.Cell(1, 1).Style.Font.FontSize = 14;
        ws.Cell(1, 1).Style.Alignment.Horizontal = ClosedXML.Excel.XLAlignmentHorizontalValues.Center;

        ws.Cell(2, 1).Value = $"Trạng thái lọc: {trangThai}  |  Số đơn vị: {baocaos.Count}  |  Ngày xuất: {DateTime.Now:dd/MM/yyyy HH:mm}";
        ws.Range(2, 1, 2, 7).Merge();
        ws.Cell(2, 1).Style.Font.Italic = true;

        // Header row
        int hr = 4;
        string[] headers = { "Mã CT", "Tên chỉ tiêu", "Đơn vị tính", "Số ĐV có SL", "Tổng hiện trạng", "TB hiện trạng", "Tổng quy hoạch" };
        for (int c = 0; c < headers.Length; c++)
        {
            ws.Cell(hr, c + 1).Value = headers[c];
            ws.Cell(hr, c + 1).Style.Font.Bold = true;
            ws.Cell(hr, c + 1).Style.Fill.BackgroundColor = ClosedXML.Excel.XLColor.FromArgb(31, 73, 125);
            ws.Cell(hr, c + 1).Style.Font.FontColor = ClosedXML.Excel.XLColor.White;
            ws.Cell(hr, c + 1).Style.Border.OutsideBorder = ClosedXML.Excel.XLBorderStyleValues.Thin;
        }

        int row = hr + 1;
        var grouped = solieus
            .Where(s => s.Chitieu?.LinhVuc != null && s.Chitieu?.NhomChitieu != null)
            .GroupBy(s => s.Chitieu!.LinhVuc!)
            .OrderBy(g => g.Key.ThuTu);

        foreach (var lvGrp in grouped)
        {
            // Lĩnh vực header
            ws.Cell(row, 1).Value = $"▶ {lvGrp.Key.MaLinhVuc} – {lvGrp.Key.TenLinhVuc}";
            ws.Range(row, 1, row, 7).Merge();
            ws.Range(row, 1, row, 7).Style.Fill.BackgroundColor = ClosedXML.Excel.XLColor.FromArgb(68, 114, 196);
            ws.Range(row, 1, row, 7).Style.Font.Bold = true;
            ws.Range(row, 1, row, 7).Style.Font.FontColor = ClosedXML.Excel.XLColor.White;
            row++;

            foreach (var nhomGrp in lvGrp.GroupBy(s => s.Chitieu!.NhomChitieu!).OrderBy(g => g.Key.ThuTu))
            {
                // Nhóm header
                ws.Cell(row, 1).Value = $"  {nhomGrp.Key.MaNhom} – {nhomGrp.Key.TenNhom}";
                ws.Range(row, 1, row, 7).Merge();
                ws.Range(row, 1, row, 7).Style.Fill.BackgroundColor = ClosedXML.Excel.XLColor.FromArgb(189, 215, 238);
                ws.Range(row, 1, row, 7).Style.Font.Bold = true;
                row++;

                foreach (var ctGrp in nhomGrp.GroupBy(s => s.Chitieu!).OrderBy(g => g.Key.ThuTu))
                {
                    var vals = ctGrp.Where(s => s.SoLieuHienTrang.HasValue).ToList();
                    var qhVals = ctGrp.Where(s => s.SoLieuQuyHoach.HasValue).ToList();

                    ws.Cell(row, 1).Value = ctGrp.Key.MaChitieu;
                    ws.Cell(row, 2).Value = ctGrp.Key.TenChitieu;
                    ws.Cell(row, 3).Value = ctGrp.Key.DonViTinh ?? "";
                    ws.Cell(row, 4).Value = vals.Count;
                    if (vals.Any()) ws.Cell(row, 5).Value = (double)vals.Sum(s => s.SoLieuHienTrang!.Value);
                    else ws.Cell(row, 5).Value = "—";
                    if (vals.Any()) ws.Cell(row, 6).Value = Math.Round((double)vals.Average(s => s.SoLieuHienTrang!.Value), 4);
                    else ws.Cell(row, 6).Value = "—";
                    if (qhVals.Any()) ws.Cell(row, 7).Value = (double)qhVals.Sum(s => s.SoLieuQuyHoach!.Value);
                    else ws.Cell(row, 7).Value = "—";

                    for (int c = 1; c <= 7; c++)
                        ws.Cell(row, c).Style.Border.OutsideBorder = ClosedXML.Excel.XLBorderStyleValues.Hair;

                    if (row % 2 == 0)
                        ws.Range(row, 1, row, 7).Style.Fill.BackgroundColor = ClosedXML.Excel.XLColor.FromArgb(242, 242, 242);

                    row++;
                }
            }
        }

        ws.Columns().AdjustToContents();
        ws.Column(2).Width = Math.Min(ws.Column(2).Width, 60);

        // ── Sheet 2: Danh sách đơn vị đã nộp ──
        var ws2 = wb.Worksheets.Add("Đơn vị đã nộp");
        ws2.Cell(1, 1).Value = "STT";
        ws2.Cell(1, 2).Value = "Đơn vị báo cáo";
        ws2.Cell(1, 3).Value = "Ngày gửi";
        ws2.Cell(1, 4).Value = "Trạng thái";
        ws2.Cell(1, 5).Value = "Lần gửi";
        ws2.Row(1).Style.Font.Bold = true;
        ws2.Row(1).Style.Fill.BackgroundColor = ClosedXML.Excel.XLColor.FromArgb(31, 73, 125);
        ws2.Row(1).Style.Font.FontColor = ClosedXML.Excel.XLColor.White;

        for (int i = 0; i < baocaos.Count; i++)
        {
            var bc = baocaos[i];
            ws2.Cell(i + 2, 1).Value = i + 1;
            ws2.Cell(i + 2, 2).Value = bc.Donvi?.TenDonvi ?? "";
            ws2.Cell(i + 2, 3).Value = bc.NgayGui?.ToString("dd/MM/yyyy HH:mm") ?? "—";
            ws2.Cell(i + 2, 4).Value = bc.TrangThai;
            ws2.Cell(i + 2, 5).Value = bc.LanGui;
        }
        ws2.Columns().AdjustToContents();

        // Trả về file
        using var ms = new System.IO.MemoryStream();
        wb.SaveAs(ms);
        ms.Position = 0;

        var tenFile = $"TongHop_{ky.TenKy.Replace(" ", "_")}_{DateTime.Now:yyyyMMdd}.xlsx";
        return File(ms.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", tenFile);
    }

    // ── M19: So sánh kỳ báo cáo ──────────────────────────────────────────

    [Authorize(Roles = "Admin,GiamDoc,PhoGiamDoc,LanhDaoPhong,ChuyenVien")]
    public async Task<IActionResult> SoSanhKy(int? idKyMoi, int? idKyCu, string trangThai = "DaDuyet")
    {
        var allKy = await _kyRepo.GetAllAsync();
        if (allKy.Count < 1)
        {
            TempData["Error"] = "Chưa có kỳ báo cáo nào.";
            return RedirectToAction(nameof(TongHop));
        }

        var kyMoi = allKy.FirstOrDefault(k => k.Id == idKyMoi) ?? allKy.First();
        var kyCu  = allKy.FirstOrDefault(k => k.Id == idKyCu)
                    ?? (allKy.Count > 1 ? allKy.Skip(1).First() : allKy.First());

        var solieuMoi  = await _baocaoRepo.GetSolieuCotByKyAsync(kyMoi.Id, trangThai == "TatCa" ? null : trangThai);
        var solieuCu   = await _baocaoRepo.GetSolieuCotByKyAsync(kyCu.Id,  trangThai == "TatCa" ? null : trangThai);
        var cotConfigs = await _baocaoRepo.GetAllCotConfigsAsync();

        // Aggregate sums per (IdChitieu, MaCot)
        var mapMoi = solieuMoi
            .Where(s => s.GiaTri.HasValue)
            .GroupBy(s => (s.IdChitieu, s.MaCot))
            .ToDictionary(g => g.Key, g => g.Sum(x => x.GiaTri!.Value));

        var mapCu = solieuCu
            .Where(s => s.GiaTri.HasValue)
            .GroupBy(s => (s.IdChitieu, s.MaCot))
            .ToDictionary(g => g.Key, g => g.Sum(x => x.GiaTri!.Value));

        // All distinct chitieus from both periods
        var allChitieus = solieuMoi.Select(s => s.Chitieu)
            .Concat(solieuCu.Select(s => s.Chitieu))
            .Where(c => c?.NhomChitieu?.LinhVuc != null)
            .DistinctBy(c => c!.Id)
            .ToList();

        var grouped = allChitieus
            .GroupBy(c => c!.NhomChitieu!.LinhVuc!)
            .OrderBy(g => g.Key.ThuTu)
            .Select(lvGrp => new SoSanhLinhvucRow {
                MaLinhVuc  = lvGrp.Key.MaLinhVuc,
                TenLinhVuc = lvGrp.Key.TenLinhVuc,
                ThuTu      = lvGrp.Key.ThuTu,
                Nhoms = lvGrp
                    .GroupBy(c => c!.NhomChitieu!)
                    .OrderBy(g => g.Key.ThuTu)
                    .Select(nhomGrp => {
                        var maNhom = nhomGrp.Key.MaNhom;
                        cotConfigs.TryGetValue(maNhom, out var cols);
                        var inputCols = (cols ?? new()).Where(c => !c.IsCalculated)
                                                       .OrderBy(c => c.ThuTu).ToList();
                        return new SoSanhNhomRow {
                            MaNhom    = maNhom,
                            TenNhom   = nhomGrp.Key.TenNhom,
                            ThuTu     = nhomGrp.Key.ThuTu,
                            InputCols = inputCols,
                            Chitieus  = nhomGrp.OrderBy(c => c!.ThuTu)
                                .Select(ct => new SoSanhChitieuRow {
                                    IdChitieu  = ct!.Id,
                                    MaChitieu  = ct.MaChitieu,
                                    TenChitieu = ct.TenChitieu,
                                    DonViTinh  = ct.DonViTinh,
                                    ThuTu      = ct.ThuTu,
                                    CotValues  = inputCols.ToDictionary(
                                        col => col.MaCot,
                                        col => new SoSanhCotValues {
                                            KyCu  = mapCu.TryGetValue((ct.Id, col.MaCot), out var cu) ? cu : null,
                                            KyMoi = mapMoi.TryGetValue((ct.Id, col.MaCot), out var moi) ? moi : null
                                        })
                                }).ToList()
                        };
                    }).ToList()
            }).ToList();

        // Top thay đổi
        var topList = new List<(string TenChitieu, string MaCot, string TenCot, decimal Delta, double PhanTram)>();
        foreach (var n in grouped.SelectMany(lv => lv.Nhoms))
            foreach (var ct in n.Chitieus)
                foreach (var col in n.InputCols)
                    if (ct.CotValues.TryGetValue(col.MaCot, out var v) && v.Delta.HasValue && v.PhanTram.HasValue)
                        topList.Add((ct.TenChitieu, col.MaCot, col.TenCot, v.Delta.Value, v.PhanTram.Value));
        var topThayDoi = topList.OrderByDescending(x => Math.Abs(x.PhanTram)).Take(10).ToList();

        return View(new SoSanhViewModel {
            KyMoi           = kyMoi,
            KyCu            = kyCu,
            AllKy           = allKy,
            TrangThaiFilter = trangThai,
            LinhvucGroups   = grouped,
            TopThayDoi      = topThayDoi
        });
    }

    [Authorize(Roles = "Admin,GiamDoc,PhoGiamDoc,LanhDaoPhong,ChuyenVien")]
    public async Task<IActionResult> XuatExcelSoSanh(int idKyMoi, int idKyCu, string trangThai = "DaDuyet")
    {
        var allKy = await _kyRepo.GetAllAsync();
        var kyMoi = allKy.FirstOrDefault(k => k.Id == idKyMoi);
        var kyCu  = allKy.FirstOrDefault(k => k.Id == idKyCu);
        if (kyMoi == null || kyCu == null) return NotFound();

        var solieuMoi  = await _baocaoRepo.GetSolieuCotByKyAsync(kyMoi.Id, trangThai == "TatCa" ? null : trangThai);
        var solieuCu   = await _baocaoRepo.GetSolieuCotByKyAsync(kyCu.Id,  trangThai == "TatCa" ? null : trangThai);
        var cotConfigs = await _baocaoRepo.GetAllCotConfigsAsync();

        var mapMoi = solieuMoi.Where(s => s.GiaTri.HasValue)
            .GroupBy(s => (s.IdChitieu, s.MaCot))
            .ToDictionary(g => g.Key, g => g.Sum(x => x.GiaTri!.Value));
        var mapCu = solieuCu.Where(s => s.GiaTri.HasValue)
            .GroupBy(s => (s.IdChitieu, s.MaCot))
            .ToDictionary(g => g.Key, g => g.Sum(x => x.GiaTri!.Value));

        var allChitieus = solieuMoi.Select(s => s.Chitieu)
            .Concat(solieuCu.Select(s => s.Chitieu))
            .Where(c => c?.NhomChitieu?.LinhVuc != null)
            .DistinctBy(c => c!.Id).ToList();

        using var wb = new ClosedXML.Excel.XLWorkbook();
        var ws = wb.Worksheets.Add("So sánh");

        // Title
        ws.Cell(1, 1).Value = $"SO SÁNH SỐ LIỆU: {kyCu.TenKy} → {kyMoi.TenKy}";
        ws.Range(1, 1, 1, 9).Merge();
        ws.Cell(1, 1).Style.Font.Bold = true;
        ws.Cell(1, 1).Style.Font.FontSize = 13;
        ws.Cell(1, 1).Style.Alignment.Horizontal = ClosedXML.Excel.XLAlignmentHorizontalValues.Center;

        int row = 3;
        foreach (var lv in allChitieus.GroupBy(c => c!.NhomChitieu!.LinhVuc!).OrderBy(g => g.Key.ThuTu))
        {
            ws.Cell(row, 1).Value = $"{lv.Key.MaLinhVuc} – {lv.Key.TenLinhVuc}";
            ws.Range(row, 1, row, 9).Merge();
            ws.Row(row).Style.Font.Bold = true;
            ws.Row(row).Style.Fill.BackgroundColor = ClosedXML.Excel.XLColor.FromHtml("#1e40af");
            ws.Row(row).Style.Font.FontColor = ClosedXML.Excel.XLColor.White;
            row++;

            foreach (var nhomGrp in lv.GroupBy(c => c!.NhomChitieu!).OrderBy(g => g.Key.ThuTu))
            {
                var maNhom = nhomGrp.Key.MaNhom;
                cotConfigs.TryGetValue(maNhom, out var cols);
                var inputCols = (cols ?? new()).Where(c => !c.IsCalculated).OrderBy(c => c.ThuTu).ToList();
                if (!inputCols.Any()) continue;

                ws.Cell(row, 1).Value = $"{nhomGrp.Key.MaNhom} – {nhomGrp.Key.TenNhom}";
                ws.Range(row, 1, row, 9).Merge();
                ws.Row(row).Style.Font.Italic = true;
                ws.Row(row).Style.Fill.BackgroundColor = ClosedXML.Excel.XLColor.FromHtml("#eff6ff");
                row++;

                // Header row
                ws.Cell(row, 1).Value = "Mã CT";
                ws.Cell(row, 2).Value = "Tên chỉ tiêu";
                ws.Cell(row, 3).Value = "ĐVT";
                int col = 4;
                foreach (var c in inputCols)
                {
                    ws.Cell(row, col).Value = $"{c.TenCot} ({kyCu.TenKy})";
                    ws.Cell(row, col + 1).Value = $"{c.TenCot} ({kyMoi.TenKy})";
                    ws.Cell(row, col + 2).Value = $"Chênh lệch";
                    ws.Cell(row, col + 3).Value = $"% thay đổi";
                    col += 4;
                }
                for (int c2 = 1; c2 < col; c2++)
                    ws.Cell(row, c2).Style.Font.Bold = true;
                ws.Row(row).Style.Fill.BackgroundColor = ClosedXML.Excel.XLColor.FromHtml("#dbeafe");
                row++;

                // Data rows
                foreach (var ct in nhomGrp.OrderBy(c => c!.ThuTu))
                {
                    ws.Cell(row, 1).Value = ct!.MaChitieu;
                    ws.Cell(row, 2).Value = ct.TenChitieu;
                    ws.Cell(row, 3).Value = ct.DonViTinh ?? "";
                    col = 4;
                    foreach (var c in inputCols)
                    {
                        mapCu.TryGetValue((ct.Id, c.MaCot), out var vCu);
                        mapMoi.TryGetValue((ct.Id, c.MaCot), out var vMoi);
                        decimal delta = vMoi - vCu;
                        if (vCu  != 0) ws.Cell(row, col).Value     = vCu;  else ws.Cell(row, col).Value     = "—";
                        if (vMoi != 0) ws.Cell(row, col + 1).Value = vMoi; else ws.Cell(row, col + 1).Value = "—";
                        if (vMoi != 0 || vCu != 0) ws.Cell(row, col + 2).Value = delta;
                        else ws.Cell(row, col + 2).Value = "—";
                        if (vCu != 0 && delta != 0)
                        {
                            double pct = (double)(delta / vCu * 100);
                            ws.Cell(row, col + 3).Value = pct;
                            ws.Cell(row, col + 3).Style.NumberFormat.Format = "+0.0%;-0.0%;—";
                            if (pct > 0) ws.Cell(row, col + 3).Style.Font.FontColor = ClosedXML.Excel.XLColor.DarkGreen;
                            else if (pct < 0) ws.Cell(row, col + 3).Style.Font.FontColor = ClosedXML.Excel.XLColor.DarkRed;
                        }
                        else
                            ws.Cell(row, col + 3).Value = "—";
                        col += 4;
                    }
                    row++;
                }
                row++;
            }
        }

        ws.Columns().AdjustToContents();
        using var ms = new System.IO.MemoryStream();
        wb.SaveAs(ms);
        ms.Position = 0;
        var fileName = $"SoSanh_{kyCu.TenKy.Replace(" ","_")}_{kyMoi.TenKy.Replace(" ","_")}_{DateTime.Now:yyyyMMdd}.xlsx";
        return File(ms.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
    }

    // ── M22: Xuất / Nhập mẫu Excel TT34 ─────────────────────────────────

    [Authorize(Roles = "CanBoCoso,ChuyenVien,Admin")]
    public async Task<IActionResult> XuatMauExcel(int idBaocao)
    {
        var baocao = await _baocaoRepo.GetByIdAsync(idBaocao);
        if (baocao == null) return NotFound();

        if (User.IsInRole("CanBoCoso"))
        {
            var donviId = int.Parse(User.Claims.First(c => c.Type == "DonviId").Value);
            if (baocao.IdDonvi != donviId) return Forbid();
        }

        var cotConfigs  = await _baocaoRepo.GetAllCotConfigsAsync();
        var existing    = await _baocaoRepo.GetSolieuCotAsync(idBaocao);
        var chitieus    = await _chitieuRepo.GetAllAsync();

        var existingMap = existing.ToDictionary(x => (x.IdChitieu, x.MaCot), x => x.GiaTri);

        // Group chỉ tiêu by nhóm (MaNhom)
        var chitieuByNhom = chitieus
            .Where(c => c.NhomChitieu != null)
            .GroupBy(c => c.NhomChitieu!.MaNhom)
            .ToDictionary(g => g.Key, g => g.OrderBy(c => c.ThuTu).ToList());

        using var wb = new ClosedXML.Excel.XLWorkbook();

        foreach (var (maNhom, allCols) in cotConfigs.OrderBy(kv => kv.Key))
        {
            var inputCols = allCols.Where(c => !c.IsCalculated).OrderBy(c => c.ThuTu).ToList();
            if (!inputCols.Any()) continue;
            if (!chitieuByNhom.TryGetValue(maNhom, out var nhomChitieus) || !nhomChitieus.Any()) continue;

            var tenNhom   = nhomChitieus.First().NhomChitieu?.TenNhom ?? maNhom;
            var sheetName = $"{maNhom}-{tenNhom}";
            sheetName = string.Concat(sheetName.Select(c => ":/\\*?[]".Contains(c) ? '_' : c));
            if (sheetName.Length > 31) sheetName = sheetName[..31];

            var ws     = wb.Worksheets.Add(sheetName);
            int maxCol = 3 + inputCols.Count;

            // Row 1: Title
            ws.Cell(1, 1).Value = $"NHẬP SỐ LIỆU — {tenNhom.ToUpper()}";
            ws.Range(1, 1, 1, maxCol).Merge();
            ws.Cell(1, 1).Style.Font.Bold = true;
            ws.Cell(1, 1).Style.Font.FontSize = 12;
            ws.Cell(1, 1).Style.Fill.BackgroundColor = ClosedXML.Excel.XLColor.FromHtml("#1e40af");
            ws.Cell(1, 1).Style.Font.FontColor = ClosedXML.Excel.XLColor.White;
            ws.Cell(1, 1).Style.Alignment.Horizontal = ClosedXML.Excel.XLAlignmentHorizontalValues.Center;

            // Row 2: KEY row (used by import to find MaCot per column)
            ws.Cell(2, 1).Value = "_KEY_";
            ws.Cell(2, 2).Value = "IGNORE";
            ws.Cell(2, 3).Value = "IGNORE";
            for (int i = 0; i < inputCols.Count; i++)
                ws.Cell(2, 4 + i).Value = inputCols[i].MaCot;
            ws.Row(2).Style.Font.FontSize = 7;
            ws.Row(2).Style.Font.FontColor = ClosedXML.Excel.XLColor.LightGray;
            ws.Row(2).Height = 8;

            // Row 3: Display header
            ws.Cell(3, 1).Value = "Mã CT";
            ws.Cell(3, 2).Value = "Tên chỉ tiêu";
            ws.Cell(3, 3).Value = "ĐVT";
            for (int i = 0; i < inputCols.Count; i++)
                ws.Cell(3, 4 + i).Value = inputCols[i].TenCot;
            ws.Row(3).Style.Font.Bold = true;
            ws.Row(3).Style.Fill.BackgroundColor = ClosedXML.Excel.XLColor.FromHtml("#dbeafe");

            // Data rows
            int r = 4;
            foreach (var ct in nhomChitieus)
            {
                ws.Cell(r, 1).Value = ct.MaChitieu;
                ws.Cell(r, 2).Value = ct.TenChitieu;
                ws.Cell(r, 3).Value = ct.DonViTinh ?? "";

                // Gray for fixed columns
                for (int c = 1; c <= 3; c++)
                    ws.Cell(r, c).Style.Fill.BackgroundColor = ClosedXML.Excel.XLColor.FromHtml("#f1f5f9");

                for (int i = 0; i < inputCols.Count; i++)
                {
                    var cell = ws.Cell(r, 4 + i);
                    existingMap.TryGetValue((ct.Id, inputCols[i].MaCot), out var v);
                    if (v.HasValue) cell.Value = (double)v.Value;
                    cell.Style.Fill.BackgroundColor = ClosedXML.Excel.XLColor.FromHtml("#fefce8");
                }
                r++;
            }

            ws.Column(1).Width = 11;
            ws.Column(2).Width = 44;
            ws.Column(3).Width = 9;
            for (int i = 0; i < inputCols.Count; i++) ws.Column(4 + i).Width = 16;
            ws.SheetView.FreezeRows(3);
        }

        if (!wb.Worksheets.Any())
        {
            TempData["Error"] = "Chưa có cấu hình cột cho biểu mẫu TT34.";
            return RedirectToAction(nameof(NhapSolieu), new { id = idBaocao });
        }

        using var ms = new System.IO.MemoryStream();
        wb.SaveAs(ms); ms.Position = 0;
        var kyTen = baocao.KyBaocao?.TenKy?.Replace(" ", "_") ?? "baocao";
        return File(ms.ToArray(),
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            $"MauNhapSoLieu_{kyTen}_{DateTime.Now:yyyyMMdd}.xlsx");
    }

    [HttpPost]
    [Authorize(Roles = "CanBoCoso,ChuyenVien,Admin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> NhapTuExcel(int idBaocao, IFormFile? file)
    {
        if (file == null || file.Length == 0)
        {
            TempData["Error"] = "Vui lòng chọn file Excel (.xlsx).";
            return RedirectToAction(nameof(NhapSolieu), new { id = idBaocao });
        }

        var baocao = await _baocaoRepo.GetByIdAsync(idBaocao);
        if (baocao == null) return NotFound();

        if (User.IsInRole("CanBoCoso"))
        {
            var donviId = int.Parse(User.Claims.First(c => c.Type == "DonviId").Value);
            if (baocao.IdDonvi != donviId) return Forbid();
        }

        var chitieus   = await _chitieuRepo.GetAllAsync();
        var chitieuMap = chitieus.ToDictionary(c => c.MaChitieu, c => c);

        var imported = new List<ChitieuSolieuCot>();

        try
        {
            using var stream = file.OpenReadStream();
            using var wb     = new ClosedXML.Excel.XLWorkbook(stream);

            foreach (var ws in wb.Worksheets)
            {
                // Find KEY row (has "_KEY_" in col A)
                int keyRow = -1;
                int lastUsed = ws.LastRowUsed()?.RowNumber() ?? 0;
                for (int ri = 1; ri <= Math.Min(5, lastUsed); ri++)
                {
                    if (ws.Cell(ri, 1).GetString() == "_KEY_") { keyRow = ri; break; }
                }
                if (keyRow < 0) continue;

                // Build column → MaCot mapping
                var colMap = new Dictionary<int, string>();
                int lastCol = ws.LastColumnUsed()?.ColumnNumber() ?? 4;
                for (int ci = 4; ci <= lastCol; ci++)
                {
                    var maCot = ws.Cell(keyRow, ci).GetString();
                    if (!string.IsNullOrWhiteSpace(maCot) && maCot != "IGNORE")
                        colMap[ci] = maCot;
                }
                if (!colMap.Any()) continue;

                // Data starts at keyRow + 2 (keyRow+1 = display header)
                for (int ri = keyRow + 2; ri <= lastUsed; ri++)
                {
                    var maChitieu = ws.Cell(ri, 1).GetString().Trim();
                    if (string.IsNullOrEmpty(maChitieu) || !chitieuMap.ContainsKey(maChitieu)) continue;

                    var idCt = chitieuMap[maChitieu].Id;
                    foreach (var (col, maCot) in colMap)
                    {
                        var cell = ws.Cell(ri, col);
                        if (cell.IsEmpty()) continue;
                        decimal? v = null;
                        if (cell.TryGetValue<double>(out var d)) v = (decimal)d;
                        else if (decimal.TryParse(cell.GetString(),
                                 System.Globalization.NumberStyles.Any,
                                 System.Globalization.CultureInfo.InvariantCulture, out var dec))
                            v = dec;
                        if (v.HasValue)
                            imported.Add(new ChitieuSolieuCot {
                                IdBaocao = idBaocao, IdChitieu = idCt, MaCot = maCot, GiaTri = v
                            });
                    }
                }
            }

            if (!imported.Any())
            {
                TempData["Error"] = "Không tìm thấy dữ liệu hợp lệ. Hãy tải đúng mẫu Excel và nhập vào ô màu vàng.";
                return RedirectToAction(nameof(NhapSolieu), new { id = idBaocao });
            }

            // Merge: import overrides existing, keep cells not in import
            var existing    = await _baocaoRepo.GetSolieuCotAsync(idBaocao);
            var existingMap = existing.ToDictionary(x => (x.IdChitieu, x.MaCot), x => x);
            foreach (var s in imported)
                existingMap[(s.IdChitieu, s.MaCot)] = s;

            await _baocaoRepo.SaveSolieuCotAsync(idBaocao,
                existingMap.Values.Where(x => x.GiaTri.HasValue).ToList());

            var userIdStr = User.Claims.FirstOrDefault(c => c.Type == "UserId")?.Value;
            if (int.TryParse(userIdStr, out var uid))
                await _nhatky.GhiAsync(uid, "NhapTuExcel", "BaocaoDientu", idBaocao,
                    $"Nhập {imported.Count} ô số liệu từ Excel");

            TempData["Success"] = $"Nhập thành công {imported.Count} ô số liệu từ file Excel.";
        }
        catch (Exception ex)
        {
            TempData["Error"] = $"Lỗi đọc file: {ex.Message}";
        }

        return RedirectToAction(nameof(NhapSolieu), new { id = idBaocao });
    }

    // ── M24: In tổng hợp kỳ ──────────────────────────────────────────────────

    [Authorize(Roles = "Admin,GiamDoc,PhoGiamDoc,LanhDaoPhong,ChuyenVien")]
    public async Task<IActionResult> InTongHop(int idKy, string trangThai = "DaDuyet")
    {
        var ky = await _kyRepo.GetByIdAsync(idKy);
        if (ky == null) return NotFound();

        var solieus    = await _baocaoRepo.GetSolieuCotByKyAsync(idKy, trangThai == "TatCa" ? null : trangThai);
        var cotConfigs = await _baocaoRepo.GetAllCotConfigsAsync();
        var baocaos    = await _baocaoRepo.GetByKyFilterAsync(idKy, trangThai == "TatCa" ? null : trangThai);

        // Build sum map and per-chỉ tiêu đơn vị set
        var sumMap    = solieus.Where(s => s.GiaTri.HasValue)
                               .GroupBy(s => (s.IdChitieu, s.MaCot))
                               .ToDictionary(g => g.Key, g => g.Sum(x => x.GiaTri!.Value));

        var donviPerCt = new Dictionary<int, HashSet<int>>();
        foreach (var s in solieus.Where(s => s.Baocao != null))
        {
            if (!donviPerCt.ContainsKey(s.IdChitieu)) donviPerCt[s.IdChitieu] = new HashSet<int>();
            donviPerCt[s.IdChitieu].Add(s.Baocao!.IdDonvi);
        }

        var allChitieus = solieus
            .Select(s => s.Chitieu)
            .Where(c => c?.NhomChitieu?.LinhVuc != null)
            .DistinctBy(c => c!.Id)
            .ToList();

        var grouped = allChitieus
            .GroupBy(c => c!.NhomChitieu!.LinhVuc!)
            .OrderBy(g => g.Key.ThuTu)
            .Select(lvGrp => new InTongHopLinhvucRow {
                MaLinhVuc  = lvGrp.Key.MaLinhVuc,
                TenLinhVuc = lvGrp.Key.TenLinhVuc,
                ThuTu      = lvGrp.Key.ThuTu,
                Nhoms = lvGrp
                    .GroupBy(c => c!.NhomChitieu!)
                    .OrderBy(g => g.Key.ThuTu)
                    .Select(nhomGrp => {
                        var maNhom = nhomGrp.Key.MaNhom;
                        cotConfigs.TryGetValue(maNhom, out var cols);
                        var inputCols = (cols ?? new()).Where(c => !c.IsCalculated)
                                                       .OrderBy(c => c.ThuTu).ToList();
                        return new InTongHopNhomRow {
                            MaNhom    = maNhom,
                            TenNhom   = nhomGrp.Key.TenNhom,
                            ThuTu     = nhomGrp.Key.ThuTu,
                            InputCols = inputCols,
                            Chitieus  = nhomGrp.OrderBy(c => c!.ThuTu).Select(ct => new InTongHopChitieuRow {
                                IdChitieu  = ct!.Id,
                                MaChitieu  = ct.MaChitieu,
                                TenChitieu = ct.TenChitieu,
                                DonViTinh  = ct.DonViTinh,
                                ThuTu      = ct.ThuTu,
                                SoDonVi    = donviPerCt.TryGetValue(ct.Id, out var dv) ? dv.Count : 0,
                                ColSums    = inputCols.ToDictionary(
                                    col => col.MaCot,
                                    col => sumMap.TryGetValue((ct.Id, col.MaCot), out var v) ? v : 0m)
                            }).ToList()
                        };
                    }).ToList()
            }).ToList();

        return View(new InTongHopViewModel {
            Ky              = ky,
            TrangThaiFilter = trangThai,
            SoDonVi         = baocaos.Count,
            NgayIn          = DateTime.Now,
            LinhvucGroups   = grouped
        });
    }

    // ── M23: In báo cáo ───────────────────────────────────────────────────────

    [Authorize(Roles = "CanBoCoso,ChuyenVien,LanhDaoPhong,GiamDoc,PhoGiamDoc,Admin")]
    public async Task<IActionResult> InBaocao(int id)
    {
        var baocao = await _baocaoRepo.GetByIdAsync(id);
        if (baocao == null) return NotFound();

        if (User.IsInRole("CanBoCoso") && !User.IsInRole("Admin"))
        {
            var donviIdStr = User.Claims.FirstOrDefault(c => c.Type == "DonviId")?.Value;
            if (!int.TryParse(donviIdStr, out var donviId) || baocao.IdDonvi != donviId)
                return Forbid();
        }

        var vm = await BuildNhapViewModel(baocao);
        ViewBag.NgayGui       = baocao.NgayGui;
        ViewBag.NgayDuyet     = baocao.NgayDuyet;
        ViewBag.TenNguoiGui   = baocao.NguoiGui?.HoTen;
        ViewBag.TenNguoiDuyet = baocao.NguoiDuyet?.HoTen;
        ViewBag.NgayIn        = DateTime.Now;
        return View(vm);
    }
}
