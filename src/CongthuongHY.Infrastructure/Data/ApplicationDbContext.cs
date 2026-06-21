using BCrypt.Net;
using CongthuongHY.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace CongthuongHY.Infrastructure.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    // Nhóm Quản trị hệ thống
    public DbSet<CoquanDonvi> CoquanDonvis { get; set; }
    public DbSet<TaikhoanNguoidung> TaikhoanNguoidungs { get; set; }
    public DbSet<Quyentruycap> Quyentruycaps { get; set; }
    public DbSet<NguoidungQuyen> NguoidungQuyens { get; set; }
    public DbSet<NhatkyHethong> NhatkyHethongs { get; set; }
    public DbSet<FileUpload> FileUploads { get; set; }

    // Nhóm Danh mục & Chỉ tiêu
    public DbSet<LinhvucThongke> LinhvucThongkes { get; set; }
    public DbSet<NhomchtieuThongke> NhomchtieuThongkes { get; set; }
    public DbSet<DanhmucChitieu> DanhmucChitieus { get; set; }
    public DbSet<DanhmucBieumau> DanhmucBieumaus { get; set; }
    public DbSet<BieumauVanban> BieumauVanbans { get; set; }

    // Nhóm Quy trình Báo cáo
    public DbSet<KyBaocao> KyBaocaos { get; set; }
    public DbSet<BaocaoDientu> BaocaoDietus { get; set; }
    public DbSet<ChitieuSolieu> ChitieuSolieus { get; set; }

    // Nhóm Biểu mẫu cột & Số liệu cột
    public DbSet<BieumauCotConfig> BieumauCotConfigs { get; set; }
    public DbSet<ChitieuSolieuCot> ChitieuSolieuCots { get; set; }
    public DbSet<ChitieuSolieuHistory> ChitieuSolieuHistories { get; set; }

    // Nhóm Hồ sơ & Backup
    public DbSet<HosoVipham> HosoViphams { get; set; }
    public DbSet<BackupLog> BackupLogs { get; set; }

    // M26: Phân quyền lĩnh vực cho ChuyenVien
    public DbSet<TaikhoanLinhVucPhanQuyen> TaikhoanLinhVucPhanQuyens { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // CoquanDonvi - tự tham chiếu (cha-con đa cấp)
        modelBuilder.Entity<CoquanDonvi>(e =>
        {
            e.HasKey(x => x.Id);
            e.HasIndex(x => x.MaDonvi).IsUnique();
            e.HasOne(x => x.Parent)
             .WithMany(x => x.Children)
             .HasForeignKey(x => x.IdParent)
             .OnDelete(DeleteBehavior.Restrict);
        });

        // TaikhoanNguoidung
        modelBuilder.Entity<TaikhoanNguoidung>(e =>
        {
            e.HasKey(x => x.Id);
            e.HasIndex(x => x.TenDangNhap).IsUnique();
            e.HasOne(x => x.Donvi)
             .WithMany(x => x.TaiKhoans)
             .HasForeignKey(x => x.IdDonvi)
             .OnDelete(DeleteBehavior.Restrict);
        });

        // NguoidungQuyen - composite PK
        modelBuilder.Entity<NguoidungQuyen>(e =>
        {
            e.HasKey(x => new { x.IdNguoidung, x.IdQuyen });
            e.HasOne(x => x.Nguoidung)
             .WithMany(x => x.NguoidungQuyens)
             .HasForeignKey(x => x.IdNguoidung)
             .OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.Quyen)
             .WithMany(x => x.NguoidungQuyens)
             .HasForeignKey(x => x.IdQuyen)
             .OnDelete(DeleteBehavior.Cascade);
        });

        // NhatkyHethong - không cascade khi xóa user
        modelBuilder.Entity<NhatkyHethong>(e =>
        {
            e.HasKey(x => x.Id);
            e.HasOne(x => x.Nguoidung)
             .WithMany(x => x.NhatKys)
             .HasForeignKey(x => x.IdNguoidung)
             .OnDelete(DeleteBehavior.Restrict);
        });

        // DanhmucChitieu - unique MaChitieu
        modelBuilder.Entity<DanhmucChitieu>(e =>
        {
            e.HasIndex(x => x.MaChitieu).IsUnique();
            e.HasOne(x => x.LinhVuc)
             .WithMany(x => x.DanhmucChitieus)
             .HasForeignKey(x => x.IdLinhVuc)
             .OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.NhomChitieu)
             .WithMany(x => x.DanhmucChitieus)
             .HasForeignKey(x => x.IdNhomChitieu)
             .OnDelete(DeleteBehavior.Restrict);
        });

        // NhomchtieuThongke
        modelBuilder.Entity<NhomchtieuThongke>(e =>
        {
            e.HasOne(x => x.LinhVuc)
             .WithMany(x => x.NhomChitieus)
             .HasForeignKey(x => x.IdLinhVuc)
             .OnDelete(DeleteBehavior.Restrict);
        });

        // BaocaoDientu - không cascade tránh multiple path
        modelBuilder.Entity<BaocaoDientu>(e =>
        {
            e.HasOne(x => x.Donvi)
             .WithMany()
             .HasForeignKey(x => x.IdDonvi)
             .OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.KyBaocao)
             .WithMany(x => x.BaocaoDietus)
             .HasForeignKey(x => x.IdKyBaocao)
             .OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.NguoiGui)
             .WithMany()
             .HasForeignKey(x => x.IdNguoiGui)
             .OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.NguoiDuyet)
             .WithMany()
             .HasForeignKey(x => x.IdNguoiDuyet)
             .OnDelete(DeleteBehavior.Restrict);
        });

        // ChitieuSolieu
        modelBuilder.Entity<ChitieuSolieu>(e =>
        {
            e.Property(x => x.SoLieuHienTrang).HasPrecision(18, 4);
            e.Property(x => x.SoLieuQuyHoach).HasPrecision(18, 4);
            e.HasOne(x => x.Baocao)
             .WithMany(x => x.ChitieuSolieus)
             .HasForeignKey(x => x.IdBaocao)
             .OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.Chitieu)
             .WithMany()
             .HasForeignKey(x => x.IdChitieu)
             .OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.NguoiCapNhat)
             .WithMany()
             .HasForeignKey(x => x.IdNguoiCapNhat)
             .OnDelete(DeleteBehavior.Restrict);
        });

        // BieumauCotConfig
        modelBuilder.Entity<BieumauCotConfig>(e =>
        {
            e.HasOne(x => x.NhomChitieu)
             .WithMany()
             .HasForeignKey(x => x.IdNhomChitieu)
             .OnDelete(DeleteBehavior.Cascade);
        });

        // ChitieuSolieuCot
        modelBuilder.Entity<ChitieuSolieuCot>(e =>
        {
            e.Property(x => x.GiaTri).HasPrecision(18, 4);
            e.HasIndex(x => new { x.IdBaocao, x.IdChitieu, x.MaCot }).IsUnique();
            e.HasOne(x => x.Baocao)
             .WithMany()
             .HasForeignKey(x => x.IdBaocao)
             .OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.Chitieu)
             .WithMany()
             .HasForeignKey(x => x.IdChitieu)
             .OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.NguoiCapNhat)
             .WithMany()
             .HasForeignKey(x => x.IdNguoiCapNhat)
             .OnDelete(DeleteBehavior.Restrict);
        });

        // ChitieuSolieuHistory
        modelBuilder.Entity<ChitieuSolieuHistory>(e =>
        {
            e.Property(x => x.GiaTriCu).HasPrecision(18, 4);
            e.Property(x => x.GiaTriMoi).HasPrecision(18, 4);
            e.HasIndex(x => new { x.IdBaocao, x.NgaySua });
            e.HasOne(x => x.Baocao)
             .WithMany()
             .HasForeignKey(x => x.IdBaocao)
             .OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.Chitieu)
             .WithMany()
             .HasForeignKey(x => x.IdChitieu)
             .OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.NguoiSua)
             .WithMany()
             .HasForeignKey(x => x.IdNguoiSua)
             .OnDelete(DeleteBehavior.Restrict);
        });

        // TaikhoanLinhVucPhanQuyen — composite PK
        modelBuilder.Entity<TaikhoanLinhVucPhanQuyen>(e =>
        {
            e.HasKey(x => new { x.IdTaikhoan, x.IdLinhVuc });
            e.HasOne(x => x.Taikhoan)
             .WithMany(x => x.LinhVucPhanQuyens)
             .HasForeignKey(x => x.IdTaikhoan)
             .OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.LinhVuc)
             .WithMany()
             .HasForeignKey(x => x.IdLinhVuc)
             .OnDelete(DeleteBehavior.Cascade);
        });

        // HosoVipham — khai báo FK rõ ràng để tránh shadow property trùng lặp
        modelBuilder.Entity<HosoVipham>(e =>
        {
            e.Property(x => x.SoTienPhat).HasPrecision(18, 0);
            e.HasOne(x => x.DonViQuanLy)
             .WithMany()
             .HasForeignKey(x => x.IdDonViQuanLy)
             .OnDelete(DeleteBehavior.SetNull);
            e.HasOne(x => x.NguoiTao)
             .WithMany()
             .HasForeignKey(x => x.IdNguoiTao)
             .OnDelete(DeleteBehavior.SetNull);
        });

        // Seed data - Quyentruycap
        modelBuilder.Entity<Quyentruycap>().HasData(
            new Quyentruycap { Id = 1, TenQuyen = "Quản trị hệ thống", MaQuyen = "Admin", MoTa = "Toàn quyền hệ thống" },
            new Quyentruycap { Id = 2, TenQuyen = "Giám đốc Sở", MaQuyen = "GiamDoc", MoTa = "Xem tổng hợp, phê duyệt cuối" },
            new Quyentruycap { Id = 3, TenQuyen = "Phó Giám đốc", MaQuyen = "PhoGiamDoc", MoTa = "Xem tổng hợp, phê duyệt" },
            new Quyentruycap { Id = 4, TenQuyen = "Lãnh đạo phòng", MaQuyen = "LanhDaoPhong", MoTa = "Quản lý theo phòng chuyên môn" },
            new Quyentruycap { Id = 5, TenQuyen = "Chuyên viên", MaQuyen = "ChuyenVien", MoTa = "Nhập liệu, kiểm tra, trình duyệt" },
            new Quyentruycap { Id = 6, TenQuyen = "Cán bộ cơ sở", MaQuyen = "CanBoCoso", MoTa = "Nhập và gửi báo cáo từ xã/phường" }
        );

        // Seed data - LinhvucThongke
        modelBuilder.Entity<LinhvucThongke>().HasData(
            new LinhvucThongke { Id = 1, MaLinhVuc = "CN", TenLinhVuc = "Công nghiệp", ThuTu = 1 },
            new LinhvucThongke { Id = 2, MaLinhVuc = "NL", TenLinhVuc = "Năng lượng", ThuTu = 2 },
            new LinhvucThongke { Id = 3, MaLinhVuc = "TM", TenLinhVuc = "Thương mại", ThuTu = 3 },
            new LinhvucThongke { Id = 4, MaLinhVuc = "XNK", TenLinhVuc = "Xuất nhập khẩu", ThuTu = 4 },
            new LinhvucThongke { Id = 5, MaLinhVuc = "CCN", TenLinhVuc = "Cụm công nghiệp", ThuTu = 5 },
            new LinhvucThongke { Id = 6, MaLinhVuc = "QLTT", TenLinhVuc = "Quản lý thị trường", ThuTu = 6 }
        );

        // Seed data - NhomchtieuThongke
        modelBuilder.Entity<NhomchtieuThongke>().HasData(
            new NhomchtieuThongke { Id = 1, IdLinhVuc = 1, MaNhom = "CN_KK", TenNhom = "Công nghiệp khai khoáng", ThuTu = 1 },
            new NhomchtieuThongke { Id = 2, IdLinhVuc = 1, MaNhom = "CN_CT", TenNhom = "Công nghiệp chế tạo, chế biến", ThuTu = 2 },
            new NhomchtieuThongke { Id = 3, IdLinhVuc = 2, MaNhom = "NL_DIEN", TenNhom = "Điện lưới quốc gia", ThuTu = 1 },
            new NhomchtieuThongke { Id = 4, IdLinhVuc = 2, MaNhom = "NL_MT", TenNhom = "Điện mặt trời", ThuTu = 2 },
            new NhomchtieuThongke { Id = 5, IdLinhVuc = 2, MaNhom = "NL_GIO", TenNhom = "Điện gió", ThuTu = 3 },
            new NhomchtieuThongke { Id = 6, IdLinhVuc = 3, MaNhom = "TM_BD", TenNhom = "Bán lẻ hàng hóa", ThuTu = 1 },
            new NhomchtieuThongke { Id = 7, IdLinhVuc = 3, MaNhom = "TM_XD", TenNhom = "Xăng dầu", ThuTu = 2 },
            new NhomchtieuThongke { Id = 8, IdLinhVuc = 3, MaNhom = "TM_DT", TenNhom = "Thương mại điện tử", ThuTu = 3 },
            new NhomchtieuThongke { Id = 9, IdLinhVuc = 4, MaNhom = "XNK_XK", TenNhom = "Xuất khẩu", ThuTu = 1 },
            new NhomchtieuThongke { Id = 10, IdLinhVuc = 4, MaNhom = "XNK_NK", TenNhom = "Nhập khẩu", ThuTu = 2 },
            new NhomchtieuThongke { Id = 11, IdLinhVuc = 5, MaNhom = "CCN_HT", TenNhom = "Hạ tầng cụm công nghiệp", ThuTu = 1 },
            new NhomchtieuThongke { Id = 12, IdLinhVuc = 6, MaNhom = "QLTT_KT", TenNhom = "Kiểm tra, giám sát thị trường", ThuTu = 1 }
        );

        // Seed - Đơn vị gốc
        modelBuilder.Entity<CoquanDonvi>().HasData(
            new CoquanDonvi { Id = 1, MaDonvi = "SO_CT_HY", TenDonvi = "Sở Công thương tỉnh Hưng Yên", CapDonvi = "Tinh", IsActive = true, NgayTao = new DateTime(2026, 1, 1) }
        );

        // Seed - Tài khoản Admin mặc định (mật khẩu: Admin@2026)
        modelBuilder.Entity<TaikhoanNguoidung>().HasData(
            new TaikhoanNguoidung
            {
                Id = 1,
                TenDangNhap = "admin",
                HoTen = "Quản trị viên hệ thống",
                IdDonvi = 1,
                MatKhau = BCrypt.Net.BCrypt.HashPassword("Admin@2026"),
                TrangThai = "HoatDong",
                BuocDoiMatKhau = false,
                NgayTao = new DateTime(2026, 1, 1)
            }
        );

        // Gán quyền Admin cho tài khoản admin
        modelBuilder.Entity<NguoidungQuyen>().HasData(
            new NguoidungQuyen { IdNguoidung = 1, IdQuyen = 1, NgayGan = new DateTime(2026, 1, 1) }
        );
    }
}
