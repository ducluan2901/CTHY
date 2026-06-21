using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CongthuongHY.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddLinhVucPhanQuyen : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "TaikhoanLinhVucPhanQuyens",
                columns: table => new
                {
                    IdTaikhoan = table.Column<int>(type: "int", nullable: false),
                    IdLinhVuc = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TaikhoanLinhVucPhanQuyens", x => new { x.IdTaikhoan, x.IdLinhVuc });
                    table.ForeignKey(
                        name: "FK_TaikhoanLinhVucPhanQuyens_LinhvucThongkes_IdLinhVuc",
                        column: x => x.IdLinhVuc,
                        principalTable: "LinhvucThongkes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TaikhoanLinhVucPhanQuyens_TaikhoanNguoidungs_IdTaikhoan",
                        column: x => x.IdTaikhoan,
                        principalTable: "TaikhoanNguoidungs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.UpdateData(
                table: "TaikhoanNguoidungs",
                keyColumn: "Id",
                keyValue: 1,
                column: "MatKhau",
                value: "$2a$11$MEu.VPmzczAgpD9gMtRsJOZHWs3UEf3ZmZf3q69TWSkeAEbsJ0iiy");

            migrationBuilder.CreateIndex(
                name: "IX_TaikhoanLinhVucPhanQuyens_IdLinhVuc",
                table: "TaikhoanLinhVucPhanQuyens",
                column: "IdLinhVuc");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TaikhoanLinhVucPhanQuyens");

            migrationBuilder.UpdateData(
                table: "TaikhoanNguoidungs",
                keyColumn: "Id",
                keyValue: 1,
                column: "MatKhau",
                value: "$2a$11$NR/gNTF28a6lzdFoLPyiyuQJTtBVIB/NWltFN0CNkU6eonMjGkgCy");
        }
    }
}
