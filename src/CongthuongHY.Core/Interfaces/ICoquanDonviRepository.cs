using CongthuongHY.Core.Entities;

namespace CongthuongHY.Core.Interfaces;

public interface ICoquanDonviRepository
{
    Task<List<CoquanDonvi>> GetAllAsync();
    Task<List<CoquanDonvi>> GetByCapAsync(string cap);
    Task<CoquanDonvi?> GetByIdAsync(int id);
    Task<List<CoquanDonvi>> GetChildrenAsync(int parentId);
    Task<List<CoquanDonvi>> GetTreeAsync(); // trả về toàn bộ cây
    Task<CoquanDonvi> CreateAsync(CoquanDonvi entity);
    Task UpdateAsync(CoquanDonvi entity);
    Task<bool> DeleteAsync(int id);
    Task<bool> ExistsMaAsync(string ma, int? excludeId = null);
}
