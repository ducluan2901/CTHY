using CongthuongHY.Core.Entities;

namespace CongthuongHY.Core.Interfaces;

public interface IDanhmucChitieuRepository
{
    Task<List<DanhmucChitieu>> GetAllAsync(int? idLinhVuc = null, int? idNhomChitieu = null, bool? isActive = null);
    Task<DanhmucChitieu?> GetByIdAsync(int id);
    Task<bool> ExistsMaAsync(string ma, int? excludeId = null);
    Task CreateAsync(DanhmucChitieu entity);
    Task UpdateAsync(DanhmucChitieu entity);
    Task DeleteAsync(int id); // soft delete
}
