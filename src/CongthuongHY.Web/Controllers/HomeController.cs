using System.Diagnostics;
using CongthuongHY.Core.Interfaces;
using CongthuongHY.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CongthuongHY.Web.Controllers;

[Authorize]
public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly ICoquanDonviRepository  _donviRepo;
    private readonly ITaikhoanRepository     _taikhoanRepo;
    private readonly IKyBaocaoRepository     _kyRepo;
    private readonly IBaocaoRepository       _baocaoRepo;
    private readonly IHosoViphamRepository   _viphamRepo;
    private readonly INhatkyRepository       _nhatkyRepo;

    public HomeController(
        ILogger<HomeController> logger,
        ICoquanDonviRepository donviRepo,
        ITaikhoanRepository taikhoanRepo,
        IKyBaocaoRepository kyRepo,
        IBaocaoRepository baocaoRepo,
        IHosoViphamRepository viphamRepo,
        INhatkyRepository nhatkyRepo)
    {
        _logger       = logger;
        _donviRepo    = donviRepo;
        _taikhoanRepo = taikhoanRepo;
        _kyRepo       = kyRepo;
        _baocaoRepo   = baocaoRepo;
        _viphamRepo   = viphamRepo;
        _nhatkyRepo   = nhatkyRepo;
    }

    public async Task<IActionResult> Index()
    {
        var vm = new DashboardViewModel();

        // Đơn vị & tài khoản
        var allDonvi = await _donviRepo.GetAllAsync();
        vm.SoDonViHoatDong = allDonvi.Count(x => x.IsActive);

        var (_, totalTK) = await _taikhoanRepo.GetPagedAsync(1, 1);
        vm.SoTaiKhoan = totalTK;

        // Kỳ báo cáo đang mở
        vm.KyDangMo = await _kyRepo.GetDangMoAsync();

        if (vm.KyDangMo != null)
        {
            var baocaos     = await _baocaoRepo.GetByKyAsync(vm.KyDangMo.Id);
            var chuaNopList = await _baocaoRepo.GetChuaNopAsync(vm.KyDangMo.Id);

            vm.SoDaDuyet  = baocaos.Count(x => x.TrangThai == "DaDuyet");
            vm.SoChoDuyet = baocaos.Count(x => x.TrangThai == "ChoDuyet");
            vm.SoDangXuLy = baocaos.Count(x => x.TrangThai is "DaGui" or "TiepNhan" or "KiemTra");
            vm.SoTraLai   = baocaos.Count(x => x.TrangThai == "YeuCauLaiLai");
            vm.SoChuaNop  = chuaNopList.Count;

            // Việc cần làm theo role
            if (User.IsInRole("Admin") || User.IsInRole("ChuyenVien"))
                vm.BaocaosCanXuLy = baocaos.Where(x => x.TrangThai == "DaGui").Take(5).ToList();
            else if (User.IsInRole("LanhDaoPhong"))
                vm.BaocaosCanXuLy = baocaos.Where(x => x.TrangThai == "KiemTra").Take(5).ToList();
            else if (User.IsInRole("GiamDoc") || User.IsInRole("PhoGiamDoc"))
                vm.BaocaosCanXuLy = baocaos.Where(x => x.TrangThai == "ChoDuyet").Take(5).ToList();

            vm.DonViChuaNopList = chuaNopList
                .Select(x => x.Donvi).Where(x => x != null).Select(x => x!).Take(8).ToList();
        }

        // Nhật ký gần đây
        var (nhatkyItems, _) = await _nhatkyRepo.GetPagedAsync(1, 6);
        vm.NhatkyGanDay = nhatkyItems;

        // Hồ sơ vi phạm
        var (tongVp, dangXl, _, tongPhat) = await _viphamRepo.GetThongKeAsync();
        vm.TongVipham       = tongVp;
        vm.SoViphamDangXuLy = dangXl;
        vm.TongTienPhat     = tongPhat;

        return View(vm);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
        => View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
}
