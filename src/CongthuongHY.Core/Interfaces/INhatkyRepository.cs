using CongthuongHY.Core.Entities;

namespace CongthuongHY.Core.Interfaces;

public interface INhatkyRepository
{
    Task GhiAsync(int idNguoidung, string hanhDong, string tenBang, int? idBanGhi = null, string? moTa = null, string? ip = null);
    Task<(List<NhatkyHethong> Items, int Total)> GetPagedAsync(int page, int pageSize, int? idNguoidung = null, string? hanhDong = null, DateTime? tuNgay = null, DateTime? denNgay = null);
    Task<List<NhatkyHethong>> GetByBanghiAsync(string tenBang, int idBanGhi);
}
