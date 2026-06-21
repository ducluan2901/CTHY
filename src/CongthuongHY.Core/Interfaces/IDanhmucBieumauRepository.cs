using CongthuongHY.Core.Entities;

namespace CongthuongHY.Core.Interfaces;

public interface IDanhmucBieumauRepository
{
    Task<List<DanhmucBieumau>> GetAllAsync(int? idLinhVuc = null, bool? isActive = null);
    Task<DanhmucBieumau?> GetByIdAsync(int id);
    Task<bool> ExistsMaAsync(string ma, int? excludeId = null);
    Task CreateAsync(DanhmucBieumau entity);
    Task UpdateAsync(DanhmucBieumau entity);
    Task DeleteAsync(int id);

    // File đính kèm
    Task AddVanbanAsync(BieumauVanban vanban);
    Task<BieumauVanban?> GetVanbanByIdAsync(int id);
    Task RemoveVanbanAsync(int id);
}
