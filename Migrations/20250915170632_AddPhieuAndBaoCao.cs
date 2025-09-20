using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuanLyVatTu.Migrations
{
    /// <inheritdoc />
    public partial class AddPhieuAndBaoCao : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PhieuNhaps_NhaCungCaps_NhaCungCapId",
                table: "PhieuNhaps");

            migrationBuilder.AlterColumn<int>(
                name: "NhaCungCapId",
                table: "PhieuNhaps",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_PhieuNhaps_NhaCungCaps_NhaCungCapId",
                table: "PhieuNhaps",
                column: "NhaCungCapId",
                principalTable: "NhaCungCaps",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PhieuNhaps_NhaCungCaps_NhaCungCapId",
                table: "PhieuNhaps");

            migrationBuilder.AlterColumn<int>(
                name: "NhaCungCapId",
                table: "PhieuNhaps",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddForeignKey(
                name: "FK_PhieuNhaps_NhaCungCaps_NhaCungCapId",
                table: "PhieuNhaps",
                column: "NhaCungCapId",
                principalTable: "NhaCungCaps",
                principalColumn: "Id");
        }
    }
}
