using CongthuongHY.Core.Entities;
using CongthuongHY.Core.Interfaces;
using CongthuongHY.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CongthuongHY.Web.Controllers;

[Authorize(Roles = "Admin,LanhDaoPhong")]
public class LinhvucThongkeController : Controller
{
    private readonly ILinhvucThongkeRepository _repo;
    private readonly INhatkyRepository _nhatky;

    public LinhvucThongkeController(ILinhvucThongkeRepository repo, INhatkyRepository nhatky)
    {
        _repo = repo;
        _nhatky = nhatky;
    }

    public async Task<IActionResult> Index()
        => View(await _repo.GetAllAsync());

    public IActionResult Create()
        => View(new LinhvucFormViewModel());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(LinhvucFormViewModel vm)
    {
        if (await _repo.ExistsMaAsync(vm.MaLinhVuc))
            ModelState.AddModelError(nameof(vm.MaLinhVuc), $"Mã '{vm.MaLinhVuc}' đã tồn tại.");

        if (!ModelState.IsValid) return View(vm);

        var entity = new LinhvucThongke
        {
            MaLinhVuc  = vm.MaLinhVuc.Trim().ToUpper(),
            TenLinhVuc = vm.TenLinhVuc.Trim(),
            ThuTu      = vm.ThuTu,
            IsActive   = true
        };
        await _repo.CreateAsync(entity);

        var uid = int.Parse(User.Claims.First(c => c.Type == "UserId").Value);
        await _nhatky.GhiAsync(uid, "Them", "LinhvucThongke", entity.Id,
            $"Thêm lĩnh vực: {entity.MaLinhVuc} – {entity.TenLinhVuc}",
            HttpContext.Connection.RemoteIpAddress?.ToString());

        TempData["Success"] = $"Đã thêm lĩnh vực '{entity.TenLinhVuc}'.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var entity = await _repo.GetByIdAsync(id);
        if (entity == null) return NotFound();

        ViewBag.SoNhom = entity.NhomChitieus.Count(x => x.IsActive);
        return View(new LinhvucFormViewModel
        {
            Id         = entity.Id,
            MaLinhVuc  = entity.MaLinhVuc,
            TenLinhVuc = entity.TenLinhVuc,
            ThuTu      = entity.ThuTu,
            IsActive   = entity.IsActive
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, LinhvucFormViewModel vm)
    {
        if (await _repo.ExistsMaAsync(vm.MaLinhVuc, id))
            ModelState.AddModelError(nameof(vm.MaLinhVuc), $"Mã '{vm.MaLinhVuc}' đã tồn tại.");

        if (!ModelState.IsValid)
        {
            var ent = await _repo.GetByIdAsync(id);
            ViewBag.SoNhom = ent?.NhomChitieus.Count(x => x.IsActive) ?? 0;
            return View(vm);
        }

        var entity = await _repo.GetByIdAsync(id);
        if (entity == null) return NotFound();

        entity.MaLinhVuc  = vm.MaLinhVuc.Trim().ToUpper();
        entity.TenLinhVuc = vm.TenLinhVuc.Trim();
        entity.ThuTu      = vm.ThuTu;
        entity.IsActive   = vm.IsActive;
        await _repo.UpdateAsync(entity);

        var uid = int.Parse(User.Claims.First(c => c.Type == "UserId").Value);
        await _nhatky.GhiAsync(uid, "Sua", "LinhvucThongke", id,
            $"Sửa lĩnh vực: {entity.MaLinhVuc}",
            HttpContext.Connection.RemoteIpAddress?.ToString());

        TempData["Success"] = $"Đã cập nhật lĩnh vực '{entity.TenLinhVuc}'.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var entity = await _repo.GetByIdAsync(id);
        if (entity == null) return NotFound();

        if (await _repo.HasNhomAsync(id))
        {
            TempData["Error"] = $"Lĩnh vực '{entity.TenLinhVuc}' đang có nhóm chỉ tiêu, không thể ẩn.";
            return RedirectToAction(nameof(Index));
        }

        await _repo.DeleteAsync(id);

        var uid = int.Parse(User.Claims.First(c => c.Type == "UserId").Value);
        await _nhatky.GhiAsync(uid, "Xoa", "LinhvucThongke", id,
            $"Ẩn lĩnh vực: {entity.MaLinhVuc}",
            HttpContext.Connection.RemoteIpAddress?.ToString());

        TempData["Success"] = $"Đã ẩn lĩnh vực '{entity.TenLinhVuc}'.";
        return RedirectToAction(nameof(Index));
    }
}
