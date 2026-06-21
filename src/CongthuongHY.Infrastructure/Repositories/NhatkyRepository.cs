using CongthuongHY.Core.Entities;
using CongthuongHY.Core.Interfaces;
using CongthuongHY.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CongthuongHY.Infrastructure.Repositories;

public class NhatkyRepository : INhatkyRepository
{
    private readonly ApplicationDbContext _db;
    public NhatkyRepository(ApplicationDbContext db) => _db = db;

    public async Task GhiAsync(int idNguoidung, string hanhDong, string tenBang, int? idBanGhi = null, string? moTa = null, string? ip = null)
    {
        _db.NhatkyHethongs.Add(new NhatkyHethong
        {
            IdNguoidung = idNguoidung,
            HanhDong = hanhDong,
            TenBang = tenBang,
            IdBanGhi = idBanGhi,
            MoTa = moTa,
            DiaChiIp = ip,
            ThoiGian = DateTime.Now
        });
        await _db.SaveChangesAsync();
    }

    public async Task<(List<NhatkyHethong> Items, int Total)> GetPagedAsync(int page, int pageSize, int? idNguoidung = null, string? hanhDong = null, DateTime? tuNgay = null, DateTime? denNgay = null)
    {
        var query = _db.NhatkyHethongs.Include(x => x.Nguoidung).AsQueryable();
        if (idNguoidung.HasValue) query = query.Where(x => x.IdNguoidung == idNguoidung.Value);
        if (!string.IsNullOrEmpty(hanhDong)) query = query.Where(x => x.HanhDong == hanhDong);
        if (tuNgay.HasValue) query = query.Where(x => x.ThoiGian >= tuNgay.Value);
        if (denNgay.HasValue) query = query.Where(x => x.ThoiGian <= denNgay.Value.AddDays(1));
        var total = await query.CountAsync();
        var items = await query.OrderByDescending(x => x.ThoiGian).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
        return (items, total);
    }

    public Task<List<NhatkyHethong>> GetByBanghiAsync(string tenBang, int idBanGhi) =>
        _db.NhatkyHethongs
            .Include(x => x.Nguoidung)
            .Where(x => x.TenBang == tenBang && x.IdBanGhi == idBanGhi)
            .OrderBy(x => x.ThoiGian)
            .ToListAsync();
}
