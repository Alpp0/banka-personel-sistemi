using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BankaPersonelSistemi.Migrations
{
    /// <inheritdoc />
    public partial class AddUniqueBusinessKeys : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "TCKN",
                table: "Personel",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "SicilNo",
                table: "Personel",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Eposta",
                table: "Personel",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "VKN",
                table: "Musteriler",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TCKN",
                table: "Musteriler",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "IBAN",
                table: "Hesaplar",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "HesapNo",
                table: "Hesaplar",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.CreateIndex(
                name: "IX_Personel_Eposta",
                table: "Personel",
                column: "Eposta",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Personel_SicilNo",
                table: "Personel",
                column: "SicilNo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Personel_TCKN",
                table: "Personel",
                column: "TCKN",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Musteriler_TCKN",
                table: "Musteriler",
                column: "TCKN",
                unique: true,
                filter: "[TCKN] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Musteriler_VKN",
                table: "Musteriler",
                column: "VKN",
                unique: true,
                filter: "[VKN] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Hesaplar_HesapNo",
                table: "Hesaplar",
                column: "HesapNo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Hesaplar_IBAN",
                table: "Hesaplar",
                column: "IBAN",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Personel_Eposta",
                table: "Personel");

            migrationBuilder.DropIndex(
                name: "IX_Personel_SicilNo",
                table: "Personel");

            migrationBuilder.DropIndex(
                name: "IX_Personel_TCKN",
                table: "Personel");

            migrationBuilder.DropIndex(
                name: "IX_Musteriler_TCKN",
                table: "Musteriler");

            migrationBuilder.DropIndex(
                name: "IX_Musteriler_VKN",
                table: "Musteriler");

            migrationBuilder.DropIndex(
                name: "IX_Hesaplar_HesapNo",
                table: "Hesaplar");

            migrationBuilder.DropIndex(
                name: "IX_Hesaplar_IBAN",
                table: "Hesaplar");

            migrationBuilder.AlterColumn<string>(
                name: "TCKN",
                table: "Personel",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "SicilNo",
                table: "Personel",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "Eposta",
                table: "Personel",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "VKN",
                table: "Musteriler",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TCKN",
                table: "Musteriler",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "IBAN",
                table: "Hesaplar",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "HesapNo",
                table: "Hesaplar",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");
        }
    }
}
