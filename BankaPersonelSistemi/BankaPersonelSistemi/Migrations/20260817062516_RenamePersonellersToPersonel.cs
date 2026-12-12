using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BankaPersonelSistemi.Migrations
{
    /// <inheritdoc />
    public partial class RenamePersonellersToPersonel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DovizIslemleri_Personeller_PersonelId",
                table: "DovizIslemleri");

            migrationBuilder.DropForeignKey(
                name: "FK_HesapHareketleri_Personeller_PersonelId",
                table: "HesapHareketleri");

            migrationBuilder.DropForeignKey(
                name: "FK_Hesaplar_Personeller_AcanPersonelId",
                table: "Hesaplar");

            migrationBuilder.DropForeignKey(
                name: "FK_PersonelGirisleri_Personeller_PersonelId",
                table: "PersonelGirisleri");

            migrationBuilder.DropForeignKey(
                name: "FK_Personeller_Subeler_SubeId",
                table: "Personeller");

            migrationBuilder.DropForeignKey(
                name: "FK_Personeller_Unvanlar_UnvanId",
                table: "Personeller");

            migrationBuilder.DropForeignKey(
                name: "FK_Transferler_Personeller_PersonelId",
                table: "Transferler");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Personeller",
                table: "Personeller");

            migrationBuilder.RenameTable(
                name: "Personeller",
                newName: "Personel");

            migrationBuilder.RenameIndex(
                name: "IX_Personeller_UnvanId",
                table: "Personel",
                newName: "IX_Personel_UnvanId");

            migrationBuilder.RenameIndex(
                name: "IX_Personeller_SubeId",
                table: "Personel",
                newName: "IX_Personel_SubeId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Personel",
                table: "Personel",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_DovizIslemleri_Personel_PersonelId",
                table: "DovizIslemleri",
                column: "PersonelId",
                principalTable: "Personel",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_HesapHareketleri_Personel_PersonelId",
                table: "HesapHareketleri",
                column: "PersonelId",
                principalTable: "Personel",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Hesaplar_Personel_AcanPersonelId",
                table: "Hesaplar",
                column: "AcanPersonelId",
                principalTable: "Personel",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Personel_Subeler_SubeId",
                table: "Personel",
                column: "SubeId",
                principalTable: "Subeler",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Personel_Unvanlar_UnvanId",
                table: "Personel",
                column: "UnvanId",
                principalTable: "Unvanlar",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_PersonelGirisleri_Personel_PersonelId",
                table: "PersonelGirisleri",
                column: "PersonelId",
                principalTable: "Personel",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Transferler_Personel_PersonelId",
                table: "Transferler",
                column: "PersonelId",
                principalTable: "Personel",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DovizIslemleri_Personel_PersonelId",
                table: "DovizIslemleri");

            migrationBuilder.DropForeignKey(
                name: "FK_HesapHareketleri_Personel_PersonelId",
                table: "HesapHareketleri");

            migrationBuilder.DropForeignKey(
                name: "FK_Hesaplar_Personel_AcanPersonelId",
                table: "Hesaplar");

            migrationBuilder.DropForeignKey(
                name: "FK_Personel_Subeler_SubeId",
                table: "Personel");

            migrationBuilder.DropForeignKey(
                name: "FK_Personel_Unvanlar_UnvanId",
                table: "Personel");

            migrationBuilder.DropForeignKey(
                name: "FK_PersonelGirisleri_Personel_PersonelId",
                table: "PersonelGirisleri");

            migrationBuilder.DropForeignKey(
                name: "FK_Transferler_Personel_PersonelId",
                table: "Transferler");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Personel",
                table: "Personel");

            migrationBuilder.RenameTable(
                name: "Personel",
                newName: "Personeller");

            migrationBuilder.RenameIndex(
                name: "IX_Personel_UnvanId",
                table: "Personeller",
                newName: "IX_Personeller_UnvanId");

            migrationBuilder.RenameIndex(
                name: "IX_Personel_SubeId",
                table: "Personeller",
                newName: "IX_Personeller_SubeId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Personeller",
                table: "Personeller",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_DovizIslemleri_Personeller_PersonelId",
                table: "DovizIslemleri",
                column: "PersonelId",
                principalTable: "Personeller",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_HesapHareketleri_Personeller_PersonelId",
                table: "HesapHareketleri",
                column: "PersonelId",
                principalTable: "Personeller",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Hesaplar_Personeller_AcanPersonelId",
                table: "Hesaplar",
                column: "AcanPersonelId",
                principalTable: "Personeller",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_PersonelGirisleri_Personeller_PersonelId",
                table: "PersonelGirisleri",
                column: "PersonelId",
                principalTable: "Personeller",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Personeller_Subeler_SubeId",
                table: "Personeller",
                column: "SubeId",
                principalTable: "Subeler",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Personeller_Unvanlar_UnvanId",
                table: "Personeller",
                column: "UnvanId",
                principalTable: "Unvanlar",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Transferler_Personeller_PersonelId",
                table: "Transferler",
                column: "PersonelId",
                principalTable: "Personeller",
                principalColumn: "Id");
        }
    }
}
