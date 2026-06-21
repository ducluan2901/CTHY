using CongthuongHY.Core.Entities;
using CongthuongHY.Core.Interfaces;
using CongthuongHY.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CongthuongHY.Infrastructure.Repositories;

public class DanhmucChitieuRepository : IDanhmucChitieuRepository
{
    private readonly ApplicationDbContext _db;

    public DanhmucChitieuRepository(ApplicationDbContext db) => _db = db;

    public async Task<List<DanhmucChitieu>> GetAllAsync(int? idLinhVuc = null, int? idNhomChitieu = null, bool? isActive = null)
    {
        var q = _db.DanhmucChitieus
            .Include(x => x.LinhVuc)
            .Include(x => x.NhomChitieu)
            .AsQueryable();

        if (idLinhVuc.HasValue)
            q = q.Where(x => x.IdLinhVuc == idLinhVuc.Value);
        if (idNhomChitieu.HasValue)
            q = q.Where(x => x.IdNhomChitieu == idNhomChitieu.Value);
        if (isActive.HasValue)
            q = q.Where(x => x.IsActive == isActive.Value);

        return await q.OrderBy(x => x.IdLinhVuc).ThenBy(x => x.ThuTu).ThenBy(x => x.MaChitieu).ToListAsync();
    }

    public async Task<DanhmucChitieu?> GetByIdAsync(int id)
        => await _db.DanhmucChitieus.Include(x => x.LinhVuc).Include(x => x.NhomChitieu).FirstOrDefaultAsync(x => x.Id == id);

    public async Task<bool> ExistsMaAsync(string ma, int? excludeId = null)
    {
        var q = _db.DanhmucChitieus.Where(x => x.MaChitieu == ma);
        if (excludeId.HasValue) q = q.Where(x => x.Id != excludeId.Value);
        return await q.AnyAsync();
    }

    public async Task CreateAsync(DanhmucChitieu entity)
    {
        _db.DanhmucChitieus.Add(entity);
        await _db.SaveChangesAsync();
    }

    public async Task UpdateAsync(DanhmucChitieu entity)
    {
        _db.DanhmucChitieus.Update(entity);
        await _db.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var item = await _db.DanhmucChitieus.FindAsync(id);
        if (item != null)
        {
            item.IsActive = false;
            await _db.SaveChangesAsync();
        }
    }
}
