using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace DreiF.ImpactAnalyzer.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddSoftDeleteToAssets : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AssetAbhaengigkeiten",
                keyColumns: new[] { "QuellAssetId", "ZielAssetId" },
                keyValues: new object[] { new Guid("2bc4bcde-9ffa-4296-8113-69ef3191f905"), new Guid("892360d6-5daa-4485-b4a7-ec2ceeff473b") });

            migrationBuilder.DeleteData(
                table: "AssetAbhaengigkeiten",
                keyColumns: new[] { "QuellAssetId", "ZielAssetId" },
                keyValues: new object[] { new Guid("50784e25-b331-4f09-8b05-ff2a3933d1cc"), new Guid("a7889a25-dc61-401d-a932-14ca34f84a9f") });

            migrationBuilder.DeleteData(
                table: "AssetAbhaengigkeiten",
                keyColumns: new[] { "QuellAssetId", "ZielAssetId" },
                keyValues: new object[] { new Guid("5255ffb2-e42d-44c0-a185-198ba17010d8"), new Guid("97be0d0f-521b-4d69-b660-198494ec633d") });

            migrationBuilder.DeleteData(
                table: "AssetAbhaengigkeiten",
                keyColumns: new[] { "QuellAssetId", "ZielAssetId" },
                keyValues: new object[] { new Guid("5255ffb2-e42d-44c0-a185-198ba17010d8"), new Guid("fec9c6d1-75d2-40e6-a05c-db9bf6bad1cb") });

            migrationBuilder.DeleteData(
                table: "AssetAbhaengigkeiten",
                keyColumns: new[] { "QuellAssetId", "ZielAssetId" },
                keyValues: new object[] { new Guid("584adde5-79be-4791-b29d-741abfa67aa9"), new Guid("97be0d0f-521b-4d69-b660-198494ec633d") });

            migrationBuilder.DeleteData(
                table: "AssetAbhaengigkeiten",
                keyColumns: new[] { "QuellAssetId", "ZielAssetId" },
                keyValues: new object[] { new Guid("61235680-8314-4656-a31b-20429afc44e7"), new Guid("892360d6-5daa-4485-b4a7-ec2ceeff473b") });

            migrationBuilder.DeleteData(
                table: "AssetAbhaengigkeiten",
                keyColumns: new[] { "QuellAssetId", "ZielAssetId" },
                keyValues: new object[] { new Guid("97be0d0f-521b-4d69-b660-198494ec633d"), new Guid("3bc26b26-542b-495b-a9e3-e1813b43f337") });

            migrationBuilder.DeleteData(
                table: "AssetAbhaengigkeiten",
                keyColumns: new[] { "QuellAssetId", "ZielAssetId" },
                keyValues: new object[] { new Guid("97be0d0f-521b-4d69-b660-198494ec633d"), new Guid("43e54ca7-5f25-4a86-b0de-f7b83387f645") });

            migrationBuilder.DeleteData(
                table: "AssetAbhaengigkeiten",
                keyColumns: new[] { "QuellAssetId", "ZielAssetId" },
                keyValues: new object[] { new Guid("97be0d0f-521b-4d69-b660-198494ec633d"), new Guid("892360d6-5daa-4485-b4a7-ec2ceeff473b") });

            migrationBuilder.DeleteData(
                table: "AssetAbhaengigkeiten",
                keyColumns: new[] { "QuellAssetId", "ZielAssetId" },
                keyValues: new object[] { new Guid("9b2a88c4-9807-471c-9d21-0be497525caa"), new Guid("41745646-62f6-422b-a679-e3346c6f0458") });

            migrationBuilder.DeleteData(
                table: "AssetAbhaengigkeiten",
                keyColumns: new[] { "QuellAssetId", "ZielAssetId" },
                keyValues: new object[] { new Guid("9b2a88c4-9807-471c-9d21-0be497525caa"), new Guid("892360d6-5daa-4485-b4a7-ec2ceeff473b") });

            migrationBuilder.DeleteData(
                table: "AssetAbhaengigkeiten",
                keyColumns: new[] { "QuellAssetId", "ZielAssetId" },
                keyValues: new object[] { new Guid("9b2a88c4-9807-471c-9d21-0be497525caa"), new Guid("ad4b250d-121a-4d61-9c4d-fcc87ca56123") });

            migrationBuilder.DeleteData(
                table: "AssetAbhaengigkeiten",
                keyColumns: new[] { "QuellAssetId", "ZielAssetId" },
                keyValues: new object[] { new Guid("a7889a25-dc61-401d-a932-14ca34f84a9f"), new Guid("41745646-62f6-422b-a679-e3346c6f0458") });

            migrationBuilder.DeleteData(
                table: "AssetAbhaengigkeiten",
                keyColumns: new[] { "QuellAssetId", "ZielAssetId" },
                keyValues: new object[] { new Guid("a7889a25-dc61-401d-a932-14ca34f84a9f"), new Guid("97be0d0f-521b-4d69-b660-198494ec633d") });

            migrationBuilder.DeleteData(
                table: "SoftwareAssets",
                keyColumn: "Id",
                keyValue: new Guid("4a6170cb-6dc6-4ce6-a843-132af6e7eb87"));

            migrationBuilder.DeleteData(
                table: "SoftwareAssets",
                keyColumn: "Id",
                keyValue: new Guid("2bc4bcde-9ffa-4296-8113-69ef3191f905"));

            migrationBuilder.DeleteData(
                table: "SoftwareAssets",
                keyColumn: "Id",
                keyValue: new Guid("3bc26b26-542b-495b-a9e3-e1813b43f337"));

            migrationBuilder.DeleteData(
                table: "SoftwareAssets",
                keyColumn: "Id",
                keyValue: new Guid("41745646-62f6-422b-a679-e3346c6f0458"));

            migrationBuilder.DeleteData(
                table: "SoftwareAssets",
                keyColumn: "Id",
                keyValue: new Guid("43e54ca7-5f25-4a86-b0de-f7b83387f645"));

            migrationBuilder.DeleteData(
                table: "SoftwareAssets",
                keyColumn: "Id",
                keyValue: new Guid("50784e25-b331-4f09-8b05-ff2a3933d1cc"));

            migrationBuilder.DeleteData(
                table: "SoftwareAssets",
                keyColumn: "Id",
                keyValue: new Guid("5255ffb2-e42d-44c0-a185-198ba17010d8"));

            migrationBuilder.DeleteData(
                table: "SoftwareAssets",
                keyColumn: "Id",
                keyValue: new Guid("584adde5-79be-4791-b29d-741abfa67aa9"));

            migrationBuilder.DeleteData(
                table: "SoftwareAssets",
                keyColumn: "Id",
                keyValue: new Guid("61235680-8314-4656-a31b-20429afc44e7"));

            migrationBuilder.DeleteData(
                table: "SoftwareAssets",
                keyColumn: "Id",
                keyValue: new Guid("892360d6-5daa-4485-b4a7-ec2ceeff473b"));

            migrationBuilder.DeleteData(
                table: "SoftwareAssets",
                keyColumn: "Id",
                keyValue: new Guid("97be0d0f-521b-4d69-b660-198494ec633d"));

            migrationBuilder.DeleteData(
                table: "SoftwareAssets",
                keyColumn: "Id",
                keyValue: new Guid("9b2a88c4-9807-471c-9d21-0be497525caa"));

            migrationBuilder.DeleteData(
                table: "SoftwareAssets",
                keyColumn: "Id",
                keyValue: new Guid("a7889a25-dc61-401d-a932-14ca34f84a9f"));

            migrationBuilder.DeleteData(
                table: "SoftwareAssets",
                keyColumn: "Id",
                keyValue: new Guid("ad4b250d-121a-4d61-9c4d-fcc87ca56123"));

            migrationBuilder.DeleteData(
                table: "SoftwareAssets",
                keyColumn: "Id",
                keyValue: new Guid("fec9c6d1-75d2-40e6-a05c-db9bf6bad1cb"));

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedAt",
                table: "SoftwareAssets",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "SoftwareAssets",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedAt",
                table: "AssetAbhaengigkeiten",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "AssetAbhaengigkeiten",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.InsertData(
                table: "SoftwareAssets",
                columns: new[] { "Id", "Bezeichnung", "CreatedAt", "DeletedAt", "DokumentationsLink", "IsDeleted", "Kritikalitaet", "Kundensegment", "LastAuditDate", "ModifiedAt", "Status", "SystemGruppe", "TechnischerPfad", "Typ", "Verantwortlicher", "VerantwortlicherEmail" },
                values: new object[] { new Guid("1982a3ea-c0e3-4f9b-be31-d2189f50ee0a"), "ElasticSearch Index", new DateTime(2026, 5, 9, 13, 41, 56, 52, DateTimeKind.Utc).AddTicks(5670), null, "", false, 2, "Internal", null, null, 1, "Data", "elastic.dreif.local", 4, "DBA", "dba@dreif.de" });

            migrationBuilder.InsertData(
                table: "SoftwareAssets",
                columns: new[] { "Id", "BetroffeneNutzerZahl", "Bezeichnung", "CreatedAt", "DeletedAt", "DokumentationsLink", "IsDeleted", "Kritikalitaet", "Kundensegment", "LastAuditDate", "ModifiedAt", "Status", "SystemGruppe", "TechnischerPfad", "Typ", "Verantwortlicher", "VerantwortlicherEmail" },
                values: new object[] { new Guid("1dbda4c1-082f-44ab-a821-a83c76561280"), 25000, "Bürger-Antragsportal", new DateTime(2026, 5, 9, 13, 41, 56, 52, DateTimeKind.Utc).AddTicks(5670), null, "", false, 2, "Public", null, null, 1, "Frontend", "portal.dreif.de", 1, "Web-Team", "web@dreif.de" });

            migrationBuilder.InsertData(
                table: "SoftwareAssets",
                columns: new[] { "Id", "Bezeichnung", "CreatedAt", "DeletedAt", "DokumentationsLink", "IsDeleted", "Kritikalitaet", "Kundensegment", "LastAuditDate", "ModifiedAt", "Status", "SystemGruppe", "TechnischerPfad", "Typ", "Verantwortlicher", "VerantwortlicherEmail" },
                values: new object[,]
                {
                    { new Guid("2c57b878-f86a-4565-9109-0fb3c8b9340e"), "DreiF.Aktenzeichen.Parser.dll", new DateTime(2026, 5, 9, 13, 41, 56, 52, DateTimeKind.Utc).AddTicks(5670), null, "", false, 2, "Dev", null, null, 1, "Shared", "nuget/Aktenzeichen", 3, "Core-Team", "core@dreif.de" },
                    { new Guid("45aa010e-9097-4623-85ca-fbfcd1f87aee"), "Audit-Log Exporter", new DateTime(2026, 5, 9, 13, 41, 56, 52, DateTimeKind.Utc).AddTicks(5670), null, "", false, 1, "Audit", null, null, 1, "Security", "ps/audit.ps1", 5, "IT-Sec", "sec@dreif.de" },
                    { new Guid("504f700f-428a-4246-8673-c4a10d272bfd"), "Langzeitarchiv (TR-03125)", new DateTime(2026, 5, 9, 13, 41, 56, 52, DateTimeKind.Utc).AddTicks(5670), null, "", false, 3, "Compliance", null, null, 1, "Data", "archiv.dreif.local", 4, "Compliance", "comp@dreif.de" },
                    { new Guid("5665534b-3c18-4207-9668-0e419230aa69"), "Akten-Status Sync Job", new DateTime(2026, 5, 9, 13, 41, 56, 52, DateTimeKind.Utc).AddTicks(5670), null, "", false, 2, "Internal", null, null, 1, "Automation", "cron/status", 6, "Core-Team", "core@dreif.de" }
                });

            migrationBuilder.InsertData(
                table: "SoftwareAssets",
                columns: new[] { "Id", "BetroffeneNutzerZahl", "Bezeichnung", "CreatedAt", "DeletedAt", "DokumentationsLink", "IsDeleted", "Kritikalitaet", "Kundensegment", "LastAuditDate", "ModifiedAt", "Status", "SystemGruppe", "TechnischerPfad", "Typ", "Verantwortlicher", "VerantwortlicherEmail" },
                values: new object[,]
                {
                    { new Guid("61c0b4a6-a679-48ef-a79e-22a8787aa73f"), 800, "Behörden AD Service", new DateTime(2026, 5, 9, 13, 41, 56, 52, DateTimeKind.Utc).AddTicks(5670), null, "", false, 3, "Internal", null, null, 1, "Identity", "auth.dreif.local", 7, "IT-Sec", "sec@dreif.de" },
                    { new Guid("85788665-a78c-4bd5-830d-7b90f8dd0afe"), 8000, "Digitale Signatur Service", new DateTime(2026, 5, 9, 13, 41, 56, 52, DateTimeKind.Utc).AddTicks(5670), null, "", false, 3, "Security", null, null, 1, "Security", "/api/sign", 2, "IT-Sec", "sec@dreif.de" }
                });

            migrationBuilder.InsertData(
                table: "SoftwareAssets",
                columns: new[] { "Id", "Bezeichnung", "CreatedAt", "DeletedAt", "DokumentationsLink", "IsDeleted", "Kritikalitaet", "Kundensegment", "LastAuditDate", "ModifiedAt", "Status", "SystemGruppe", "TechnischerPfad", "Typ", "Verantwortlicher", "VerantwortlicherEmail" },
                values: new object[] { new Guid("8eb53ceb-0085-498b-8d90-52b7a34a76ea"), "Dokumenten-OCR-Worker", new DateTime(2026, 5, 9, 13, 41, 56, 52, DateTimeKind.Utc).AddTicks(5670), null, "", false, 2, "Internal", null, null, 1, "Processing", "worker/ocr", 6, "AI-Team", "ai@dreif.de" });

            migrationBuilder.InsertData(
                table: "SoftwareAssets",
                columns: new[] { "Id", "BetroffeneNutzerZahl", "Bezeichnung", "CreatedAt", "DeletedAt", "DokumentationsLink", "IsDeleted", "Kritikalitaet", "Kundensegment", "LastAuditDate", "ModifiedAt", "Status", "SystemGruppe", "TechnischerPfad", "Typ", "Verantwortlicher", "VerantwortlicherEmail" },
                values: new object[,]
                {
                    { new Guid("95d98db2-95fb-42bf-b7e2-1acc961886a4"), 500, "Technik-Institut B2B Gateway", new DateTime(2026, 5, 9, 13, 41, 56, 52, DateTimeKind.Utc).AddTicks(5670), null, "", false, 3, "B2B", null, null, 1, "Integration", "/api/institut", 2, "Integration-Team", "int@dreif.de" },
                    { new Guid("9a32ae6b-e910-4a08-b52c-d9d205558fa7"), 10000, "E-Akte Core REST-API", new DateTime(2026, 5, 9, 13, 41, 56, 52, DateTimeKind.Utc).AddTicks(5670), null, "", false, 3, "Core", null, null, 1, "Business Logic", "/api/v2/akten", 2, "Core-Team", "core@dreif.de" }
                });

            migrationBuilder.InsertData(
                table: "SoftwareAssets",
                columns: new[] { "Id", "Bezeichnung", "CreatedAt", "DeletedAt", "DokumentationsLink", "IsDeleted", "Kritikalitaet", "Kundensegment", "LastAuditDate", "ModifiedAt", "Status", "SystemGruppe", "TechnischerPfad", "Typ", "Verantwortlicher", "VerantwortlicherEmail" },
                values: new object[] { new Guid("a5cb63b1-8c15-496c-bbd1-2e4f01fb7848"), "Langzeit-Archivierung Job", new DateTime(2026, 5, 9, 13, 41, 56, 52, DateTimeKind.Utc).AddTicks(5670), null, "", false, 3, "Compliance", null, null, 1, "Automation", "cron/archiv", 6, "Compliance", "comp@dreif.de" });

            migrationBuilder.InsertData(
                table: "SoftwareAssets",
                columns: new[] { "Id", "BetroffeneNutzerZahl", "Bezeichnung", "CreatedAt", "DeletedAt", "DokumentationsLink", "IsDeleted", "Kritikalitaet", "Kundensegment", "LastAuditDate", "ModifiedAt", "Status", "SystemGruppe", "TechnischerPfad", "Typ", "Verantwortlicher", "VerantwortlicherEmail" },
                values: new object[,]
                {
                    { new Guid("b2922852-4d8e-4c9e-8c9f-d1e24888e2f2"), 800, "Sachbearbeiter-Client", new DateTime(2026, 5, 9, 13, 41, 56, 52, DateTimeKind.Utc).AddTicks(5670), null, "", false, 3, "Gov-Staff", null, null, 1, "Frontend", "client.dreif.de", 1, "Web-Team", "web@dreif.de" },
                    { new Guid("bac3285b-8b3d-4469-9ffa-029f4f2cdb85"), 500, "Instituts-Extranet", new DateTime(2026, 5, 9, 13, 41, 56, 52, DateTimeKind.Utc).AddTicks(5670), null, "", false, 3, "B2B", null, null, 1, "Frontend", "extranet.dreif.de", 1, "Web-Team", "web@dreif.de" },
                    { new Guid("e3e232c2-be84-4de4-80d3-d148e4d00a04"), 25000, "E-Akte Hauptdatenbank", new DateTime(2026, 5, 9, 13, 41, 56, 52, DateTimeKind.Utc).AddTicks(5670), null, "", false, 3, "Core", null, null, 1, "Data", "db-eakte.dreif.local", 4, "DBA", "dba@dreif.de" }
                });

            migrationBuilder.InsertData(
                table: "AssetAbhaengigkeiten",
                columns: new[] { "QuellAssetId", "ZielAssetId", "CreatedAt", "DeletedAt", "IsDeleted", "IstKritisch", "ModifiedAt", "Nutzungskontext" },
                values: new object[] { new Guid("1dbda4c1-082f-44ab-a821-a83c76561280"), new Guid("9a32ae6b-e910-4a08-b52c-d9d205558fa7"), new DateTime(2026, 5, 9, 13, 41, 56, 52, DateTimeKind.Utc).AddTicks(5670), null, false, true, null, "Người dân/doanh nghiệp nộp hồ sơ mới" });

            migrationBuilder.InsertData(
                table: "AssetAbhaengigkeiten",
                columns: new[] { "QuellAssetId", "ZielAssetId", "CreatedAt", "DeletedAt", "IsDeleted", "ModifiedAt", "Nutzungskontext" },
                values: new object[,]
                {
                    { new Guid("45aa010e-9097-4623-85ca-fbfcd1f87aee"), new Guid("e3e232c2-be84-4de4-80d3-d148e4d00a04"), new DateTime(2026, 5, 9, 13, 41, 56, 52, DateTimeKind.Utc).AddTicks(5670), null, false, null, "Trích xuất nhật ký truy cập hồ sơ mật" },
                    { new Guid("8eb53ceb-0085-498b-8d90-52b7a34a76ea"), new Guid("e3e232c2-be84-4de4-80d3-d148e4d00a04"), new DateTime(2026, 5, 9, 13, 41, 56, 52, DateTimeKind.Utc).AddTicks(5670), null, false, null, "Lấy file PDF quét chữ và lưu text lại vào DB" }
                });

            migrationBuilder.InsertData(
                table: "AssetAbhaengigkeiten",
                columns: new[] { "QuellAssetId", "ZielAssetId", "CreatedAt", "DeletedAt", "IsDeleted", "IstKritisch", "ModifiedAt", "Nutzungskontext" },
                values: new object[,]
                {
                    { new Guid("95d98db2-95fb-42bf-b7e2-1acc961886a4"), new Guid("85788665-a78c-4bd5-830d-7b90f8dd0afe"), new DateTime(2026, 5, 9, 13, 41, 56, 52, DateTimeKind.Utc).AddTicks(5670), null, false, true, null, "Ký số biên bản cấp phép kỹ thuật" },
                    { new Guid("95d98db2-95fb-42bf-b7e2-1acc961886a4"), new Guid("9a32ae6b-e910-4a08-b52c-d9d205558fa7"), new DateTime(2026, 5, 9, 13, 41, 56, 52, DateTimeKind.Utc).AddTicks(5670), null, false, true, null, "Chuyển tiếp yêu cầu từ Viện kỹ thuật vào Core" }
                });

            migrationBuilder.InsertData(
                table: "AssetAbhaengigkeiten",
                columns: new[] { "QuellAssetId", "ZielAssetId", "CreatedAt", "DeletedAt", "IsDeleted", "ModifiedAt", "Nutzungskontext" },
                values: new object[] { new Guid("9a32ae6b-e910-4a08-b52c-d9d205558fa7"), new Guid("1982a3ea-c0e3-4f9b-be31-d2189f50ee0a"), new DateTime(2026, 5, 9, 13, 41, 56, 52, DateTimeKind.Utc).AddTicks(5670), null, false, null, "Tìm kiếm hồ sơ nhanh qua Elastic" });

            migrationBuilder.InsertData(
                table: "AssetAbhaengigkeiten",
                columns: new[] { "QuellAssetId", "ZielAssetId", "CreatedAt", "DeletedAt", "IsDeleted", "IstKritisch", "ModifiedAt", "Nutzungskontext" },
                values: new object[,]
                {
                    { new Guid("9a32ae6b-e910-4a08-b52c-d9d205558fa7"), new Guid("2c57b878-f86a-4565-9109-0fb3c8b9340e"), new DateTime(2026, 5, 9, 13, 41, 56, 52, DateTimeKind.Utc).AddTicks(5670), null, false, true, null, "Validate định dạng Aktenzeichen" },
                    { new Guid("9a32ae6b-e910-4a08-b52c-d9d205558fa7"), new Guid("e3e232c2-be84-4de4-80d3-d148e4d00a04"), new DateTime(2026, 5, 9, 13, 41, 56, 52, DateTimeKind.Utc).AddTicks(5670), null, false, true, null, "Đọc/Ghi dữ liệu hồ sơ chính" },
                    { new Guid("a5cb63b1-8c15-496c-bbd1-2e4f01fb7848"), new Guid("504f700f-428a-4246-8673-c4a10d272bfd"), new DateTime(2026, 5, 9, 13, 41, 56, 52, DateTimeKind.Utc).AddTicks(5670), null, false, true, null, "Lưu hồ sơ vào kho lưu trữ lạnh 10 năm" },
                    { new Guid("a5cb63b1-8c15-496c-bbd1-2e4f01fb7848"), new Guid("85788665-a78c-4bd5-830d-7b90f8dd0afe"), new DateTime(2026, 5, 9, 13, 41, 56, 52, DateTimeKind.Utc).AddTicks(5670), null, false, true, null, "Đóng dấu thời gian (Time-stamp) trước khi lưu trữ" },
                    { new Guid("a5cb63b1-8c15-496c-bbd1-2e4f01fb7848"), new Guid("e3e232c2-be84-4de4-80d3-d148e4d00a04"), new DateTime(2026, 5, 9, 13, 41, 56, 52, DateTimeKind.Utc).AddTicks(5670), null, false, true, null, "Đọc các hồ sơ đã đóng (geschlossen)" },
                    { new Guid("b2922852-4d8e-4c9e-8c9f-d1e24888e2f2"), new Guid("61c0b4a6-a679-48ef-a79e-22a8787aa73f"), new DateTime(2026, 5, 9, 13, 41, 56, 52, DateTimeKind.Utc).AddTicks(5670), null, false, true, null, "Xác thực SSO của cơ quan" },
                    { new Guid("b2922852-4d8e-4c9e-8c9f-d1e24888e2f2"), new Guid("9a32ae6b-e910-4a08-b52c-d9d205558fa7"), new DateTime(2026, 5, 9, 13, 41, 56, 52, DateTimeKind.Utc).AddTicks(5670), null, false, true, null, "Chuyên viên tra cứu và duyệt hồ sơ" },
                    { new Guid("bac3285b-8b3d-4469-9ffa-029f4f2cdb85"), new Guid("95d98db2-95fb-42bf-b7e2-1acc961886a4"), new DateTime(2026, 5, 9, 13, 41, 56, 52, DateTimeKind.Utc).AddTicks(5670), null, false, true, null, "Cán bộ Viện tải hồ sơ kỹ thuật về xem" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AssetAbhaengigkeiten",
                keyColumns: new[] { "QuellAssetId", "ZielAssetId" },
                keyValues: new object[] { new Guid("1dbda4c1-082f-44ab-a821-a83c76561280"), new Guid("9a32ae6b-e910-4a08-b52c-d9d205558fa7") });

            migrationBuilder.DeleteData(
                table: "AssetAbhaengigkeiten",
                keyColumns: new[] { "QuellAssetId", "ZielAssetId" },
                keyValues: new object[] { new Guid("45aa010e-9097-4623-85ca-fbfcd1f87aee"), new Guid("e3e232c2-be84-4de4-80d3-d148e4d00a04") });

            migrationBuilder.DeleteData(
                table: "AssetAbhaengigkeiten",
                keyColumns: new[] { "QuellAssetId", "ZielAssetId" },
                keyValues: new object[] { new Guid("8eb53ceb-0085-498b-8d90-52b7a34a76ea"), new Guid("e3e232c2-be84-4de4-80d3-d148e4d00a04") });

            migrationBuilder.DeleteData(
                table: "AssetAbhaengigkeiten",
                keyColumns: new[] { "QuellAssetId", "ZielAssetId" },
                keyValues: new object[] { new Guid("95d98db2-95fb-42bf-b7e2-1acc961886a4"), new Guid("85788665-a78c-4bd5-830d-7b90f8dd0afe") });

            migrationBuilder.DeleteData(
                table: "AssetAbhaengigkeiten",
                keyColumns: new[] { "QuellAssetId", "ZielAssetId" },
                keyValues: new object[] { new Guid("95d98db2-95fb-42bf-b7e2-1acc961886a4"), new Guid("9a32ae6b-e910-4a08-b52c-d9d205558fa7") });

            migrationBuilder.DeleteData(
                table: "AssetAbhaengigkeiten",
                keyColumns: new[] { "QuellAssetId", "ZielAssetId" },
                keyValues: new object[] { new Guid("9a32ae6b-e910-4a08-b52c-d9d205558fa7"), new Guid("1982a3ea-c0e3-4f9b-be31-d2189f50ee0a") });

            migrationBuilder.DeleteData(
                table: "AssetAbhaengigkeiten",
                keyColumns: new[] { "QuellAssetId", "ZielAssetId" },
                keyValues: new object[] { new Guid("9a32ae6b-e910-4a08-b52c-d9d205558fa7"), new Guid("2c57b878-f86a-4565-9109-0fb3c8b9340e") });

            migrationBuilder.DeleteData(
                table: "AssetAbhaengigkeiten",
                keyColumns: new[] { "QuellAssetId", "ZielAssetId" },
                keyValues: new object[] { new Guid("9a32ae6b-e910-4a08-b52c-d9d205558fa7"), new Guid("e3e232c2-be84-4de4-80d3-d148e4d00a04") });

            migrationBuilder.DeleteData(
                table: "AssetAbhaengigkeiten",
                keyColumns: new[] { "QuellAssetId", "ZielAssetId" },
                keyValues: new object[] { new Guid("a5cb63b1-8c15-496c-bbd1-2e4f01fb7848"), new Guid("504f700f-428a-4246-8673-c4a10d272bfd") });

            migrationBuilder.DeleteData(
                table: "AssetAbhaengigkeiten",
                keyColumns: new[] { "QuellAssetId", "ZielAssetId" },
                keyValues: new object[] { new Guid("a5cb63b1-8c15-496c-bbd1-2e4f01fb7848"), new Guid("85788665-a78c-4bd5-830d-7b90f8dd0afe") });

            migrationBuilder.DeleteData(
                table: "AssetAbhaengigkeiten",
                keyColumns: new[] { "QuellAssetId", "ZielAssetId" },
                keyValues: new object[] { new Guid("a5cb63b1-8c15-496c-bbd1-2e4f01fb7848"), new Guid("e3e232c2-be84-4de4-80d3-d148e4d00a04") });

            migrationBuilder.DeleteData(
                table: "AssetAbhaengigkeiten",
                keyColumns: new[] { "QuellAssetId", "ZielAssetId" },
                keyValues: new object[] { new Guid("b2922852-4d8e-4c9e-8c9f-d1e24888e2f2"), new Guid("61c0b4a6-a679-48ef-a79e-22a8787aa73f") });

            migrationBuilder.DeleteData(
                table: "AssetAbhaengigkeiten",
                keyColumns: new[] { "QuellAssetId", "ZielAssetId" },
                keyValues: new object[] { new Guid("b2922852-4d8e-4c9e-8c9f-d1e24888e2f2"), new Guid("9a32ae6b-e910-4a08-b52c-d9d205558fa7") });

            migrationBuilder.DeleteData(
                table: "AssetAbhaengigkeiten",
                keyColumns: new[] { "QuellAssetId", "ZielAssetId" },
                keyValues: new object[] { new Guid("bac3285b-8b3d-4469-9ffa-029f4f2cdb85"), new Guid("95d98db2-95fb-42bf-b7e2-1acc961886a4") });

            migrationBuilder.DeleteData(
                table: "SoftwareAssets",
                keyColumn: "Id",
                keyValue: new Guid("5665534b-3c18-4207-9668-0e419230aa69"));

            migrationBuilder.DeleteData(
                table: "SoftwareAssets",
                keyColumn: "Id",
                keyValue: new Guid("1982a3ea-c0e3-4f9b-be31-d2189f50ee0a"));

            migrationBuilder.DeleteData(
                table: "SoftwareAssets",
                keyColumn: "Id",
                keyValue: new Guid("1dbda4c1-082f-44ab-a821-a83c76561280"));

            migrationBuilder.DeleteData(
                table: "SoftwareAssets",
                keyColumn: "Id",
                keyValue: new Guid("2c57b878-f86a-4565-9109-0fb3c8b9340e"));

            migrationBuilder.DeleteData(
                table: "SoftwareAssets",
                keyColumn: "Id",
                keyValue: new Guid("45aa010e-9097-4623-85ca-fbfcd1f87aee"));

            migrationBuilder.DeleteData(
                table: "SoftwareAssets",
                keyColumn: "Id",
                keyValue: new Guid("504f700f-428a-4246-8673-c4a10d272bfd"));

            migrationBuilder.DeleteData(
                table: "SoftwareAssets",
                keyColumn: "Id",
                keyValue: new Guid("61c0b4a6-a679-48ef-a79e-22a8787aa73f"));

            migrationBuilder.DeleteData(
                table: "SoftwareAssets",
                keyColumn: "Id",
                keyValue: new Guid("85788665-a78c-4bd5-830d-7b90f8dd0afe"));

            migrationBuilder.DeleteData(
                table: "SoftwareAssets",
                keyColumn: "Id",
                keyValue: new Guid("8eb53ceb-0085-498b-8d90-52b7a34a76ea"));

            migrationBuilder.DeleteData(
                table: "SoftwareAssets",
                keyColumn: "Id",
                keyValue: new Guid("95d98db2-95fb-42bf-b7e2-1acc961886a4"));

            migrationBuilder.DeleteData(
                table: "SoftwareAssets",
                keyColumn: "Id",
                keyValue: new Guid("9a32ae6b-e910-4a08-b52c-d9d205558fa7"));

            migrationBuilder.DeleteData(
                table: "SoftwareAssets",
                keyColumn: "Id",
                keyValue: new Guid("a5cb63b1-8c15-496c-bbd1-2e4f01fb7848"));

            migrationBuilder.DeleteData(
                table: "SoftwareAssets",
                keyColumn: "Id",
                keyValue: new Guid("b2922852-4d8e-4c9e-8c9f-d1e24888e2f2"));

            migrationBuilder.DeleteData(
                table: "SoftwareAssets",
                keyColumn: "Id",
                keyValue: new Guid("bac3285b-8b3d-4469-9ffa-029f4f2cdb85"));

            migrationBuilder.DeleteData(
                table: "SoftwareAssets",
                keyColumn: "Id",
                keyValue: new Guid("e3e232c2-be84-4de4-80d3-d148e4d00a04"));

            migrationBuilder.DropColumn(
                name: "DeletedAt",
                table: "SoftwareAssets");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "SoftwareAssets");

            migrationBuilder.DropColumn(
                name: "DeletedAt",
                table: "AssetAbhaengigkeiten");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "AssetAbhaengigkeiten");

            migrationBuilder.InsertData(
                table: "SoftwareAssets",
                columns: new[] { "Id", "Bezeichnung", "CreatedAt", "DokumentationsLink", "Kritikalitaet", "Kundensegment", "LastAuditDate", "ModifiedAt", "Status", "SystemGruppe", "TechnischerPfad", "Typ", "Verantwortlicher", "VerantwortlicherEmail" },
                values: new object[,]
                {
                    { new Guid("2bc4bcde-9ffa-4296-8113-69ef3191f905"), "Audit-Log Exporter", new DateTime(2026, 5, 6, 14, 45, 51, 700, DateTimeKind.Utc).AddTicks(3590), "", 1, "Audit", null, null, 1, "Security", "ps/audit.ps1", 5, "IT-Sec", "sec@dreif.de" },
                    { new Guid("3bc26b26-542b-495b-a9e3-e1813b43f337"), "ElasticSearch Index", new DateTime(2026, 5, 6, 14, 45, 51, 700, DateTimeKind.Utc).AddTicks(3590), "", 2, "Internal", null, null, 1, "Data", "elastic.dreif.local", 4, "DBA", "dba@dreif.de" }
                });

            migrationBuilder.InsertData(
                table: "SoftwareAssets",
                columns: new[] { "Id", "BetroffeneNutzerZahl", "Bezeichnung", "CreatedAt", "DokumentationsLink", "Kritikalitaet", "Kundensegment", "LastAuditDate", "ModifiedAt", "Status", "SystemGruppe", "TechnischerPfad", "Typ", "Verantwortlicher", "VerantwortlicherEmail" },
                values: new object[] { new Guid("41745646-62f6-422b-a679-e3346c6f0458"), 8000, "Digitale Signatur Service", new DateTime(2026, 5, 6, 14, 45, 51, 700, DateTimeKind.Utc).AddTicks(3590), "", 3, "Security", null, null, 1, "Security", "/api/sign", 2, "IT-Sec", "sec@dreif.de" });

            migrationBuilder.InsertData(
                table: "SoftwareAssets",
                columns: new[] { "Id", "Bezeichnung", "CreatedAt", "DokumentationsLink", "Kritikalitaet", "Kundensegment", "LastAuditDate", "ModifiedAt", "Status", "SystemGruppe", "TechnischerPfad", "Typ", "Verantwortlicher", "VerantwortlicherEmail" },
                values: new object[,]
                {
                    { new Guid("43e54ca7-5f25-4a86-b0de-f7b83387f645"), "DreiF.Aktenzeichen.Parser.dll", new DateTime(2026, 5, 6, 14, 45, 51, 700, DateTimeKind.Utc).AddTicks(3590), "", 2, "Dev", null, null, 1, "Shared", "nuget/Aktenzeichen", 3, "Core-Team", "core@dreif.de" },
                    { new Guid("4a6170cb-6dc6-4ce6-a843-132af6e7eb87"), "Akten-Status Sync Job", new DateTime(2026, 5, 6, 14, 45, 51, 700, DateTimeKind.Utc).AddTicks(3590), "", 2, "Internal", null, null, 1, "Automation", "cron/status", 6, "Core-Team", "core@dreif.de" }
                });

            migrationBuilder.InsertData(
                table: "SoftwareAssets",
                columns: new[] { "Id", "BetroffeneNutzerZahl", "Bezeichnung", "CreatedAt", "DokumentationsLink", "Kritikalitaet", "Kundensegment", "LastAuditDate", "ModifiedAt", "Status", "SystemGruppe", "TechnischerPfad", "Typ", "Verantwortlicher", "VerantwortlicherEmail" },
                values: new object[,]
                {
                    { new Guid("50784e25-b331-4f09-8b05-ff2a3933d1cc"), 500, "Instituts-Extranet", new DateTime(2026, 5, 6, 14, 45, 51, 700, DateTimeKind.Utc).AddTicks(3590), "", 3, "B2B", null, null, 1, "Frontend", "extranet.dreif.de", 1, "Web-Team", "web@dreif.de" },
                    { new Guid("5255ffb2-e42d-44c0-a185-198ba17010d8"), 800, "Sachbearbeiter-Client", new DateTime(2026, 5, 6, 14, 45, 51, 700, DateTimeKind.Utc).AddTicks(3590), "", 3, "Gov-Staff", null, null, 1, "Frontend", "client.dreif.de", 1, "Web-Team", "web@dreif.de" },
                    { new Guid("584adde5-79be-4791-b29d-741abfa67aa9"), 25000, "Bürger-Antragsportal", new DateTime(2026, 5, 6, 14, 45, 51, 700, DateTimeKind.Utc).AddTicks(3590), "", 2, "Public", null, null, 1, "Frontend", "portal.dreif.de", 1, "Web-Team", "web@dreif.de" }
                });

            migrationBuilder.InsertData(
                table: "SoftwareAssets",
                columns: new[] { "Id", "Bezeichnung", "CreatedAt", "DokumentationsLink", "Kritikalitaet", "Kundensegment", "LastAuditDate", "ModifiedAt", "Status", "SystemGruppe", "TechnischerPfad", "Typ", "Verantwortlicher", "VerantwortlicherEmail" },
                values: new object[] { new Guid("61235680-8314-4656-a31b-20429afc44e7"), "Dokumenten-OCR-Worker", new DateTime(2026, 5, 6, 14, 45, 51, 700, DateTimeKind.Utc).AddTicks(3590), "", 2, "Internal", null, null, 1, "Processing", "worker/ocr", 6, "AI-Team", "ai@dreif.de" });

            migrationBuilder.InsertData(
                table: "SoftwareAssets",
                columns: new[] { "Id", "BetroffeneNutzerZahl", "Bezeichnung", "CreatedAt", "DokumentationsLink", "Kritikalitaet", "Kundensegment", "LastAuditDate", "ModifiedAt", "Status", "SystemGruppe", "TechnischerPfad", "Typ", "Verantwortlicher", "VerantwortlicherEmail" },
                values: new object[,]
                {
                    { new Guid("892360d6-5daa-4485-b4a7-ec2ceeff473b"), 25000, "E-Akte Hauptdatenbank", new DateTime(2026, 5, 6, 14, 45, 51, 700, DateTimeKind.Utc).AddTicks(3590), "", 3, "Core", null, null, 1, "Data", "db-eakte.dreif.local", 4, "DBA", "dba@dreif.de" },
                    { new Guid("97be0d0f-521b-4d69-b660-198494ec633d"), 10000, "E-Akte Core REST-API", new DateTime(2026, 5, 6, 14, 45, 51, 700, DateTimeKind.Utc).AddTicks(3590), "", 3, "Core", null, null, 1, "Business Logic", "/api/v2/akten", 2, "Core-Team", "core@dreif.de" }
                });

            migrationBuilder.InsertData(
                table: "SoftwareAssets",
                columns: new[] { "Id", "Bezeichnung", "CreatedAt", "DokumentationsLink", "Kritikalitaet", "Kundensegment", "LastAuditDate", "ModifiedAt", "Status", "SystemGruppe", "TechnischerPfad", "Typ", "Verantwortlicher", "VerantwortlicherEmail" },
                values: new object[] { new Guid("9b2a88c4-9807-471c-9d21-0be497525caa"), "Langzeit-Archivierung Job", new DateTime(2026, 5, 6, 14, 45, 51, 700, DateTimeKind.Utc).AddTicks(3590), "", 3, "Compliance", null, null, 1, "Automation", "cron/archiv", 6, "Compliance", "comp@dreif.de" });

            migrationBuilder.InsertData(
                table: "SoftwareAssets",
                columns: new[] { "Id", "BetroffeneNutzerZahl", "Bezeichnung", "CreatedAt", "DokumentationsLink", "Kritikalitaet", "Kundensegment", "LastAuditDate", "ModifiedAt", "Status", "SystemGruppe", "TechnischerPfad", "Typ", "Verantwortlicher", "VerantwortlicherEmail" },
                values: new object[] { new Guid("a7889a25-dc61-401d-a932-14ca34f84a9f"), 500, "Technik-Institut B2B Gateway", new DateTime(2026, 5, 6, 14, 45, 51, 700, DateTimeKind.Utc).AddTicks(3590), "", 3, "B2B", null, null, 1, "Integration", "/api/institut", 2, "Integration-Team", "int@dreif.de" });

            migrationBuilder.InsertData(
                table: "SoftwareAssets",
                columns: new[] { "Id", "Bezeichnung", "CreatedAt", "DokumentationsLink", "Kritikalitaet", "Kundensegment", "LastAuditDate", "ModifiedAt", "Status", "SystemGruppe", "TechnischerPfad", "Typ", "Verantwortlicher", "VerantwortlicherEmail" },
                values: new object[] { new Guid("ad4b250d-121a-4d61-9c4d-fcc87ca56123"), "Langzeitarchiv (TR-03125)", new DateTime(2026, 5, 6, 14, 45, 51, 700, DateTimeKind.Utc).AddTicks(3590), "", 3, "Compliance", null, null, 1, "Data", "archiv.dreif.local", 4, "Compliance", "comp@dreif.de" });

            migrationBuilder.InsertData(
                table: "SoftwareAssets",
                columns: new[] { "Id", "BetroffeneNutzerZahl", "Bezeichnung", "CreatedAt", "DokumentationsLink", "Kritikalitaet", "Kundensegment", "LastAuditDate", "ModifiedAt", "Status", "SystemGruppe", "TechnischerPfad", "Typ", "Verantwortlicher", "VerantwortlicherEmail" },
                values: new object[] { new Guid("fec9c6d1-75d2-40e6-a05c-db9bf6bad1cb"), 800, "Behörden AD Service", new DateTime(2026, 5, 6, 14, 45, 51, 700, DateTimeKind.Utc).AddTicks(3590), "", 3, "Internal", null, null, 1, "Identity", "auth.dreif.local", 7, "IT-Sec", "sec@dreif.de" });

            migrationBuilder.InsertData(
                table: "AssetAbhaengigkeiten",
                columns: new[] { "QuellAssetId", "ZielAssetId", "CreatedAt", "ModifiedAt", "Nutzungskontext" },
                values: new object[] { new Guid("2bc4bcde-9ffa-4296-8113-69ef3191f905"), new Guid("892360d6-5daa-4485-b4a7-ec2ceeff473b"), new DateTime(2026, 5, 6, 14, 45, 51, 700, DateTimeKind.Utc).AddTicks(3590), null, "Trích xuất nhật ký truy cập hồ sơ mật" });

            migrationBuilder.InsertData(
                table: "AssetAbhaengigkeiten",
                columns: new[] { "QuellAssetId", "ZielAssetId", "CreatedAt", "IstKritisch", "ModifiedAt", "Nutzungskontext" },
                values: new object[,]
                {
                    { new Guid("50784e25-b331-4f09-8b05-ff2a3933d1cc"), new Guid("a7889a25-dc61-401d-a932-14ca34f84a9f"), new DateTime(2026, 5, 6, 14, 45, 51, 700, DateTimeKind.Utc).AddTicks(3590), true, null, "Cán bộ Viện tải hồ sơ kỹ thuật về xem" },
                    { new Guid("5255ffb2-e42d-44c0-a185-198ba17010d8"), new Guid("97be0d0f-521b-4d69-b660-198494ec633d"), new DateTime(2026, 5, 6, 14, 45, 51, 700, DateTimeKind.Utc).AddTicks(3590), true, null, "Chuyên viên tra cứu và duyệt hồ sơ" },
                    { new Guid("5255ffb2-e42d-44c0-a185-198ba17010d8"), new Guid("fec9c6d1-75d2-40e6-a05c-db9bf6bad1cb"), new DateTime(2026, 5, 6, 14, 45, 51, 700, DateTimeKind.Utc).AddTicks(3590), true, null, "Xác thực SSO của cơ quan" },
                    { new Guid("584adde5-79be-4791-b29d-741abfa67aa9"), new Guid("97be0d0f-521b-4d69-b660-198494ec633d"), new DateTime(2026, 5, 6, 14, 45, 51, 700, DateTimeKind.Utc).AddTicks(3590), true, null, "Người dân/doanh nghiệp nộp hồ sơ mới" }
                });

            migrationBuilder.InsertData(
                table: "AssetAbhaengigkeiten",
                columns: new[] { "QuellAssetId", "ZielAssetId", "CreatedAt", "ModifiedAt", "Nutzungskontext" },
                values: new object[,]
                {
                    { new Guid("61235680-8314-4656-a31b-20429afc44e7"), new Guid("892360d6-5daa-4485-b4a7-ec2ceeff473b"), new DateTime(2026, 5, 6, 14, 45, 51, 700, DateTimeKind.Utc).AddTicks(3590), null, "Lấy file PDF quét chữ và lưu text lại vào DB" },
                    { new Guid("97be0d0f-521b-4d69-b660-198494ec633d"), new Guid("3bc26b26-542b-495b-a9e3-e1813b43f337"), new DateTime(2026, 5, 6, 14, 45, 51, 700, DateTimeKind.Utc).AddTicks(3590), null, "Tìm kiếm hồ sơ nhanh qua Elastic" }
                });

            migrationBuilder.InsertData(
                table: "AssetAbhaengigkeiten",
                columns: new[] { "QuellAssetId", "ZielAssetId", "CreatedAt", "IstKritisch", "ModifiedAt", "Nutzungskontext" },
                values: new object[,]
                {
                    { new Guid("97be0d0f-521b-4d69-b660-198494ec633d"), new Guid("43e54ca7-5f25-4a86-b0de-f7b83387f645"), new DateTime(2026, 5, 6, 14, 45, 51, 700, DateTimeKind.Utc).AddTicks(3590), true, null, "Validate định dạng Aktenzeichen" },
                    { new Guid("97be0d0f-521b-4d69-b660-198494ec633d"), new Guid("892360d6-5daa-4485-b4a7-ec2ceeff473b"), new DateTime(2026, 5, 6, 14, 45, 51, 700, DateTimeKind.Utc).AddTicks(3590), true, null, "Đọc/Ghi dữ liệu hồ sơ chính" },
                    { new Guid("9b2a88c4-9807-471c-9d21-0be497525caa"), new Guid("41745646-62f6-422b-a679-e3346c6f0458"), new DateTime(2026, 5, 6, 14, 45, 51, 700, DateTimeKind.Utc).AddTicks(3590), true, null, "Đóng dấu thời gian (Time-stamp) trước khi lưu trữ" },
                    { new Guid("9b2a88c4-9807-471c-9d21-0be497525caa"), new Guid("892360d6-5daa-4485-b4a7-ec2ceeff473b"), new DateTime(2026, 5, 6, 14, 45, 51, 700, DateTimeKind.Utc).AddTicks(3590), true, null, "Đọc các hồ sơ đã đóng (geschlossen)" },
                    { new Guid("9b2a88c4-9807-471c-9d21-0be497525caa"), new Guid("ad4b250d-121a-4d61-9c4d-fcc87ca56123"), new DateTime(2026, 5, 6, 14, 45, 51, 700, DateTimeKind.Utc).AddTicks(3590), true, null, "Lưu hồ sơ vào kho lưu trữ lạnh 10 năm" },
                    { new Guid("a7889a25-dc61-401d-a932-14ca34f84a9f"), new Guid("41745646-62f6-422b-a679-e3346c6f0458"), new DateTime(2026, 5, 6, 14, 45, 51, 700, DateTimeKind.Utc).AddTicks(3590), true, null, "Ký số biên bản cấp phép kỹ thuật" },
                    { new Guid("a7889a25-dc61-401d-a932-14ca34f84a9f"), new Guid("97be0d0f-521b-4d69-b660-198494ec633d"), new DateTime(2026, 5, 6, 14, 45, 51, 700, DateTimeKind.Utc).AddTicks(3590), true, null, "Chuyển tiếp yêu cầu từ Viện kỹ thuật vào Core" }
                });
        }
    }
}
