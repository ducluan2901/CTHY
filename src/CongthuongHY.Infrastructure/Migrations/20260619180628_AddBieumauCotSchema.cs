using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CongthuongHY.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddBieumauCotSchema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "BieumauCotConfigs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdNhomChitieu = table.Column<int>(type: "int", nullable: false),
                    MaCot = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TenCot = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ThuTu = table.Column<int>(type: "int", nullable: false),
                    IsCalculated = table.Column<bool>(type: "bit", nullable: false),
                    Formula = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BieumauCotConfigs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BieumauCotConfigs_NhomchtieuThongkes_IdNhomChitieu",
                        column: x => x.IdNhomChitieu,
                        principalTable: "NhomchtieuThongkes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ChitieuSolieuCots",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdBaocao = table.Column<int>(type: "int", nullable: false),
                    IdChitieu = table.Column<int>(type: "int", nullable: false),
                    MaCot = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    GiaTri = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: true),
                    NgayCapNhat = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IdNguoiCapNhat = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChitieuSolieuCots", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ChitieuSolieuCots_BaocaoDietus_IdBaocao",
                        column: x => x.IdBaocao,
                        principalTable: "BaocaoDietus",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ChitieuSolieuCots_DanhmucChitieus_IdChitieu",
                        column: x => x.IdChitieu,
                        principalTable: "DanhmucChitieus",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ChitieuSolieuCots_TaikhoanNguoidungs_IdNguoiCapNhat",
                        column: x => x.IdNguoiCapNhat,
                        principalTable: "TaikhoanNguoidungs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.UpdateData(
                table: "TaikhoanNguoidungs",
                keyColumn: "Id",
                keyValue: 1,
                column: "MatKhau",
                value: "$2a$11$0Qo2qwQbvmCt8xpHCyewguNdHF9UhE00d953lw5H2PwCUC/IOwD4.");

            migrationBuilder.CreateIndex(
                name: "IX_BieumauCotConfigs_IdNhomChitieu",
                table: "BieumauCotConfigs",
                column: "IdNhomChitieu");

            migrationBuilder.CreateIndex(
                name: "IX_ChitieuSolieuCots_IdBaocao_IdChitieu_MaCot",
                table: "ChitieuSolieuCots",
                columns: new[] { "IdBaocao", "IdChitieu", "MaCot" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ChitieuSolieuCots_IdChitieu",
                table: "ChitieuSolieuCots",
                column: "IdChitieu");

            migrationBuilder.CreateIndex(
                name: "IX_ChitieuSolieuCots_IdNguoiCapNhat",
                table: "ChitieuSolieuCots",
                column: "IdNguoiCapNhat");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BieumauCotConfigs");

            migrationBuilder.DropTable(
                name: "ChitieuSolieuCots");

            migrationBuilder.UpdateData(
                table: "TaikhoanNguoidungs",
                keyColumn: "Id",
                keyValue: 1,
                column: "MatKhau",
                value: "$2a$11$/nNR2AlUfOlrwMHynJ03xeAXWMA0xXS7a0dfprRe43Ozc0ngclefu");
        }
    }
}
