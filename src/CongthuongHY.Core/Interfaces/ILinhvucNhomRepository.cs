using CongthuongHY.Core.Entities;

namespace CongthuongHY.Core.Interfaces;

public interface ILinhvucNhomRepository
{
    Task<List<LinhvucThongke>> GetAllLinhvucAsync();
    Task<List<NhomchtieuThongke>> GetNhomByLinhvucAsync(int idLinhVuc);
    Task<List<NhomchtieuThongke>> GetAllNhomAsync();
}
