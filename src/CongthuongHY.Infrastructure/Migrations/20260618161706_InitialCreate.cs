using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace CongthuongHY.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "BackupLogs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LoaiBackup = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ThoiGianBatDau = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ThoiGianKetThuc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    KetQua = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    DuongDanFile = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    KichThuocBytes = table.Column<long>(type: "bigint", nullable: true),
                    GhiChu = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BackupLogs", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "CoquanDonvis",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaDonvi = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    TenDonvi = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    IdParent = table.Column<int>(type: "int", nullable: true),
                    CapDonvi = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    DiaChi = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    DienThoai = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CoquanDonvis", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CoquanDonvis_CoquanDonvis_IdParent",
                        column: x => x.IdParent,
                        principalTable: "CoquanDonvis",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "LinhvucThongkes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaLinhVuc = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    TenLinhVuc = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    ThuTu = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LinhvucThongkes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Quyentruycaps",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenQuyen = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    MaQuyen = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    MoTa = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Quyentruycaps", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TaikhoanNguoidungs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdDonvi = table.Column<int>(type: "int", nullable: false),
                    TenDangNhap = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    MatKhau = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    HoTen = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    SoDienThoai = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    TrangThai = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    BuocDoiMatKhau = table.Column<bool>(type: "bit", nullable: false),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NgayDangNhapCuoi = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TaikhoanNguoidungs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TaikhoanNguoidungs_CoquanDonvis_IdDonvi",
                        column: x => x.IdDonvi,
                        principalTable: "CoquanDonvis",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DanhmucBieumaus",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaBieumau = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    TenBieumau = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    LoaiBieumau = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    IdLinhVuc = table.Column<int>(type: "int", nullable: true),
                    MoTa = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    LinhVucId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DanhmucBieumaus", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DanhmucBieumaus_LinhvucThongkes_LinhVucId",
                        column: x => x.LinhVucId,
                        principalTable: "LinhvucThongkes",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "NhomchtieuThongkes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdLinhVuc = table.Column<int>(type: "int", nullable: false),
                    MaNhom = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    TenNhom = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    ThuTu = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NhomchtieuThongkes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_NhomchtieuThongkes_LinhvucThongkes_IdLinhVuc",
                        column: x => x.IdLinhVuc,
                        principalTable: "LinhvucThongkes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "FileUploads",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenGoc = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    TenLuuTru = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    DuongDan = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    KieuFile = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    PhanMoRong = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    KichThuoc = table.Column<long>(type: "bigint", nullable: false),
                    IdNguoiUpload = table.Column<int>(type: "int", nullable: true),
                    NgayUpload = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NguoiUploadId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FileUploads", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FileUploads_TaikhoanNguoidungs_NguoiUploadId",
                        column: x => x.NguoiUploadId,
                        principalTable: "TaikhoanNguoidungs",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "HosoViphams",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LoaiVipham = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    TenDonViViPham = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    DiaChi = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    NoiDungVipham = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NgayKiemTra = table.Column<DateTime>(type: "datetime2", nullable: false),
                    HinhThucXuLy = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    SoTienPhat = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    TrangThai = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    IdDonViQuanLy = table.Column<int>(type: "int", nullable: true),
                    IdNguoiTao = table.Column<int>(type: "int", nullable: true),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DonViQuanLyId = table.Column<int>(type: "int", nullable: true),
                    NguoiTaoId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HosoViphams", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HosoViphams_CoquanDonvis_DonViQuanLyId",
                        column: x => x.DonViQuanLyId,
                        principalTable: "CoquanDonvis",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_HosoViphams_TaikhoanNguoidungs_NguoiTaoId",
                        column: x => x.NguoiTaoId,
                        principalTable: "TaikhoanNguoidungs",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "KyBaocaos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenKy = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    LoaiKy = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    TuNgay = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DenNgay = table.Column<DateTime>(type: "datetime2", nullable: false),
                    HanNopBaocao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TrangThai = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    IdNguoiTao = table.Column<int>(type: "int", nullable: true),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NguoiTaoId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KyBaocaos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_KyBaocaos_TaikhoanNguoidungs_NguoiTaoId",
                        column: x => x.NguoiTaoId,
                        principalTable: "TaikhoanNguoidungs",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "NguoidungQuyens",
                columns: table => new
                {
                    IdNguoidung = table.Column<int>(type: "int", nullable: false),
                    IdQuyen = table.Column<int>(type: "int", nullable: false),
                    NgayGan = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NguoidungQuyens", x => new { x.IdNguoidung, x.IdQuyen });
                    table.ForeignKey(
                        name: "FK_NguoidungQuyens_Quyentruycaps_IdQuyen",
                        column: x => x.IdQuyen,
                        principalTable: "Quyentruycaps",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_NguoidungQuyens_TaikhoanNguoidungs_IdNguoidung",
                        column: x => x.IdNguoidung,
                        principalTable: "TaikhoanNguoidungs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "NhatkyHethongs",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdNguoidung = table.Column<int>(type: "int", nullable: false),
                    HanhDong = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    TenBang = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    IdBanGhi = table.Column<int>(type: "int", nullable: true),
                    MoTa = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    DiaChiIp = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ThoiGian = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NhatkyHethongs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_NhatkyHethongs_TaikhoanNguoidungs_IdNguoidung",
                        column: x => x.IdNguoidung,
                        principalTable: "TaikhoanNguoidungs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "BieumauVanbans",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdBieumau = table.Column<int>(type: "int", nullable: false),
                    TenFile = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    DuongDanFile = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    NgayHieuLuc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    BieumauId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BieumauVanbans", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BieumauVanbans_DanhmucBieumaus_BieumauId",
                        column: x => x.BieumauId,
                        principalTable: "DanhmucBieumaus",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "DanhmucChitieus",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdLinhVuc = table.Column<int>(type: "int", nullable: false),
                    IdNhomChitieu = table.Column<int>(type: "int", nullable: false),
                    MaChitieu = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    TenChitieu = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DonViTinh = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    LoaiDuLieu = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ThuTu = table.Column<int>(type: "int", nullable: false),
                    GhiChu = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DanhmucChitieus", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DanhmucChitieus_LinhvucThongkes_IdLinhVuc",
                        column: x => x.IdLinhVuc,
                        principalTable: "LinhvucThongkes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DanhmucChitieus_NhomchtieuThongkes_IdNhomChitieu",
                        column: x => x.IdNhomChitieu,
                        principalTable: "NhomchtieuThongkes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "BaocaoDietus",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdDonvi = table.Column<int>(type: "int", nullable: false),
                    IdKyBaocao = table.Column<int>(type: "int", nullable: false),
                    TrangThai = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NgayGui = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NgayDuyet = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IdNguoiGui = table.Column<int>(type: "int", nullable: true),
                    IdNguoiDuyet = table.Column<int>(type: "int", nullable: true),
                    LyDoTraLai = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    LanGui = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BaocaoDietus", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BaocaoDietus_CoquanDonvis_IdDonvi",
                        column: x => x.IdDonvi,
                        principalTable: "CoquanDonvis",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_BaocaoDietus_KyBaocaos_IdKyBaocao",
                        column: x => x.IdKyBaocao,
                        principalTable: "KyBaocaos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_BaocaoDietus_TaikhoanNguoidungs_IdNguoiDuyet",
                        column: x => x.IdNguoiDuyet,
                        principalTable: "TaikhoanNguoidungs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_BaocaoDietus_TaikhoanNguoidungs_IdNguoiGui",
                        column: x => x.IdNguoiGui,
                        principalTable: "TaikhoanNguoidungs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ChitieuSolieus",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdBaocao = table.Column<int>(type: "int", nullable: false),
                    IdChitieu = table.Column<int>(type: "int", nullable: false),
                    SoLieuHienTrang = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    SoLieuQuyHoach = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    GhiChu = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    NgayCapNhat = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IdNguoiCapNhat = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChitieuSolieus", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ChitieuSolieus_BaocaoDietus_IdBaocao",
                        column: x => x.IdBaocao,
                        principalTable: "BaocaoDietus",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ChitieuSolieus_DanhmucChitieus_IdChitieu",
                        column: x => x.IdChitieu,
                        principalTable: "DanhmucChitieus",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ChitieuSolieus_TaikhoanNguoidungs_IdNguoiCapNhat",
                        column: x => x.IdNguoiCapNhat,
                        principalTable: "TaikhoanNguoidungs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "LinhvucThongkes",
                columns: new[] { "Id", "IsActive", "MaLinhVuc", "TenLinhVuc", "ThuTu" },
                values: new object[,]
                {
                    { 1, true, "CN", "Công nghiệp", 1 },
                    { 2, true, "NL", "Năng lượng", 2 },
                    { 3, true, "TM", "Thương mại", 3 },
                    { 4, true, "XNK", "Xuất nhập khẩu", 4 },
                    { 5, true, "CCN", "Cụm công nghiệp", 5 },
                    { 6, true, "QLTT", "Quản lý thị trường", 6 }
                });

            migrationBuilder.InsertData(
                table: "Quyentruycaps",
                columns: new[] { "Id", "IsActive", "MaQuyen", "MoTa", "TenQuyen" },
                values: new object[,]
                {
                    { 1, true, "Admin", "Toàn quyền hệ thống", "Quản trị hệ thống" },
                    { 2, true, "GiamDoc", "Xem tổng hợp, phê duyệt cuối", "Giám đốc Sở" },
                    { 3, true, "PhoGiamDoc", "Xem tổng hợp, phê duyệt", "Phó Giám đốc" },
                    { 4, true, "LanhDaoPhong", "Quản lý theo phòng chuyên môn", "Lãnh đạo phòng" },
                    { 5, true, "ChuyenVien", "Nhập liệu, kiểm tra, trình duyệt", "Chuyên viên" },
                    { 6, true, "CanBoCoso", "Nhập và gửi báo cáo từ xã/phường", "Cán bộ cơ sở" }
                });

            migrationBuilder.InsertData(
                table: "NhomchtieuThongkes",
                columns: new[] { "Id", "IdLinhVuc", "IsActive", "MaNhom", "TenNhom", "ThuTu" },
                values: new object[,]
                {
                    { 1, 1, true, "CN_KK", "Công nghiệp khai khoáng", 1 },
                    { 2, 1, true, "CN_CT", "Công nghiệp chế tạo, chế biến", 2 },
                    { 3, 2, true, "NL_DIEN", "Điện lưới quốc gia", 1 },
                    { 4, 2, true, "NL_MT", "Điện mặt trời", 2 },
                    { 5, 2, true, "NL_GIO", "Điện gió", 3 },
                    { 6, 3, true, "TM_BD", "Bán lẻ hàng hóa", 1 },
                    { 7, 3, true, "TM_XD", "Xăng dầu", 2 },
                    { 8, 3, true, "TM_DT", "Thương mại điện tử", 3 },
                    { 9, 4, true, "XNK_XK", "Xuất khẩu", 1 },
                    { 10, 4, true, "XNK_NK", "Nhập khẩu", 2 },
                    { 11, 5, true, "CCN_HT", "Hạ tầng cụm công nghiệp", 1 },
                    { 12, 6, true, "QLTT_KT", "Kiểm tra, giám sát thị trường", 1 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_BaocaoDietus_IdDonvi",
                table: "BaocaoDietus",
                column: "IdDonvi");

            migrationBuilder.CreateIndex(
                name: "IX_BaocaoDietus_IdKyBaocao",
                table: "BaocaoDietus",
                column: "IdKyBaocao");

            migrationBuilder.CreateIndex(
                name: "IX_BaocaoDietus_IdNguoiDuyet",
                table: "BaocaoDietus",
                column: "IdNguoiDuyet");

            migrationBuilder.CreateIndex(
                name: "IX_BaocaoDietus_IdNguoiGui",
                table: "BaocaoDietus",
                column: "IdNguoiGui");

            migrationBuilder.CreateIndex(
                name: "IX_BieumauVanbans_BieumauId",
                table: "BieumauVanbans",
                column: "BieumauId");

            migrationBuilder.CreateIndex(
                name: "IX_ChitieuSolieus_IdBaocao",
                table: "ChitieuSolieus",
                column: "IdBaocao");

            migrationBuilder.CreateIndex(
                name: "IX_ChitieuSolieus_IdChitieu",
                table: "ChitieuSolieus",
                column: "IdChitieu");

            migrationBuilder.CreateIndex(
                name: "IX_ChitieuSolieus_IdNguoiCapNhat",
                table: "ChitieuSolieus",
                column: "IdNguoiCapNhat");

            migrationBuilder.CreateIndex(
                name: "IX_CoquanDonvis_IdParent",
                table: "CoquanDonvis",
                column: "IdParent");

            migrationBuilder.CreateIndex(
                name: "IX_CoquanDonvis_MaDonvi",
                table: "CoquanDonvis",
                column: "MaDonvi",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_DanhmucBieumaus_LinhVucId",
                table: "DanhmucBieumaus",
                column: "LinhVucId");

            migrationBuilder.CreateIndex(
                name: "IX_DanhmucChitieus_IdLinhVuc",
                table: "DanhmucChitieus",
                column: "IdLinhVuc");

            migrationBuilder.CreateIndex(
                name: "IX_DanhmucChitieus_IdNhomChitieu",
                table: "DanhmucChitieus",
                column: "IdNhomChitieu");

            migrationBuilder.CreateIndex(
                name: "IX_DanhmucChitieus_MaChitieu",
                table: "DanhmucChitieus",
                column: "MaChitieu",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_FileUploads_NguoiUploadId",
                table: "FileUploads",
                column: "NguoiUploadId");

            migrationBuilder.CreateIndex(
                name: "IX_HosoViphams_DonViQuanLyId",
                table: "HosoViphams",
                column: "DonViQuanLyId");

            migrationBuilder.CreateIndex(
                name: "IX_HosoViphams_NguoiTaoId",
                table: "HosoViphams",
                column: "NguoiTaoId");

            migrationBuilder.CreateIndex(
                name: "IX_KyBaocaos_NguoiTaoId",
                table: "KyBaocaos",
                column: "NguoiTaoId");

            migrationBuilder.CreateIndex(
                name: "IX_NguoidungQuyens_IdQuyen",
                table: "NguoidungQuyens",
                column: "IdQuyen");

            migrationBuilder.CreateIndex(
                name: "IX_NhatkyHethongs_IdNguoidung",
                table: "NhatkyHethongs",
                column: "IdNguoidung");

            migrationBuilder.CreateIndex(
                name: "IX_NhomchtieuThongkes_IdLinhVuc",
                table: "NhomchtieuThongkes",
                column: "IdLinhVuc");

            migrationBuilder.CreateIndex(
                name: "IX_TaikhoanNguoidungs_IdDonvi",
                table: "TaikhoanNguoidungs",
                column: "IdDonvi");

            migrationBuilder.CreateIndex(
                name: "IX_TaikhoanNguoidungs_TenDangNhap",
                table: "TaikhoanNguoidungs",
                column: "TenDangNhap",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BackupLogs");

            migrationBuilder.DropTable(
                name: "BieumauVanbans");

            migrationBuilder.DropTable(
                name: "ChitieuSolieus");

            migrationBuilder.DropTable(
                name: "FileUploads");

            migrationBuilder.DropTable(
                name: "HosoViphams");

            migrationBuilder.DropTable(
                name: "NguoidungQuyens");

            migrationBuilder.DropTable(
                name: "NhatkyHethongs");

            migrationBuilder.DropTable(
                name: "DanhmucBieumaus");

            migrationBuilder.DropTable(
                name: "BaocaoDietus");

            migrationBuilder.DropTable(
                name: "DanhmucChitieus");

            migrationBuilder.DropTable(
                name: "Quyentruycaps");

            migrationBuilder.DropTable(
                name: "KyBaocaos");

            migrationBuilder.DropTable(
                name: "NhomchtieuThongkes");

            migrationBuilder.DropTable(
                name: "TaikhoanNguoidungs");

            migrationBuilder.DropTable(
                name: "LinhvucThongkes");

            migrationBuilder.DropTable(
                name: "CoquanDonvis");
        }
    }
}
