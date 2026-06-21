using CongthuongHY.Infrastructure.Data;
using CongthuongHY.Infrastructure.Repositories;
using CongthuongHY.Infrastructure.Services;
using CongthuongHY.Core.Interfaces;
using CongthuongHY.Web.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// EF Core - SQL Server
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Cookie Authentication
builder.Services.AddAuthentication("CookieAuth")
    .AddCookie("CookieAuth", options =>
    {
        options.LoginPath = "/Account/Login";
        options.AccessDeniedPath = "/Account/AccessDenied";
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.Cookie.HttpOnly = true;
        options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
    });

// Repositories
builder.Services.AddScoped<ICoquanDonviRepository, CoquanDonviRepository>();
builder.Services.AddScoped<ITaikhoanRepository, TaikhoanRepository>();
builder.Services.AddScoped<IQuyentruycapRepository, QuyentruycapRepository>();
builder.Services.AddScoped<IKyBaocaoRepository, KyBaocaoRepository>();
builder.Services.AddScoped<IBaocaoRepository, BaocaoRepository>();
builder.Services.AddScoped<INhatkyRepository, NhatkyRepository>();
builder.Services.AddScoped<IFileUploadService, FileUploadService>();
builder.Services.AddScoped<IDanhmucChitieuRepository, DanhmucChitieuRepository>();
builder.Services.AddScoped<ILinhvucNhomRepository, LinhvucNhomRepository>();
builder.Services.AddScoped<IDanhmucBieumauRepository, DanhmucBieumauRepository>();
builder.Services.AddScoped<INhomchtieuRepository, NhomchtieuRepository>();
builder.Services.AddScoped<IBackupRepository, BackupRepository>();
builder.Services.AddScoped<IBackupService, BackupService>();
builder.Services.AddScoped<ILinhvucThongkeRepository, LinhvucThongkeRepository>();
builder.Services.AddScoped<IHosoViphamRepository, HosoViphamRepository>();
builder.Services.AddScoped<IPhanQuyenLinhVucRepository, PhanQuyenLinhVucRepository>();
builder.Services.AddScoped<IEmailService, EmailService>();

builder.Services.AddControllersWithViews();
builder.Services.AddHostedService<AutoKyService>();

var app = builder.Build();

// Auto-apply migrations and seed data — with LocalDB full-recovery on failure
using (var scope = app.Services.CreateScope())
{
    var db  = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    var log = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
    try
    {
        db.Database.Migrate();
        await CongthuongHY.Infrastructure.Data.TT34DataSeeder.SeedAsync(db);
    }
    catch (Microsoft.Data.SqlClient.SqlException ex) when (ex.Message.Contains("LocalDB"))
    {
        log.LogWarning("LocalDB instance failed — running full recovery...");

        var cs   = builder.Configuration.GetConnectionString("DefaultConnection") ?? "";
        var mInst = System.Text.RegularExpressions.Regex.Match(cs, @"\(localdb\)\\\\?(\w+)", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
        var inst  = mInst.Success ? mInst.Groups[1].Value : "ProjectModels";
        var mDb   = System.Text.RegularExpressions.Regex.Match(cs, @"Database=([^;]+)", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
        var dbName = mDb.Success ? mDb.Groups[1].Value.Trim() : "CongthuongHY";

        void RunLocalDb(string args)
        {
            var psi = new System.Diagnostics.ProcessStartInfo("sqllocaldb", args)
                { RedirectStandardOutput = true, RedirectStandardError = true, UseShellExecute = false };
            using var p = System.Diagnostics.Process.Start(psi);
            p?.WaitForExit(15_000);
            log.LogInformation("sqllocaldb {Args} → exit {Code}", args, p?.ExitCode);
        }

        // Full delete + recreate (start alone is not enough when process fails to start)
        RunLocalDb($"stop \"{inst}\"");
        RunLocalDb($"delete \"{inst}\"");
        RunLocalDb($"create \"{inst}\"");
        RunLocalDb($"start \"{inst}\"");

        // Delete stale .mdf/.ldf left from old instance
        var userProfile = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        foreach (var f in Directory.GetFiles(userProfile, $"{dbName}*"))
        {
            try { File.Delete(f); log.LogInformation("Deleted stale DB file: {File}", f); }
            catch { /* locked — skip */ }
        }

        await Task.Delay(4000); // give SQL Server process time to fully start

        db.Database.Migrate();
        await CongthuongHY.Infrastructure.Data.TT34DataSeeder.SeedAsync(db);
    }
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
