using CongthuongHY.Core.Entities;

namespace CongthuongHY.Core.Interfaces;

public interface IHosoViphamRepository
{
    Task<(List<HosoVipham> Items, int Total)> GetPagedAsync(
        int page, int pageSize,
        string? loaiVipham = null,
        string? trangThai = null,
        DateTime? tuNgay = null,
        DateTime? denNgay = null,
        string? tuKhoa = null);

    Task<HosoVipham?> GetByIdAsync(int id);
    Task CreateAsync(HosoVipham entity);
    Task UpdateAsync(HosoVipham entity);
    Task DeleteAsync(int id);

    Task<(int TongSo, int DangXuLy, int DaXuLy, decimal TongTienPhat)> GetThongKeAsync();
}
