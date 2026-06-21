using CongthuongHY.Core.Entities;
using CongthuongHY.Core.Interfaces;
using CongthuongHY.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CongthuongHY.Infrastructure.Repositories;

public class KyBaocaoRepository : IKyBaocaoRepository
{
    private readonly ApplicationDbContext _db;
    public KyBaocaoRepository(ApplicationDbContext db) => _db = db;

    public Task<List<KyBaocao>> GetAllAsync() =>
        _db.KyBaocaos.OrderByDescending(x => x.TuNgay).ToListAsync();

    public Task<KyBaocao?> GetByIdAsync(int id) =>
        _db.KyBaocaos.FirstOrDefaultAsync(x => x.Id == id);

    public Task<KyBaocao?> GetDangMoAsync() =>
        _db.KyBaocaos.FirstOrDefaultAsync(x => x.TrangThai == "Mo" || x.TrangThai == "DangThuThap");

    public async Task<KyBaocao> CreateAsync(KyBaocao entity)
    {
        _db.KyBaocaos.Add(entity);
        await _db.SaveChangesAsync();
        return entity;
    }

    public async Task UpdateAsync(KyBaocao entity)
    {
        _db.KyBaocaos.Update(entity);
        await _db.SaveChangesAsync();
    }
}
