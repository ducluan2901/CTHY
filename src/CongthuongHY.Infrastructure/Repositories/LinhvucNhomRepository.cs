using CongthuongHY.Core.Entities;
using CongthuongHY.Core.Interfaces;
using CongthuongHY.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CongthuongHY.Infrastructure.Repositories;

public class LinhvucNhomRepository : ILinhvucNhomRepository
{
    private readonly ApplicationDbContext _db;

    public LinhvucNhomRepository(ApplicationDbContext db) => _db = db;

    public async Task<List<LinhvucThongke>> GetAllLinhvucAsync()
        => await _db.LinhvucThongkes.Where(x => x.IsActive).OrderBy(x => x.ThuTu).ToListAsync();

    public async Task<List<NhomchtieuThongke>> GetNhomByLinhvucAsync(int idLinhVuc)
        => await _db.NhomchtieuThongkes.Where(x => x.IdLinhVuc == idLinhVuc && x.IsActive)
            .OrderBy(x => x.ThuTu).ToListAsync();

    public async Task<List<NhomchtieuThongke>> GetAllNhomAsync()
        => await _db.NhomchtieuThongkes.Include(x => x.LinhVuc)
            .Where(x => x.IsActive).OrderBy(x => x.IdLinhVuc).ThenBy(x => x.ThuTu).ToListAsync();
}
