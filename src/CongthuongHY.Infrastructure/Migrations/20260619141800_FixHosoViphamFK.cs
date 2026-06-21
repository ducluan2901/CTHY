using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CongthuongHY.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class FixHosoViphamFK : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_HosoViphams_CoquanDonvis_DonViQuanLyId",
                table: "HosoViphams");

            migrationBuilder.DropForeignKey(
                name: "FK_HosoViphams_TaikhoanNguoidungs_NguoiTaoId",
                table: "HosoViphams");

            migrationBuilder.DropIndex(
                name: "IX_HosoViphams_DonViQuanLyId",
                table: "HosoViphams");

            migrationBuilder.DropIndex(
                name: "IX_HosoViphams_NguoiTaoId",
                table: "HosoViphams");

            migrationBuilder.DropColumn(
                name: "DonViQuanLyId",
                table: "HosoViphams");

            migrationBuilder.DropColumn(
                name: "NguoiTaoId",
                table: "HosoViphams");

            migrationBuilder.UpdateData(
                table: "TaikhoanNguoidungs",
                keyColumn: "Id",
                keyValue: 1,
                column: "MatKhau",
                value: "$2a$11$/nNR2AlUfOlrwMHynJ03xeAXWMA0xXS7a0dfprRe43Ozc0ngclefu");

            migrationBuilder.CreateIndex(
                name: "IX_HosoViphams_IdDonViQuanLy",
                table: "HosoViphams",
                column: "IdDonViQuanLy");

            migrationBuilder.CreateIndex(
                name: "IX_HosoViphams_IdNguoiTao",
                table: "HosoViphams",
                column: "IdNguoiTao");

            migrationBuilder.AddForeignKey(
                name: "FK_HosoViphams_CoquanDonvis_IdDonViQuanLy",
                table: "HosoViphams",
                column: "IdDonViQuanLy",
                principalTable: "CoquanDonvis",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_HosoViphams_TaikhoanNguoidungs_IdNguoiTao",
                table: "HosoViphams",
                column: "IdNguoiTao",
                principalTable: "TaikhoanNguoidungs",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_HosoViphams_CoquanDonvis_IdDonViQuanLy",
                table: "HosoViphams");

            migrationBuilder.DropForeignKey(
                name: "FK_HosoViphams_TaikhoanNguoidungs_IdNguoiTao",
                table: "HosoViphams");

            migrationBuilder.DropIndex(
                name: "IX_HosoViphams_IdDonViQuanLy",
                table: "HosoViphams");

            migrationBuilder.DropIndex(
                name: "IX_HosoViphams_IdNguoiTao",
                table: "HosoViphams");

            migrationBuilder.AddColumn<int>(
                name: "DonViQuanLyId",
                table: "HosoViphams",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "NguoiTaoId",
                table: "HosoViphams",
                type: "int",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "TaikhoanNguoidungs",
                keyColumn: "Id",
                keyValue: 1,
                column: "MatKhau",
                value: "$2a$11$oSZDQ0TcetUSRJCiVecnZetVTJHTDcicP4/n7YE.gN072174LmG8m");

            migrationBuilder.CreateIndex(
                name: "IX_HosoViphams_DonViQuanLyId",
                table: "HosoViphams",
                column: "DonViQuanLyId");

            migrationBuilder.CreateIndex(
                name: "IX_HosoViphams_NguoiTaoId",
                table: "HosoViphams",
                column: "NguoiTaoId");

            migrationBuilder.AddForeignKey(
                name: "FK_HosoViphams_CoquanDonvis_DonViQuanLyId",
                table: "HosoViphams",
                column: "DonViQuanLyId",
                principalTable: "CoquanDonvis",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_HosoViphams_TaikhoanNguoidungs_NguoiTaoId",
                table: "HosoViphams",
                column: "NguoiTaoId",
                principalTable: "TaikhoanNguoidungs",
                principalColumn: "Id");
        }
    }
}
