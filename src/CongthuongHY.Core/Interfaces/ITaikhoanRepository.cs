using CongthuongHY.Core.Entities;

namespace CongthuongHY.Core.Interfaces;

public interface ITaikhoanRepository
{
    Task<TaikhoanNguoidung?> GetByIdAsync(int id);
    Task<TaikhoanNguoidung?> GetByTenDangNhapAsync(string tenDangNhap);
    Task<List<TaikhoanNguoidung>> GetByDonviAsync(int idDonvi);
    Task<(List<TaikhoanNguoidung> Items, int Total)> GetPagedAsync(int page, int pageSize, string? search = null, int? idDonvi = null);
    Task<TaikhoanNguoidung> CreateAsync(TaikhoanNguoidung entity);
    Task UpdateAsync(TaikhoanNguoidung entity);
    Task<bool> ExistsTenDangNhapAsync(string tenDangNhap, int? excludeId = null);
    Task<List<string>> GetQuyenAsync(int idNguoidung);
}
