using CongthuongHY.Core.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CongthuongHY.Web.ViewComponents;

public class ThongBaoViewComponent : ViewComponent
{
    private readonly IBaocaoRepository  _baocaoRepo;
    private readonly IKyBaocaoRepository _kyRepo;

    public ThongBaoViewComponent(IBaocaoRepository baocaoRepo, IKyBaocaoRepository kyRepo)
    {
        _baocaoRepo = baocaoRepo;
        _kyRepo     = kyRepo;
    }

    public async Task<IViewComponentResult> InvokeAsync()
    {
        var kyDangMo = await _kyRepo.GetDangMoAsync();
        if (kyDangMo == null) return View(0);

        var baocaos = await _baocaoRepo.GetByKyAsync(kyDangMo.Id);

        int count = 0;
        if (UserClaimsPrincipal.IsInRole("Admin") || UserClaimsPrincipal.IsInRole("ChuyenVien"))
            count = baocaos.Count(x => x.TrangThai == "DaGui");
        else if (UserClaimsPrincipal.IsInRole("LanhDaoPhong"))
            count = baocaos.Count(x => x.TrangThai == "KiemTra");
        else if (UserClaimsPrincipal.IsInRole("GiamDoc") || UserClaimsPrincipal.IsInRole("PhoGiamDoc"))
            count = baocaos.Count(x => x.TrangThai == "ChoDuyet");

        return View(count);
    }
}
