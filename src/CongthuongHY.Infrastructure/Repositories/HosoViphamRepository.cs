using CongthuongHY.Core.Entities;
using CongthuongHY.Core.Interfaces;
using CongthuongHY.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CongthuongHY.Infrastructure.Repositories;

public class HosoViphamRepository : IHosoViphamRepository
{
    private readonly ApplicationDbContext _db;
    public HosoViphamRepository(ApplicationDbContext db) => _db = db;

    public async Task<(List<HosoVipham> Items, int Total)> GetPagedAsync(
        int page, int pageSize,
        string? loaiVipham = null,
        string? trangThai = null,
        DateTime? tuNgay = null,
        DateTime? denNgay = null,
        string? tuKhoa = null)
    {
        var q = _db.HosoViphams
            .Include(x => x.NguoiTao)
            .AsQueryable();

        if (!string.IsNullOrEmpty(loaiVipham))
            q = q.Where(x => x.LoaiVipham == loaiVipham);
        if (!string.IsNullOrEmpty(trangThai))
            q = q.Where(x => x.TrangThai == trangThai);
        if (tuNgay.HasValue)
            q = q.Where(x => x.NgayKiemTra >= tuNgay.Value);
        if (denNgay.HasValue)
            q = q.Where(x => x.NgayKiemTra <= denNgay.Value);
        if (!string.IsNullOrWhiteSpace(tuKhoa))
            q = q.Where(x => x.TenDonViViPham.Contains(tuKhoa) || x.NoiDungVipham.Contains(tuKhoa));

        var total = await q.CountAsync();
        var items = await q
            .OrderByDescending(x => x.NgayKiemTra)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (items, total);
    }

    public async Task<HosoVipham?> GetByIdAsync(int id)
        => await _db.HosoViphams
            .Include(x => x.NguoiTao)
            .Include(x => x.DonViQuanLy)
            .FirstOrDefaultAsync(x => x.Id == id);

    public async Task CreateAsync(HosoVipham entity)
    {
        _db.HosoViphams.Add(entity);
        await _db.SaveChangesAsync();
    }

    public async Task UpdateAsync(HosoVipham entity)
    {
        _db.HosoViphams.Update(entity);
        await _db.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var entity = await _db.HosoViphams.FindAsync(id);
        if (entity != null)
        {
            _db.HosoViphams.Remove(entity);
            await _db.SaveChangesAsync();
        }
    }

    public async Task<(int TongSo, int DangXuLy, int DaXuLy, decimal TongTienPhat)> GetThongKeAsync()
    {
        var tong    = await _db.HosoViphams.CountAsync();
        var dangXl  = await _db.HosoViphams.CountAsync(x => x.TrangThai == "DangXuLy");
        var daXl    = await _db.HosoViphams.CountAsync(x => x.TrangThai == "DaXuLy");
        var tienPhat = await _db.HosoViphams.SumAsync(x => x.SoTienPhat ?? 0);
        return (tong, dangXl, daXl, tienPhat);
    }
}
