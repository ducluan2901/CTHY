using CongthuongHY.Core.Entities;

namespace CongthuongHY.Core.Interfaces;

public interface IBaocaoRepository
{
    Task<BaocaoDientu?> GetByIdAsync(int id);
    Task<BaocaoDientu?> GetByDonviKyAsync(int idDonvi, int idKy);
    Task<List<BaocaoDientu>> GetByDonviAsync(int idDonvi);
    Task<List<BaocaoDientu>> GetByKyAsync(int idKy);
    Task<List<BaocaoDientu>> GetByKyFilterAsync(int idKy, string? trangThai = null);
    Task<List<BaocaoDientu>> GetChuaNopAsync(int idKy);
    Task<BaocaoDientu> CreateAsync(BaocaoDientu entity);
    Task UpdateAsync(BaocaoDientu entity);
    Task<List<ChitieuSolieu>> GetSolieuAsync(int idBaocao);
    Task<List<ChitieuSolieu>> GetSolieuByKyAsync(int idKy, string? trangThai = null);
    Task SaveSolieuAsync(int idBaocao, List<ChitieuSolieu> solieus);

    Task<List<ChitieuSolieuCot>> GetSolieuCotAsync(int idBaocao);
    Task SaveSolieuCotAsync(int idBaocao, List<ChitieuSolieuCot> solieus);
    Task<Dictionary<string, List<BieumauCotConfig>>> GetAllCotConfigsAsync();
    Task<List<ChitieuSolieuCot>> GetSolieuCotByKyAsync(int idKy, string? trangThai = null);

    Task SaveSolieuHistoryAsync(List<ChitieuSolieuHistory> history);
    Task<List<ChitieuSolieuHistory>> GetSolieuHistoryAsync(int idBaocao);

    // M27: Tìm kiếm nâng cao
    Task<List<BaocaoDientu>> SearchAsync(int? idKy, string? q, string? trangThai, DateTime? ngayTu, DateTime? ngayDen);

    // M26: Lọc theo lĩnh vực phụ trách
    Task<List<BaocaoDientu>> GetByKyAndLinhVucAsync(int idKy, List<int> idLinhVucs, string? trangThai = null);
}
