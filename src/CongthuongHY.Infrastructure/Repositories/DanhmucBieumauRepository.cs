using CongthuongHY.Core.Entities;
using CongthuongHY.Core.Interfaces;
using CongthuongHY.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CongthuongHY.Infrastructure.Repositories;

public class DanhmucBieumauRepository : IDanhmucBieumauRepository
{
    private readonly ApplicationDbContext _db;

    public DanhmucBieumauRepository(ApplicationDbContext db) => _db = db;

    public async Task<List<DanhmucBieumau>> GetAllAsync(int? idLinhVuc = null, bool? isActive = null)
    {
        var q = _db.DanhmucBieumaus
            .Include(x => x.LinhVuc)
            .Include(x => x.BieumauVanbans.Where(v => v.IsActive))
            .AsQueryable();

        if (idLinhVuc.HasValue) q = q.Where(x => x.IdLinhVuc == idLinhVuc);
        if (isActive.HasValue)  q = q.Where(x => x.IsActive == isActive);

        return await q.OrderBy(x => x.IdLinhVuc).ThenBy(x => x.MaBieumau).ToListAsync();
    }

    public async Task<DanhmucBieumau?> GetByIdAsync(int id)
        => await _db.DanhmucBieumaus
            .Include(x => x.LinhVuc)
            .Include(x => x.BieumauVanbans)
            .FirstOrDefaultAsync(x => x.Id == id);

    public async Task<bool> ExistsMaAsync(string ma, int? excludeId = null)
    {
        var q = _db.DanhmucBieumaus.Where(x => x.MaBieumau == ma);
        if (excludeId.HasValue) q = q.Where(x => x.Id != excludeId);
        return await q.AnyAsync();
    }

    public async Task CreateAsync(DanhmucBieumau entity)
    {
        _db.DanhmucBieumaus.Add(entity);
        await _db.SaveChangesAsync();
    }

    public async Task UpdateAsync(DanhmucBieumau entity)
    {
        _db.DanhmucBieumaus.Update(entity);
        await _db.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var item = await _db.DanhmucBieumaus.FindAsync(id);
        if (item != null) { item.IsActive = false; await _db.SaveChangesAsync(); }
    }

    public async Task AddVanbanAsync(BieumauVanban vanban)
    {
        _db.BieumauVanbans.Add(vanban);
        await _db.SaveChangesAsync();
    }

    public async Task<BieumauVanban?> GetVanbanByIdAsync(int id)
        => await _db.BieumauVanbans.Include(x => x.Bieumau).FirstOrDefaultAsync(x => x.Id == id);

    public async Task RemoveVanbanAsync(int id)
    {
        var item = await _db.BieumauVanbans.FindAsync(id);
        if (item != null) { item.IsActive = false; await _db.SaveChangesAsync(); }
    }
}
