using CongthuongHY.Core.Entities;
using CongthuongHY.Core.Interfaces;
using CongthuongHY.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CongthuongHY.Infrastructure.Repositories;

public class QuyentruycapRepository : IQuyentruycapRepository
{
    private readonly ApplicationDbContext _db;
    public QuyentruycapRepository(ApplicationDbContext db) => _db = db;

    public Task<List<Quyentruycap>> GetAllAsync() =>
        _db.Quyentruycaps.Where(x => x.IsActive).OrderBy(x => x.TenQuyen).ToListAsync();

    public Task<List<int>> GetQuyenIdsByNguoidungAsync(int idNguoidung) =>
        _db.NguoidungQuyens.Where(x => x.IdNguoidung == idNguoidung).Select(x => x.IdQuyen).ToListAsync();

    public async Task SetQuyenForNguoidungAsync(int idNguoidung, List<int> quyenIds)
    {
        var existing = _db.NguoidungQuyens.Where(x => x.IdNguoidung == idNguoidung);
        _db.NguoidungQuyens.RemoveRange(existing);
        foreach (var quyenId in quyenIds)
            _db.NguoidungQuyens.Add(new NguoidungQuyen { IdNguoidung = idNguoidung, IdQuyen = quyenId });
        await _db.SaveChangesAsync();
    }
}
