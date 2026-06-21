using CongthuongHY.Core.Entities;
using CongthuongHY.Core.Interfaces;
using CongthuongHY.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CongthuongHY.Infrastructure.Repositories;

public class BackupRepository : IBackupRepository
{
    private readonly ApplicationDbContext _db;
    public BackupRepository(ApplicationDbContext db) => _db = db;

    public async Task<List<BackupLog>> GetAllAsync(int top = 50)
        => await _db.BackupLogs
            .OrderByDescending(x => x.ThoiGianBatDau)
            .Take(top)
            .ToListAsync();

    public async Task<BackupLog?> GetByIdAsync(int id)
        => await _db.BackupLogs.FindAsync(id);

    public async Task<BackupLog> CreateAsync(BackupLog entity)
    {
        _db.BackupLogs.Add(entity);
        await _db.SaveChangesAsync();
        return entity;
    }

    public async Task UpdateAsync(BackupLog entity)
    {
        _db.BackupLogs.Update(entity);
        await _db.SaveChangesAsync();
    }
}
