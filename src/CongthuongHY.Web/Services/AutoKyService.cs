using CongthuongHY.Core.Interfaces;

namespace CongthuongHY.Web.Services;

public class AutoKyService : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<AutoKyService> _logger;

    public AutoKyService(IServiceScopeFactory scopeFactory, ILogger<AutoKyService> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("AutoKyService khởi động.");
        // Run once right away, then every hour
        while (!stoppingToken.IsCancellationRequested)
        {
            await AutoCloseOverdueKy();
            try { await Task.Delay(TimeSpan.FromHours(1), stoppingToken); }
            catch (TaskCanceledException) { break; }
        }
    }

    private async Task AutoCloseOverdueKy()
    {
        try
        {
            using var scope = _scopeFactory.CreateScope();
            var kyRepo = scope.ServiceProvider.GetRequiredService<IKyBaocaoRepository>();
            var now    = DateTime.Now;
            var allKy  = await kyRepo.GetAllAsync();

            foreach (var ky in allKy.Where(k => k.TrangThai != "DaDong" && k.HanNopBaocao < now))
            {
                ky.TrangThai = "DaDong";
                await kyRepo.UpdateAsync(ky);
                _logger.LogInformation(
                    "Tự động đóng kỳ '{TenKy}' (quá hạn {HanNop:dd/MM/yyyy})",
                    ky.TenKy, ky.HanNopBaocao);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "AutoKyService: lỗi khi tự động đóng kỳ báo cáo.");
        }
    }
}
