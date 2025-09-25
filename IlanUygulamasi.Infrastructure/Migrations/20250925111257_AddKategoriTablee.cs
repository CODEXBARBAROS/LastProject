using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IlanUygulamasi.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddKategoriTablee : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_IlanKategori_Ilanlar_IlanlarId",
                table: "IlanKategori");

            migrationBuilder.DropForeignKey(
                name: "FK_IlanKategori_Kategori_KategorilerId",
                table: "IlanKategori");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Kategori",
                table: "Kategori");

            migrationBuilder.DropPrimaryKey(
                name: "PK_IlanKategori",
                table: "IlanKategori");

            migrationBuilder.RenameTable(
                name: "Kategori",
                newName: "Kategoriler");

            migrationBuilder.RenameTable(
                name: "IlanKategori",
                newName: "IlanKategorileri");

            migrationBuilder.RenameIndex(
                name: "IX_IlanKategori_KategorilerId",
                table: "IlanKategorileri",
                newName: "IX_IlanKategorileri_KategorilerId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Kategoriler",
                table: "Kategoriler",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_IlanKategorileri",
                table: "IlanKategorileri",
                columns: new[] { "IlanlarId", "KategorilerId" });

            migrationBuilder.AddForeignKey(
                name: "FK_IlanKategorileri_Ilanlar_IlanlarId",
                table: "IlanKategorileri",
                column: "IlanlarId",
                principalTable: "Ilanlar",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_IlanKategorileri_Kategoriler_KategorilerId",
                table: "IlanKategorileri",
                column: "KategorilerId",
                principalTable: "Kategoriler",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_IlanKategorileri_Ilanlar_IlanlarId",
                table: "IlanKategorileri");

            migrationBuilder.DropForeignKey(
                name: "FK_IlanKategorileri_Kategoriler_KategorilerId",
                table: "IlanKategorileri");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Kategoriler",
                table: "Kategoriler");

            migrationBuilder.DropPrimaryKey(
                name: "PK_IlanKategorileri",
                table: "IlanKategorileri");

            migrationBuilder.RenameTable(
                name: "Kategoriler",
                newName: "Kategori");

            migrationBuilder.RenameTable(
                name: "IlanKategorileri",
                newName: "IlanKategori");

            migrationBuilder.RenameIndex(
                name: "IX_IlanKategorileri_KategorilerId",
                table: "IlanKategori",
                newName: "IX_IlanKategori_KategorilerId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Kategori",
                table: "Kategori",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_IlanKategori",
                table: "IlanKategori",
                columns: new[] { "IlanlarId", "KategorilerId" });

            migrationBuilder.AddForeignKey(
                name: "FK_IlanKategori_Ilanlar_IlanlarId",
                table: "IlanKategori",
                column: "IlanlarId",
                principalTable: "Ilanlar",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_IlanKategori_Kategori_KategorilerId",
                table: "IlanKategori",
                column: "KategorilerId",
                principalTable: "Kategori",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
