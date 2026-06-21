using CongthuongHY.Core.Entities;

namespace CongthuongHY.Core.Interfaces;

public interface IKyBaocaoRepository
{
    Task<List<KyBaocao>> GetAllAsync();
    Task<KyBaocao?> GetByIdAsync(int id);
    Task<KyBaocao?> GetDangMoAsync();
    Task<KyBaocao> CreateAsync(KyBaocao entity);
    Task UpdateAsync(KyBaocao entity);
}
