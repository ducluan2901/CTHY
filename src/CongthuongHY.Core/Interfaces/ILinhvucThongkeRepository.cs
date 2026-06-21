using CongthuongHY.Core.Entities;

namespace CongthuongHY.Core.Interfaces;

public interface ILinhvucThongkeRepository
{
    Task<List<LinhvucThongke>> GetAllAsync();
    Task<LinhvucThongke?> GetByIdAsync(int id);
    Task<bool> ExistsMaAsync(string ma, int? excludeId = null);
    Task<bool> HasNhomAsync(int id);
    Task CreateAsync(LinhvucThongke entity);
    Task UpdateAsync(LinhvucThongke entity);
    Task DeleteAsync(int id);
}
