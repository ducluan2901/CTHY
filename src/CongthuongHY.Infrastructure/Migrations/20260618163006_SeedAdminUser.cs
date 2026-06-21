using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CongthuongHY.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class SeedAdminUser : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "CoquanDonvis",
                columns: new[] { "Id", "CapDonvi", "DiaChi", "DienThoai", "Email", "IdParent", "IsActive", "MaDonvi", "NgayTao", "TenDonvi" },
                values: new object[] { 1, "Tinh", null, null, null, null, true, "SO_CT_HY", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Sở Công thương tỉnh Hưng Yên" });

            migrationBuilder.InsertData(
                table: "TaikhoanNguoidungs",
                columns: new[] { "Id", "BuocDoiMatKhau", "Email", "HoTen", "IdDonvi", "MatKhau", "NgayDangNhapCuoi", "NgayTao", "SoDienThoai", "TenDangNhap", "TrangThai" },
                values: new object[] { 1, false, null, "Quản trị viên hệ thống", 1, "$2a$11$oSZDQ0TcetUSRJCiVecnZetVTJHTDcicP4/n7YE.gN072174LmG8m", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "admin", "HoatDong" });

            migrationBuilder.InsertData(
                table: "NguoidungQuyens",
                columns: new[] { "IdNguoidung", "IdQuyen", "NgayGan" },
                values: new object[] { 1, 1, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "NguoidungQuyens",
                keyColumns: new[] { "IdNguoidung", "IdQuyen" },
                keyValues: new object[] { 1, 1 });

            migrationBuilder.DeleteData(
                table: "TaikhoanNguoidungs",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "CoquanDonvis",
                keyColumn: "Id",
                keyValue: 1);
        }
    }
}
