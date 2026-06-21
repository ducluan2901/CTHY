using CongthuongHY.Core.Entities;
using CongthuongHY.Core.Interfaces;
using CongthuongHY.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CongthuongHY.Infrastructure.Repositories;

public class NhomchtieuRepository : INhomchtieuRepository
{
    private readonly ApplicationDbContext _db;

    public NhomchtieuRepository(ApplicationDbContext db) => _db = db;

    public async Task<List<NhomchtieuThongke>> GetAllAsync(int? idLinhVuc = null, bool? isActive = null)
    {
        var q = _db.NhomchtieuThongkes
            .Include(x => x.LinhVuc)
            .Include(x => x.DanhmucChitieus)
            .AsQueryable();

        if (idLinhVuc.HasValue) q = q.Where(x => x.IdLinhVuc == idLinhVuc);
        if (isActive.HasValue)  q = q.Where(x => x.IsActive == isActive);

        return await q.OrderBy(x => x.IdLinhVuc).ThenBy(x => x.ThuTu).ThenBy(x => x.MaNhom).ToListAsync();
    }

    public async Task<NhomchtieuThongke?> GetByIdAsync(int id)
        => await _db.NhomchtieuThongkes
            .Include(x => x.LinhVuc)
            .Include(x => x.DanhmucChitieus)
            .FirstOrDefaultAsync(x => x.Id == id);

    public async Task<bool> ExistsMaAsync(string ma, int? excludeId = null)
    {
        var q = _db.NhomchtieuThongkes.Where(x => x.MaNhom == ma);
        if (excludeId.HasValue) q = q.Where(x => x.Id != excludeId);
        return await q.AnyAsync();
    }

    public async Task<bool> HasChitieuAsync(int id)
        => await _db.DanhmucChitieus.AnyAsync(x => x.IdNhomChitieu == id && x.IsActive);

    public async Task CreateAsync(NhomchtieuThongke entity)
    {
        _db.NhomchtieuThongkes.Add(entity);
        await _db.SaveChangesAsync();
    }

    public async Task UpdateAsync(NhomchtieuThongke entity)
    {
        _db.NhomchtieuThongkes.Update(entity);
        await _db.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var item = await _db.NhomchtieuThongkes.FindAsync(id);
        if (item != null) { item.IsActive = false; await _db.SaveChangesAsync(); }
    }
}
