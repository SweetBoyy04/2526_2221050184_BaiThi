using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace baithi.Migrations
{
    /// <inheritdoc />
    public partial class PhuongXas : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "MaTinh",
                table: "PhuongXas",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "TinhThanhMaTinh",
                table: "PhuongXas",
                type: "TEXT",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_PhuongXas_TinhThanhMaTinh",
                table: "PhuongXas",
                column: "TinhThanhMaTinh");

            migrationBuilder.AddForeignKey(
                name: "FK_PhuongXas_TinhThanhs_TinhThanhMaTinh",
                table: "PhuongXas",
                column: "TinhThanhMaTinh",
                principalTable: "TinhThanhs",
                principalColumn: "MaTinh");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PhuongXas_TinhThanhs_TinhThanhMaTinh",
                table: "PhuongXas");

            migrationBuilder.DropIndex(
                name: "IX_PhuongXas_TinhThanhMaTinh",
                table: "PhuongXas");

            migrationBuilder.DropColumn(
                name: "MaTinh",
                table: "PhuongXas");

            migrationBuilder.DropColumn(
                name: "TinhThanhMaTinh",
                table: "PhuongXas");
        }
    }
}
