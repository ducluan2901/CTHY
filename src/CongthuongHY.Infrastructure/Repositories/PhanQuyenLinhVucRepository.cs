using CongthuongHY.Core.Entities;
using CongthuongHY.Core.Interfaces;
using CongthuongHY.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CongthuongHY.Infrastructure.Repositories;

public class PhanQuyenLinhVucRepository : IPhanQuyenLinhVucRepository
{
    private readonly ApplicationDbContext _db;
    public PhanQuyenLinhVucRepository(ApplicationDbContext db) => _db = db;

    public Task<List<LinhvucThongke>> GetByUserAsync(int idTaikhoan) =>
        _db.TaikhoanLinhVucPhanQuyens
           .Where(x => x.IdTaikhoan == idTaikhoan)
           .Select(x => x.LinhVuc!)
           .ToListAsync();

    public async Task SetAsync(int idTaikhoan, List<int> idLinhVucs)
    {
        var existing = await _db.TaikhoanLinhVucPhanQuyens
                                .Where(x => x.IdTaikhoan == idTaikhoan)
                                .ToListAsync();
        _db.TaikhoanLinhVucPhanQuyens.RemoveRange(existing);
        foreach (var id in idLinhVucs.Distinct())
            _db.TaikhoanLinhVucPhanQuyens.Add(new TaikhoanLinhVucPhanQuyen
            {
                IdTaikhoan = idTaikhoan,
                IdLinhVuc  = id
            });
        await _db.SaveChangesAsync();
    }
}
