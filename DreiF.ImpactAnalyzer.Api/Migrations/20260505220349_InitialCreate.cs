using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DreiF.ImpactAnalyzer.Api.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SoftwareAssets",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Bezeichnung = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Typ = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    Kritikalitaet = table.Column<int>(type: "int", nullable: false, defaultValue: 2),
                    SystemGruppe = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    TechnischerPfad = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Verantwortlicher = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    VerantwortlicherEmail = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    LastAuditDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DokumentationsLink = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    BetroffeneNutzerZahl = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    Kundensegment = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SoftwareAssets", x => x.Id);
                    table.CheckConstraint("CK_SoftwareAsset_NutzerZahl_Positive", "[BetroffeneNutzerZahl] >= 0");
                });

            migrationBuilder.CreateTable(
                name: "AssetAbhaengigkeiten",
                columns: table => new
                {
                    QuellAssetId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ZielAssetId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Nutzungskontext = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    IstKritisch = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AssetAbhaengigkeiten", x => new { x.QuellAssetId, x.ZielAssetId });
                    table.CheckConstraint("CK_AssetAbhaengigkeit_NoSelfReference", "[QuellAssetId] <> [ZielAssetId]");
                    table.ForeignKey(
                        name: "FK_AssetAbhaengigkeiten_SoftwareAssets_QuellAssetId",
                        column: x => x.QuellAssetId,
                        principalTable: "SoftwareAssets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AssetAbhaengigkeiten_SoftwareAssets_ZielAssetId",
                        column: x => x.ZielAssetId,
                        principalTable: "SoftwareAssets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AssetAbhaengigkeiten_ZielAssetId",
                table: "AssetAbhaengigkeiten",
                column: "ZielAssetId");

            migrationBuilder.CreateIndex(
                name: "IDX_SoftwareAsset_Bezeichnung",
                table: "SoftwareAssets",
                column: "Bezeichnung",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AssetAbhaengigkeiten");

            migrationBuilder.DropTable(
                name: "SoftwareAssets");
        }
    }
}
