using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CongthuongHY.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddSolieuHistory : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ChitieuSolieuHistories",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdBaocao = table.Column<int>(type: "int", nullable: false),
                    IdChitieu = table.Column<int>(type: "int", nullable: false),
                    MaCot = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    GiaTriCu = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: true),
                    GiaTriMoi = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: true),
                    IdNguoiSua = table.Column<int>(type: "int", nullable: true),
                    NgaySua = table.Column<DateTime>(type: "datetime2", nullable: false),
                    HanhDong = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LanGui = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChitieuSolieuHistories", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ChitieuSolieuHistories_BaocaoDietus_IdBaocao",
                        column: x => x.IdBaocao,
                        principalTable: "BaocaoDietus",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ChitieuSolieuHistories_DanhmucChitieus_IdChitieu",
                        column: x => x.IdChitieu,
                        principalTable: "DanhmucChitieus",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ChitieuSolieuHistories_TaikhoanNguoidungs_IdNguoiSua",
                        column: x => x.IdNguoiSua,
                        principalTable: "TaikhoanNguoidungs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.UpdateData(
                table: "TaikhoanNguoidungs",
                keyColumn: "Id",
                keyValue: 1,
                column: "MatKhau",
                value: "$2a$11$NR/gNTF28a6lzdFoLPyiyuQJTtBVIB/NWltFN0CNkU6eonMjGkgCy");

            migrationBuilder.CreateIndex(
                name: "IX_ChitieuSolieuHistories_IdBaocao_NgaySua",
                table: "ChitieuSolieuHistories",
                columns: new[] { "IdBaocao", "NgaySua" });

            migrationBuilder.CreateIndex(
                name: "IX_ChitieuSolieuHistories_IdChitieu",
                table: "ChitieuSolieuHistories",
                column: "IdChitieu");

            migrationBuilder.CreateIndex(
                name: "IX_ChitieuSolieuHistories_IdNguoiSua",
                table: "ChitieuSolieuHistories",
                column: "IdNguoiSua");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ChitieuSolieuHistories");

            migrationBuilder.UpdateData(
                table: "TaikhoanNguoidungs",
                keyColumn: "Id",
                keyValue: 1,
                column: "MatKhau",
                value: "$2a$11$0Qo2qwQbvmCt8xpHCyewguNdHF9UhE00d953lw5H2PwCUC/IOwD4.");
        }
    }
}
