using CongthuongHY.Core.Entities;
using CongthuongHY.Core.Interfaces;
using CongthuongHY.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CongthuongHY.Infrastructure.Repositories;

public class LinhvucThongkeRepository : ILinhvucThongkeRepository
{
    private readonly ApplicationDbContext _db;
    public LinhvucThongkeRepository(ApplicationDbContext db) => _db = db;

    public async Task<List<LinhvucThongke>> GetAllAsync()
        => await _db.LinhvucThongkes
            .Include(x => x.NhomChitieus)
            .OrderBy(x => x.ThuTu).ThenBy(x => x.MaLinhVuc)
            .ToListAsync();

    public async Task<LinhvucThongke?> GetByIdAsync(int id)
        => await _db.LinhvucThongkes
            .Include(x => x.NhomChitieus)
            .FirstOrDefaultAsync(x => x.Id == id);

    public async Task<bool> ExistsMaAsync(string ma, int? excludeId = null)
    {
        var q = _db.LinhvucThongkes.Where(x => x.MaLinhVuc == ma.ToUpper());
        if (excludeId.HasValue) q = q.Where(x => x.Id != excludeId.Value);
        return await q.AnyAsync();
    }

    public async Task<bool> HasNhomAsync(int id)
        => await _db.NhomchtieuThongkes.AnyAsync(x => x.IdLinhVuc == id && x.IsActive);

    public async Task CreateAsync(LinhvucThongke entity)
    {
        _db.LinhvucThongkes.Add(entity);
        await _db.SaveChangesAsync();
    }

    public async Task UpdateAsync(LinhvucThongke entity)
    {
        _db.LinhvucThongkes.Update(entity);
        await _db.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var entity = await _db.LinhvucThongkes.FindAsync(id);
        if (entity != null)
        {
            entity.IsActive = false;
            await _db.SaveChangesAsync();
        }
    }
}
