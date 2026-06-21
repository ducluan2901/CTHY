using CongthuongHY.Core.Entities;
using CongthuongHY.Core.Interfaces;
using CongthuongHY.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CongthuongHY.Infrastructure.Repositories;

public class CoquanDonviRepository : ICoquanDonviRepository
{
    private readonly ApplicationDbContext _db;
    public CoquanDonviRepository(ApplicationDbContext db) => _db = db;

    public Task<List<CoquanDonvi>> GetAllAsync() =>
        _db.CoquanDonvis.Where(x => x.IsActive).OrderBy(x => x.CapDonvi).ThenBy(x => x.TenDonvi).ToListAsync();

    public Task<List<CoquanDonvi>> GetByCapAsync(string cap) =>
        _db.CoquanDonvis.Where(x => x.IsActive && x.CapDonvi == cap).OrderBy(x => x.TenDonvi).ToListAsync();

    public Task<CoquanDonvi?> GetByIdAsync(int id) =>
        _db.CoquanDonvis.Include(x => x.Parent).Include(x => x.Children).FirstOrDefaultAsync(x => x.Id == id);

    public Task<List<CoquanDonvi>> GetChildrenAsync(int parentId) =>
        _db.CoquanDonvis.Where(x => x.IdParent == parentId && x.IsActive).OrderBy(x => x.TenDonvi).ToListAsync();

    public async Task<List<CoquanDonvi>> GetTreeAsync()
    {
        var all = await _db.CoquanDonvis.Where(x => x.IsActive).OrderBy(x => x.TenDonvi).ToListAsync();
        return all.Where(x => x.IdParent == null).ToList();
    }

    public async Task<CoquanDonvi> CreateAsync(CoquanDonvi entity)
    {
        _db.CoquanDonvis.Add(entity);
        await _db.SaveChangesAsync();
        return entity;
    }

    public async Task UpdateAsync(CoquanDonvi entity)
    {
        _db.CoquanDonvis.Update(entity);
        await _db.SaveChangesAsync();
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var entity = await _db.CoquanDonvis.FindAsync(id);
        if (entity == null) return false;
        // Soft delete
        entity.IsActive = false;
        await _db.SaveChangesAsync();
        return true;
    }

    public Task<bool> ExistsMaAsync(string ma, int? excludeId = null) =>
        _db.CoquanDonvis.AnyAsync(x => x.MaDonvi == ma && (excludeId == null || x.Id != excludeId));
}
