using CongthuongHY.Core.Entities;

namespace CongthuongHY.Core.Interfaces;

public interface IQuyentruycapRepository
{
    Task<List<Quyentruycap>> GetAllAsync();
    Task<List<int>> GetQuyenIdsByNguoidungAsync(int idNguoidung);
    Task SetQuyenForNguoidungAsync(int idNguoidung, List<int> quyenIds);
}
