using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace baithi.Migrations
{
    /// <inheritdoc />
    public partial class TinhThanhs : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PhuongXas",
                columns: table => new
                {
                    MaPhuongXa = table.Column<string>(type: "TEXT", nullable: false),
                    TenPhuongXa = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PhuongXas", x => x.MaPhuongXa);
                });

            migrationBuilder.CreateTable(
                name: "TinhThanhs",
                columns: table => new
                {
                    MaTinh = table.Column<string>(type: "TEXT", nullable: false),
                    TenTinh = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TinhThanhs", x => x.MaTinh);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PhuongXas");

            migrationBuilder.DropTable(
                name: "TinhThanhs");
        }
    }
}
