using CongthuongHY.Core.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CongthuongHY.Web.Controllers;

[Authorize(Roles = "Admin,GiamDoc,PhoGiamDoc")]
public class NhatkyHethongController : Controller
{
    private readonly INhatkyRepository _repo;

    public NhatkyHethongController(INhatkyRepository repo)
    {
        _repo = repo;
    }

    public async Task<IActionResult> Index(
        int? idNguoidung,
        string? hanhDong,
        DateTime? tuNgay,
        DateTime? denNgay,
        int trang = 1)
    {
        const int trangKich = 30;
        var (items, total) = await _repo.GetPagedAsync(trang, trangKich, idNguoidung, hanhDong, tuNgay, denNgay);

        ViewBag.Trang = trang;
        ViewBag.TongTrang = (int)Math.Ceiling(total / (double)trangKich);
        ViewBag.TongBanGhi = total;
        ViewBag.IdNguoidung = idNguoidung;
        ViewBag.HanhDong = hanhDong;
        ViewBag.TuNgay = tuNgay?.ToString("yyyy-MM-dd");
        ViewBag.DenNgay = denNgay?.ToString("yyyy-MM-dd");

        return View(items);
    }
}
