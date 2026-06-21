using CongthuongHY.Core.Entities;
using CongthuongHY.Core.Interfaces;
using CongthuongHY.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CongthuongHY.Infrastructure.Repositories;

public class TaikhoanRepository : ITaikhoanRepository
{
    private readonly ApplicationDbContext _db;
    public TaikhoanRepository(ApplicationDbContext db) => _db = db;

    public Task<TaikhoanNguoidung?> GetByIdAsync(int id) =>
        _db.TaikhoanNguoidungs.Include(x => x.Donvi).FirstOrDefaultAsync(x => x.Id == id);

    public Task<TaikhoanNguoidung?> GetByTenDangNhapAsync(string tenDangNhap) =>
        _db.TaikhoanNguoidungs.Include(x => x.Donvi).FirstOrDefaultAsync(x => x.TenDangNhap == tenDangNhap);

    public Task<List<TaikhoanNguoidung>> GetByDonviAsync(int idDonvi) =>
        _db.TaikhoanNguoidungs.Include(x => x.Donvi).Where(x => x.IdDonvi == idDonvi).ToListAsync();

    public async Task<(List<TaikhoanNguoidung> Items, int Total)> GetPagedAsync(int page, int pageSize, string? search = null, int? idDonvi = null)
    {
        var query = _db.TaikhoanNguoidungs.Include(x => x.Donvi).AsQueryable();
        if (!string.IsNullOrEmpty(search))
            query = query.Where(x => x.HoTen.Contains(search) || x.TenDangNhap.Contains(search));
        if (idDonvi.HasValue)
            query = query.Where(x => x.IdDonvi == idDonvi.Value);
        var total = await query.CountAsync();
        var items = await query.OrderBy(x => x.HoTen).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
        return (items, total);
    }

    public async Task<TaikhoanNguoidung> CreateAsync(TaikhoanNguoidung entity)
    {
        _db.TaikhoanNguoidungs.Add(entity);
        await _db.SaveChangesAsync();
        return entity;
    }

    public async Task UpdateAsync(TaikhoanNguoidung entity)
    {
        _db.TaikhoanNguoidungs.Update(entity);
        await _db.SaveChangesAsync();
    }

    public Task<bool> ExistsTenDangNhapAsync(string tenDangNhap, int? excludeId = null) =>
        _db.TaikhoanNguoidungs.AnyAsync(x => x.TenDangNhap == tenDangNhap && (excludeId == null || x.Id != excludeId));

    public async Task<List<string>> GetQuyenAsync(int idNguoidung)
    {
        return await _db.NguoidungQuyens
            .Where(x => x.IdNguoidung == idNguoidung)
            .Include(x => x.Quyen)
            .Select(x => x.Quyen!.MaQuyen)
            .ToListAsync();
    }
}
