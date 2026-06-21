using CongthuongHY.Core.Entities;
using CongthuongHY.Core.Interfaces;
using CongthuongHY.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CongthuongHY.Infrastructure.Repositories;

public class BaocaoRepository : IBaocaoRepository
{
    private readonly ApplicationDbContext _db;
    public BaocaoRepository(ApplicationDbContext db) => _db = db;

    public Task<BaocaoDientu?> GetByIdAsync(int id) =>
        _db.BaocaoDietus
            .Include(x => x.Donvi)
            .Include(x => x.KyBaocao)
            .Include(x => x.NguoiGui)
            .Include(x => x.NguoiDuyet)
            .FirstOrDefaultAsync(x => x.Id == id);

    public Task<BaocaoDientu?> GetByDonviKyAsync(int idDonvi, int idKy) =>
        _db.BaocaoDietus.FirstOrDefaultAsync(x => x.IdDonvi == idDonvi && x.IdKyBaocao == idKy);

    public Task<List<BaocaoDientu>> GetByDonviAsync(int idDonvi) =>
        _db.BaocaoDietus
            .Include(x => x.KyBaocao)
            .Where(x => x.IdDonvi == idDonvi)
            .OrderByDescending(x => x.KyBaocao!.TuNgay)
            .ToListAsync();

    public Task<List<BaocaoDientu>> GetByKyAsync(int idKy) =>
        _db.BaocaoDietus
            .Include(x => x.Donvi)
            .Include(x => x.NguoiGui)
            .Include(x => x.NguoiDuyet)
            .Where(x => x.IdKyBaocao == idKy)
            .OrderBy(x => x.Donvi!.TenDonvi)
            .ToListAsync();

    public Task<List<BaocaoDientu>> GetByKyFilterAsync(int idKy, string? trangThai = null)
    {
        var q = _db.BaocaoDietus
            .Include(x => x.Donvi)
            .Include(x => x.KyBaocao)
            .Include(x => x.NguoiGui)
            .Include(x => x.NguoiDuyet)
            .Where(x => x.IdKyBaocao == idKy);
        if (!string.IsNullOrEmpty(trangThai))
            q = q.Where(x => x.TrangThai == trangThai);
        return q.OrderBy(x => x.Donvi!.TenDonvi).ToListAsync();
    }

    public async Task<List<BaocaoDientu>> GetChuaNopAsync(int idKy)
    {
        var nopRoi = await _db.BaocaoDietus
            .Where(x => x.IdKyBaocao == idKy)
            .Select(x => x.IdDonvi)
            .ToListAsync();
        return await _db.CoquanDonvis
            .Where(x => x.IsActive && !nopRoi.Contains(x.Id))
            .Select(x => new BaocaoDientu { IdDonvi = x.Id, Donvi = x, TrangThai = "ChuaNop" })
            .ToListAsync();
    }

    public async Task<BaocaoDientu> CreateAsync(BaocaoDientu entity)
    {
        _db.BaocaoDietus.Add(entity);
        await _db.SaveChangesAsync();
        return entity;
    }

    public async Task UpdateAsync(BaocaoDientu entity)
    {
        _db.BaocaoDietus.Update(entity);
        await _db.SaveChangesAsync();
    }

    public Task<List<ChitieuSolieu>> GetSolieuAsync(int idBaocao) =>
        _db.ChitieuSolieus
            .Include(x => x.Chitieu)
            .Where(x => x.IdBaocao == idBaocao)
            .ToListAsync();

    public Task<List<ChitieuSolieu>> GetSolieuByKyAsync(int idKy, string? trangThai = null)
    {
        var q = _db.ChitieuSolieus
            .Include(x => x.Chitieu).ThenInclude(c => c!.LinhVuc)
            .Include(x => x.Chitieu).ThenInclude(c => c!.NhomChitieu)
            .Include(x => x.Baocao).ThenInclude(b => b!.Donvi)
            .Where(x => x.Baocao!.IdKyBaocao == idKy);
        if (!string.IsNullOrEmpty(trangThai))
            q = q.Where(x => x.Baocao!.TrangThai == trangThai);
        return q.ToListAsync();
    }

    public async Task SaveSolieuAsync(int idBaocao, List<ChitieuSolieu> solieus)
    {
        var existing = _db.ChitieuSolieus.Where(x => x.IdBaocao == idBaocao);
        _db.ChitieuSolieus.RemoveRange(existing);
        foreach (var s in solieus)
        {
            s.IdBaocao = idBaocao;
            s.NgayCapNhat = DateTime.Now;
        }
        _db.ChitieuSolieus.AddRange(solieus);
        await _db.SaveChangesAsync();
    }

    public Task<List<ChitieuSolieuCot>> GetSolieuCotAsync(int idBaocao) =>
        _db.ChitieuSolieuCots
            .Where(x => x.IdBaocao == idBaocao)
            .ToListAsync();

    public async Task SaveSolieuCotAsync(int idBaocao, List<ChitieuSolieuCot> solieus)
    {
        var existing = _db.ChitieuSolieuCots.Where(x => x.IdBaocao == idBaocao);
        _db.ChitieuSolieuCots.RemoveRange(existing);
        var now = DateTime.Now;
        foreach (var s in solieus)
        {
            s.IdBaocao = idBaocao;
            s.NgayCapNhat = now;
        }
        _db.ChitieuSolieuCots.AddRange(solieus);
        await _db.SaveChangesAsync();
    }

    public Task<List<ChitieuSolieuCot>> GetSolieuCotByKyAsync(int idKy, string? trangThai = null) =>
        _db.ChitieuSolieuCots
            .Include(x => x.Baocao)
            .Include(x => x.Chitieu)
                .ThenInclude(c => c!.NhomChitieu)
                    .ThenInclude(n => n!.LinhVuc)
            .Where(x => x.Baocao != null && x.Baocao.IdKyBaocao == idKy &&
                        (trangThai == null || x.Baocao.TrangThai == trangThai))
            .ToListAsync();

    public async Task<Dictionary<string, List<CongthuongHY.Core.Entities.BieumauCotConfig>>> GetAllCotConfigsAsync()
    {
        var all = await _db.BieumauCotConfigs
            .Include(x => x.NhomChitieu)
            .OrderBy(x => x.IdNhomChitieu)
            .ThenBy(x => x.ThuTu)
            .ToListAsync();
        return all.GroupBy(x => x.NhomChitieu?.MaNhom ?? "")
                  .ToDictionary(g => g.Key, g => g.ToList());
    }

    public async Task SaveSolieuHistoryAsync(List<ChitieuSolieuHistory> history)
    {
        if (!history.Any()) return;
        await _db.ChitieuSolieuHistories.AddRangeAsync(history);
        await _db.SaveChangesAsync();
    }

    public Task<List<ChitieuSolieuHistory>> GetSolieuHistoryAsync(int idBaocao) =>
        _db.ChitieuSolieuHistories
            .Include(x => x.Chitieu).ThenInclude(c => c!.NhomChitieu)
            .Include(x => x.NguoiSua)
            .Where(x => x.IdBaocao == idBaocao)
            .OrderByDescending(x => x.NgaySua)
            .ToListAsync();

    public async Task<List<BaocaoDientu>> SearchAsync(
        int? idKy, string? q, string? trangThai, DateTime? ngayTu, DateTime? ngayDen)
    {
        var query = _db.BaocaoDietus
            .Include(b => b.Donvi)
            .Include(b => b.KyBaocao)
            .Include(b => b.NguoiGui)
            .AsQueryable();

        if (idKy.HasValue)
            query = query.Where(b => b.IdKyBaocao == idKy);
        if (!string.IsNullOrWhiteSpace(q))
            query = query.Where(b => b.Donvi != null && b.Donvi.TenDonvi.Contains(q));
        if (!string.IsNullOrWhiteSpace(trangThai) && trangThai != "TatCa")
            query = query.Where(b => b.TrangThai == trangThai);
        if (ngayTu.HasValue)
            query = query.Where(b => b.NgayGui >= ngayTu);
        if (ngayDen.HasValue)
            query = query.Where(b => b.NgayGui <= ngayDen.Value.AddDays(1));

        return await query.OrderByDescending(b => b.NgayGui ?? b.NgayTao).Take(200).ToListAsync();
    }

    public async Task<List<BaocaoDientu>> GetByKyAndLinhVucAsync(
        int idKy, List<int> idLinhVucs, string? trangThai = null)
    {
        var nhomIds = await _db.NhomchtieuThongkes
            .Where(n => idLinhVucs.Contains(n.IdLinhVuc))
            .Select(n => n.Id)
            .ToListAsync();

        var baocaoIds = await _db.ChitieuSolieuCots
            .Where(s => s.Baocao!.IdKyBaocao == idKy
                     && nhomIds.Contains(s.Chitieu!.IdNhomChitieu))
            .Select(s => s.IdBaocao)
            .Distinct()
            .ToListAsync();

        return await _db.BaocaoDietus
            .Include(b => b.Donvi).Include(b => b.KyBaocao).Include(b => b.NguoiGui)
            .Where(b => baocaoIds.Contains(b.Id)
                     && (trangThai == null || b.TrangThai == trangThai))
            .ToListAsync();
    }
}
