using CongthuongHY.Core.Entities;

namespace CongthuongHY.Core.Interfaces;

public interface INhomchtieuRepository
{
    Task<List<NhomchtieuThongke>> GetAllAsync(int? idLinhVuc = null, bool? isActive = null);
    Task<NhomchtieuThongke?> GetByIdAsync(int id);
    Task<bool> ExistsMaAsync(string ma, int? excludeId = null);
    Task<bool> HasChitieuAsync(int id);
    Task CreateAsync(NhomchtieuThongke entity);
    Task UpdateAsync(NhomchtieuThongke entity);
    Task DeleteAsync(int id); // soft delete
}
