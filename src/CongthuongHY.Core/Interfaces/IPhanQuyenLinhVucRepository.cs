using CongthuongHY.Core.Entities;

namespace CongthuongHY.Core.Interfaces;

public interface IPhanQuyenLinhVucRepository
{
    Task<List<LinhvucThongke>> GetByUserAsync(int idTaikhoan);
    Task SetAsync(int idTaikhoan, List<int> idLinhVucs);
}
