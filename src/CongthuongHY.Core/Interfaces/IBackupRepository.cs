using CongthuongHY.Core.Entities;

namespace CongthuongHY.Core.Interfaces;

public interface IBackupRepository
{
    Task<List<BackupLog>> GetAllAsync(int top = 50);
    Task<BackupLog?> GetByIdAsync(int id);
    Task<BackupLog> CreateAsync(BackupLog entity);
    Task UpdateAsync(BackupLog entity);
}
