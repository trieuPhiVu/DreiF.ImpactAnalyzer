using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace DreiF.ImpactAnalyzer.Api.Migrations
{
    /// <inheritdoc />
    public partial class SeedArchitectureTestData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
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

            migrationBuilder.InsertData(
                table: "SoftwareAssets",
                columns: new[] { "Id", "Bezeichnung", "CreatedAt", "DeletedAt", "DokumentationsLink", "IsDeleted", "Kritikalitaet", "Kundensegment", "LastAuditDate", "ModifiedAt", "Status", "SystemGruppe", "TechnischerPfad", "Typ", "Verantwortlicher", "VerantwortlicherEmail" },
                values: new object[] { new Guid("016814ab-3459-4aed-b5c1-2728b3b763f1"), "Dms.Service.VersionControl", new DateTime(2026, 5, 18, 8, 24, 46, 707, DateTimeKind.Utc).AddTicks(6210), null, "", false, 2, "Internal", null, null, 1, "DMS", "svc/dms/vc", 3, "DMS-Team", "dms@dreif.de" });

            migrationBuilder.InsertData(
                table: "SoftwareAssets",
                columns: new[] { "Id", "BetroffeneNutzerZahl", "Bezeichnung", "CreatedAt", "DeletedAt", "DokumentationsLink", "IsDeleted", "Kritikalitaet", "Kundensegment", "LastAuditDate", "ModifiedAt", "Status", "SystemGruppe", "TechnischerPfad", "Typ", "Verantwortlicher", "VerantwortlicherEmail" },
                values: new object[] { new Guid("01fd41e9-f98f-4f47-a279-52dfc3ff1ffd"), 10000, "Dms.Core.BauakteRegistry", new DateTime(2026, 5, 18, 8, 24, 46, 707, DateTimeKind.Utc).AddTicks(6210), null, "", false, 3, "Beamte", null, null, 1, "DMS", "svc/dms/registry", 3, "DMS-Team", "dms@dreif.de" });

            migrationBuilder.InsertData(
                table: "SoftwareAssets",
                columns: new[] { "Id", "Bezeichnung", "CreatedAt", "DeletedAt", "DokumentationsLink", "IsDeleted", "Kritikalitaet", "Kundensegment", "LastAuditDate", "ModifiedAt", "Status", "SystemGruppe", "TechnischerPfad", "Typ", "Verantwortlicher", "VerantwortlicherEmail" },
                values: new object[,]
                {
                    { new Guid("0431d746-42fc-4371-903e-8165cfb52c36"), "Core.Graph.DfsTraversal", new DateTime(2026, 5, 18, 8, 24, 46, 707, DateTimeKind.Utc).AddTicks(6210), null, "", false, 2, "Internal", null, null, 1, "Core", "dll/dfs", 3, "Core", "core@dreif.de" },
                    { new Guid("09f573ba-ac0a-4218-bb2b-1fea1179bc28"), "Xbau.Export.BescheidGenerator", new DateTime(2026, 5, 18, 8, 24, 46, 707, DateTimeKind.Utc).AddTicks(6210), null, "", false, 2, "Internal", null, null, 1, "Workflow", "svc/xbau/bescheid", 2, "WF-Team", "wf@dreif.de" },
                    { new Guid("105f33ae-03a2-4b85-a2bc-4bf8143b4919"), "Core.Common.ResultPattern", new DateTime(2026, 5, 18, 8, 24, 46, 707, DateTimeKind.Utc).AddTicks(6210), null, "", false, 1, "Internal", null, null, 1, "Core", "dll/result", 3, "Core", "core@dreif.de" }
                });

            migrationBuilder.InsertData(
                table: "SoftwareAssets",
                columns: new[] { "Id", "BetroffeneNutzerZahl", "Bezeichnung", "CreatedAt", "DeletedAt", "DokumentationsLink", "IsDeleted", "Kritikalitaet", "Kundensegment", "LastAuditDate", "ModifiedAt", "Status", "SystemGruppe", "TechnischerPfad", "Typ", "Verantwortlicher", "VerantwortlicherEmail" },
                values: new object[] { new Guid("2725022c-c1e6-4bbb-abc7-35c73041c03f"), 50000, "Gateway.XBau.Ingress", new DateTime(2026, 5, 18, 8, 24, 46, 707, DateTimeKind.Utc).AddTicks(6210), null, "", false, 4, "B2B", null, null, 1, "External", "ext/xbau-in", 2, "Integration", "int@dreif.de" });

            migrationBuilder.InsertData(
                table: "SoftwareAssets",
                columns: new[] { "Id", "Bezeichnung", "CreatedAt", "DeletedAt", "DokumentationsLink", "IsDeleted", "Kritikalitaet", "Kundensegment", "LastAuditDate", "ModifiedAt", "Status", "SystemGruppe", "TechnischerPfad", "Typ", "Verantwortlicher", "VerantwortlicherEmail" },
                values: new object[,]
                {
                    { new Guid("2ff5e0db-3587-43cb-94c7-fa4fe9951efd"), "Xbau.Archiv.ErlassStore", new DateTime(2026, 5, 18, 8, 24, 46, 707, DateTimeKind.Utc).AddTicks(6210), null, "", false, 2, "Internal", null, null, 1, "Workflow", "db/xbau/erlass", 3, "WF-Team", "wf@dreif.de" },
                    { new Guid("31382126-a2c0-4d69-84b5-751d57fef2de"), "Standard.XInneres.Meldedaten", new DateTime(2026, 5, 18, 8, 24, 46, 707, DateTimeKind.Utc).AddTicks(6210), null, "", false, 2, "Internal", null, null, 1, "Standard", "xsd/meldedaten", 3, "Architektur", "arch@dreif.de" },
                    { new Guid("38c78e89-f4e9-4ee1-a74f-989555069821"), "Standard.XBau.Baugenehmigung", new DateTime(2026, 5, 18, 8, 24, 46, 707, DateTimeKind.Utc).AddTicks(6210), null, "", false, 3, "Internal", null, null, 1, "Standard", "xsd/baugenehmigung", 3, "Architektur", "arch@dreif.de" },
                    { new Guid("3959039a-8c45-4f98-aee3-299b30669e37"), "Standard.XBau.Bauvorbescheid", new DateTime(2026, 5, 18, 8, 24, 46, 707, DateTimeKind.Utc).AddTicks(6210), null, "", false, 3, "Internal", null, null, 1, "Standard", "xsd/bauvorbescheid", 3, "Architektur", "arch@dreif.de" },
                    { new Guid("3acd84ff-6371-42f0-bf01-43f949868508"), "Dokumenten-OCR-Worker", new DateTime(2026, 5, 18, 8, 24, 46, 707, DateTimeKind.Utc).AddTicks(6090), null, "", false, 2, "Internal", null, null, 1, "Processing", "worker/ocr", 6, "AI-Team", "ai@dreif.de" },
                    { new Guid("3b2ef621-2666-480a-8247-7826de4ae32b"), "Dms.Workflow.DigitalSignature", new DateTime(2026, 5, 18, 8, 24, 46, 707, DateTimeKind.Utc).AddTicks(6210), null, "", false, 3, "Internal", null, null, 1, "DMS", "svc/dms/sign", 2, "Sec", "sec@dreif.de" },
                    { new Guid("3c4d6f69-4a14-4125-a23b-45d030b036c9"), "Analyzer.Metrics.Collector", new DateTime(2026, 5, 18, 8, 24, 46, 707, DateTimeKind.Utc).AddTicks(6210), null, "", false, 1, "Internal", null, null, 1, "UI", "svc/metrics", 2, "Core", "core@dreif.de" }
                });

            migrationBuilder.InsertData(
                table: "SoftwareAssets",
                columns: new[] { "Id", "BetroffeneNutzerZahl", "Bezeichnung", "CreatedAt", "DeletedAt", "DokumentationsLink", "IsDeleted", "Kritikalitaet", "Kundensegment", "LastAuditDate", "ModifiedAt", "Status", "SystemGruppe", "TechnischerPfad", "Typ", "Verantwortlicher", "VerantwortlicherEmail" },
                values: new object[,]
                {
                    { new Guid("448cae81-8cf7-4b58-8a14-cc313d04a0d5"), 25000, "Bürger-Antragsportal", new DateTime(2026, 5, 18, 8, 24, 46, 707, DateTimeKind.Utc).AddTicks(6090), null, "", false, 2, "Public", null, null, 1, "Frontend", "portal.dreif.de", 1, "Web-Team", "web@dreif.de" },
                    { new Guid("44ccde4e-77d9-4b91-aed7-e5b630882115"), 10000, "Xbau.App.AntragIngress", new DateTime(2026, 5, 18, 8, 24, 46, 707, DateTimeKind.Utc).AddTicks(6210), null, "", false, 3, "Bürger", null, null, 1, "Workflow", "svc/xbau/antrag", 2, "WF-Team", "wf@dreif.de" },
                    { new Guid("4661679f-6708-4d3f-8485-cb955379a111"), 50000, "Dms.Notification.EmailHub", new DateTime(2026, 5, 18, 8, 24, 46, 707, DateTimeKind.Utc).AddTicks(6210), null, "", false, 2, "Bürger", null, null, 1, "DMS", "svc/email", 2, "Core", "core@dreif.de" },
                    { new Guid("4846ffa7-6aa3-49a0-90c5-96a76491b305"), 800, "Behörden AD Service", new DateTime(2026, 5, 18, 8, 24, 46, 707, DateTimeKind.Utc).AddTicks(6090), null, "", false, 3, "Internal", null, null, 1, "Identity", "auth.dreif.local", 7, "IT-Sec", "sec@dreif.de" }
                });

            migrationBuilder.InsertData(
                table: "SoftwareAssets",
                columns: new[] { "Id", "Bezeichnung", "CreatedAt", "DeletedAt", "DokumentationsLink", "IsDeleted", "Kritikalitaet", "Kundensegment", "LastAuditDate", "ModifiedAt", "Status", "SystemGruppe", "TechnischerPfad", "Typ", "Verantwortlicher", "VerantwortlicherEmail" },
                values: new object[] { new Guid("49dd254d-8905-48d4-88da-566c206e52e3"), "Dms.Storage.S3Adapter", new DateTime(2026, 5, 18, 8, 24, 46, 707, DateTimeKind.Utc).AddTicks(6210), null, "", false, 3, "Internal", null, null, 1, "DMS", "dll/s3", 3, "DMS-Team", "dms@dreif.de" });

            migrationBuilder.InsertData(
                table: "SoftwareAssets",
                columns: new[] { "Id", "BetroffeneNutzerZahl", "Bezeichnung", "CreatedAt", "DeletedAt", "DokumentationsLink", "IsDeleted", "Kritikalitaet", "Kundensegment", "LastAuditDate", "ModifiedAt", "Status", "SystemGruppe", "TechnischerPfad", "Typ", "Verantwortlicher", "VerantwortlicherEmail" },
                values: new object[] { new Guid("4cdcc08a-c718-4555-b5c4-8567604d353c"), 100000, "Gateway.BundID.Auth", new DateTime(2026, 5, 18, 8, 24, 46, 707, DateTimeKind.Utc).AddTicks(6210), null, "", false, 4, "Bürger", null, null, 1, "External", "ext/bund-id", 2, "Bund", "info@bund.de" });

            migrationBuilder.InsertData(
                table: "SoftwareAssets",
                columns: new[] { "Id", "Bezeichnung", "CreatedAt", "DeletedAt", "DokumentationsLink", "IsDeleted", "Kritikalitaet", "Kundensegment", "LastAuditDate", "ModifiedAt", "Status", "SystemGruppe", "TechnischerPfad", "Typ", "Verantwortlicher", "VerantwortlicherEmail" },
                values: new object[,]
                {
                    { new Guid("508f691b-0a4d-4fe4-8c85-84c9dff1fe38"), "Analyzer.Shared.ConfigRegistry", new DateTime(2026, 5, 18, 8, 24, 46, 707, DateTimeKind.Utc).AddTicks(6210), null, "", false, 2, "Internal", null, null, 1, "UI", "db/config", 4, "UI", "ui@dreif.de" },
                    { new Guid("5436ea61-e06d-4400-80c3-4593ec10c696"), "Analyzer.Service.BlastRadiusCalculator", new DateTime(2026, 5, 18, 8, 24, 46, 707, DateTimeKind.Utc).AddTicks(6210), null, "", false, 2, "Internal", null, null, 1, "UI", "svc/blast", 2, "UI", "ui@dreif.de" },
                    { new Guid("68ec167c-a767-48a0-b9b8-2a9d50cb3a77"), "Xbau.Decision.Matrix", new DateTime(2026, 5, 18, 8, 24, 46, 707, DateTimeKind.Utc).AddTicks(6210), null, "", false, 3, "Internal", null, null, 1, "Workflow", "svc/xbau/matrix", 2, "WF-Team", "wf@dreif.de" },
                    { new Guid("693d9392-6fd7-4dec-9c7d-bad9f4f6da19"), "Xbau.Service.FlurstueckCheck", new DateTime(2026, 5, 18, 8, 24, 46, 707, DateTimeKind.Utc).AddTicks(6210), null, "", false, 2, "Internal", null, null, 1, "Workflow", "svc/xbau/flur", 2, "WF-Team", "wf@dreif.de" },
                    { new Guid("6c6e1280-9e5a-44c2-be3e-6608f48649e2"), "Dms.Archiving.LongTermStore", new DateTime(2026, 5, 18, 8, 24, 46, 707, DateTimeKind.Utc).AddTicks(6210), null, "", false, 3, "Internal", null, null, 1, "DMS", "db/archive", 4, "DMS-Team", "dms@dreif.de" }
                });

            migrationBuilder.InsertData(
                table: "SoftwareAssets",
                columns: new[] { "Id", "BetroffeneNutzerZahl", "Bezeichnung", "CreatedAt", "DeletedAt", "DokumentationsLink", "IsDeleted", "Kritikalitaet", "Kundensegment", "LastAuditDate", "ModifiedAt", "Status", "SystemGruppe", "TechnischerPfad", "Typ", "Verantwortlicher", "VerantwortlicherEmail" },
                values: new object[] { new Guid("70b98920-7e21-43a3-8d5d-97139a7f9274"), 5000, "External.DVDV.Service", new DateTime(2026, 5, 18, 8, 24, 46, 707, DateTimeKind.Utc).AddTicks(6210), null, "", false, 2, "System", null, null, 1, "External", "ext/dvdv", 3, "Router-Team", "router@dreif.de" });

            migrationBuilder.InsertData(
                table: "SoftwareAssets",
                columns: new[] { "Id", "Bezeichnung", "CreatedAt", "DeletedAt", "DokumentationsLink", "IsDeleted", "Kritikalitaet", "Kundensegment", "LastAuditDate", "ModifiedAt", "Status", "SystemGruppe", "TechnischerPfad", "Typ", "Verantwortlicher", "VerantwortlicherEmail" },
                values: new object[] { new Guid("75d2a5ef-82b9-42ea-811c-e88f1278be34"), "Analyzer.Api.DependencyController", new DateTime(2026, 5, 18, 8, 24, 46, 707, DateTimeKind.Utc).AddTicks(6210), null, "", false, 2, "Internal", null, null, 1, "UI", "api/deps", 2, "UI", "ui@dreif.de" });

            migrationBuilder.InsertData(
                table: "SoftwareAssets",
                columns: new[] { "Id", "BetroffeneNutzerZahl", "Bezeichnung", "CreatedAt", "DeletedAt", "DokumentationsLink", "IsDeleted", "Kritikalitaet", "Kundensegment", "LastAuditDate", "ModifiedAt", "Status", "SystemGruppe", "TechnischerPfad", "Typ", "Verantwortlicher", "VerantwortlicherEmail" },
                values: new object[] { new Guid("7894eec6-d8c6-41ef-bfd4-92a29e4170ef"), 1000, "Gateway.DIBt.Registry", new DateTime(2026, 5, 18, 8, 24, 46, 707, DateTimeKind.Utc).AddTicks(6210), null, "", false, 2, "System", null, null, 1, "External", "ext/dibt", 3, "Gov", "gov@bund.de" });

            migrationBuilder.InsertData(
                table: "SoftwareAssets",
                columns: new[] { "Id", "Bezeichnung", "CreatedAt", "DeletedAt", "DokumentationsLink", "IsDeleted", "Kritikalitaet", "Kundensegment", "LastAuditDate", "ModifiedAt", "Status", "SystemGruppe", "TechnischerPfad", "Typ", "Verantwortlicher", "VerantwortlicherEmail" },
                values: new object[,]
                {
                    { new Guid("7d0c4037-803c-4c48-88dd-dbc767ead66b"), "DreiF.Aktenzeichen.Parser.dll", new DateTime(2026, 5, 18, 8, 24, 46, 707, DateTimeKind.Utc).AddTicks(6090), null, "", false, 2, "Dev", null, null, 1, "Shared", "nuget/Aktenzeichen", 3, "Core-Team", "core@dreif.de" },
                    { new Guid("8150e861-5e5a-4500-ac6f-e4fa6596229e"), "Audit-Log Exporter", new DateTime(2026, 5, 18, 8, 24, 46, 707, DateTimeKind.Utc).AddTicks(6090), null, "", false, 1, "Audit", null, null, 1, "Security", "ps/audit.ps1", 5, "IT-Sec", "sec@dreif.de" },
                    { new Guid("827a5e51-40c7-4b77-bb01-7699db3c1e56"), "Xbau.Workflow.Brandschutz", new DateTime(2026, 5, 18, 8, 24, 46, 707, DateTimeKind.Utc).AddTicks(6210), null, "", false, 3, "Internal", null, null, 1, "Workflow", "svc/xbau/brand", 2, "WF-Team", "wf@dreif.de" },
                    { new Guid("82dfb62a-67e0-4510-ae3a-bbf123dfe1b0"), "Xbau.Engine.ValidationRuleSet", new DateTime(2026, 5, 18, 8, 24, 46, 707, DateTimeKind.Utc).AddTicks(6210), null, "", false, 3, "Internal", null, null, 1, "Workflow", "dll/xbau/rules", 3, "WF-Team", "wf@dreif.de" },
                    { new Guid("844ccbbb-1f3e-426c-8ded-c3aa3bcfda05"), "Core.ValueObjects.BlastRadius", new DateTime(2026, 5, 18, 8, 24, 46, 707, DateTimeKind.Utc).AddTicks(6210), null, "", false, 1, "Internal", null, null, 1, "Core", "dll/blast", 3, "Core", "core@dreif.de" },
                    { new Guid("88b8c926-a509-4bac-b7bd-93f58cb361f2"), "Analyzer.Worker.BackgroundScanner", new DateTime(2026, 5, 18, 8, 24, 46, 707, DateTimeKind.Utc).AddTicks(6210), null, "", false, 2, "Internal", null, null, 1, "UI", "worker/scanner", 6, "UI", "ui@dreif.de" },
                    { new Guid("8fc6aeab-d527-4f8d-be52-4a184e4d300a"), "Langzeitarchiv (TR-03125)", new DateTime(2026, 5, 18, 8, 24, 46, 707, DateTimeKind.Utc).AddTicks(6090), null, "", false, 3, "Compliance", null, null, 1, "Data", "archiv.dreif.local", 4, "Compliance", "comp@dreif.de" },
                    { new Guid("912fe96e-ebbf-4500-ba94-ae78615adb7b"), "Analyzer.Security.PolicyEnforcer", new DateTime(2026, 5, 18, 8, 24, 46, 707, DateTimeKind.Utc).AddTicks(6210), null, "", false, 3, "Internal", null, null, 1, "UI", "svc/policy", 2, "Sec", "sec@dreif.de" },
                    { new Guid("91444b98-89fc-42b4-b9e6-d159820b82db"), "Analyzer.Export.PdfReporter", new DateTime(2026, 5, 18, 8, 24, 46, 707, DateTimeKind.Utc).AddTicks(6210), null, "", false, 1, "Internal", null, null, 1, "UI", "svc/pdf", 2, "UI", "ui@dreif.de" }
                });

            migrationBuilder.InsertData(
                table: "SoftwareAssets",
                columns: new[] { "Id", "BetroffeneNutzerZahl", "Bezeichnung", "CreatedAt", "DeletedAt", "DokumentationsLink", "IsDeleted", "Kritikalitaet", "Kundensegment", "LastAuditDate", "ModifiedAt", "Status", "SystemGruppe", "TechnischerPfad", "Typ", "Verantwortlicher", "VerantwortlicherEmail" },
                values: new object[] { new Guid("94922ded-a3d7-4348-80eb-3fa4f7594bca"), 50, "Analyzer.Mvc.Dashboard", new DateTime(2026, 5, 18, 8, 24, 46, 707, DateTimeKind.Utc).AddTicks(6210), null, "", false, 1, "Admin", null, null, 1, "UI", "web/dashboard", 1, "UI", "ui@dreif.de" });

            migrationBuilder.InsertData(
                table: "SoftwareAssets",
                columns: new[] { "Id", "Bezeichnung", "CreatedAt", "DeletedAt", "DokumentationsLink", "IsDeleted", "Kritikalitaet", "Kundensegment", "LastAuditDate", "ModifiedAt", "Status", "SystemGruppe", "TechnischerPfad", "Typ", "Verantwortlicher", "VerantwortlicherEmail" },
                values: new object[,]
                {
                    { new Guid("97243e46-c5a5-4dec-bad7-c23d05eb9e71"), "Infrastructure.Persistence.SqlDbContext", new DateTime(2026, 5, 18, 8, 24, 46, 707, DateTimeKind.Utc).AddTicks(6210), null, "", false, 3, "Internal", null, null, 1, "Infrastructure", "dll/efcore", 4, "Core", "core@dreif.de" },
                    { new Guid("998dba8c-3ff5-478a-bc63-cc1fa3c8f381"), "Infrastructure.Logging.Serilog", new DateTime(2026, 5, 18, 8, 24, 46, 707, DateTimeKind.Utc).AddTicks(6210), null, "", false, 2, "Internal", null, null, 1, "Infrastructure", "dll/serilog", 3, "Core", "core@dreif.de" },
                    { new Guid("99c4ff89-edef-4066-9cda-ae8158de6747"), "Langzeit-Archivierung Job", new DateTime(2026, 5, 18, 8, 24, 46, 707, DateTimeKind.Utc).AddTicks(6090), null, "", false, 3, "Compliance", null, null, 1, "Automation", "cron/archiv", 6, "Compliance", "comp@dreif.de" }
                });

            migrationBuilder.InsertData(
                table: "SoftwareAssets",
                columns: new[] { "Id", "BetroffeneNutzerZahl", "Bezeichnung", "CreatedAt", "DeletedAt", "DokumentationsLink", "IsDeleted", "Kritikalitaet", "Kundensegment", "LastAuditDate", "ModifiedAt", "Status", "SystemGruppe", "TechnischerPfad", "Typ", "Verantwortlicher", "VerantwortlicherEmail" },
                values: new object[] { new Guid("9b7c9eae-437b-4d66-888c-fa5b312c9a55"), 8000, "Digitale Signatur Service", new DateTime(2026, 5, 18, 8, 24, 46, 707, DateTimeKind.Utc).AddTicks(6090), null, "", false, 3, "Security", null, null, 1, "Security", "/api/sign", 2, "IT-Sec", "sec@dreif.de" });

            migrationBuilder.InsertData(
                table: "SoftwareAssets",
                columns: new[] { "Id", "Bezeichnung", "CreatedAt", "DeletedAt", "DokumentationsLink", "IsDeleted", "Kritikalitaet", "Kundensegment", "LastAuditDate", "ModifiedAt", "Status", "SystemGruppe", "TechnischerPfad", "Typ", "Verantwortlicher", "VerantwortlicherEmail" },
                values: new object[,]
                {
                    { new Guid("9e0efba5-e72d-4970-aba3-60be43e4e730"), "Dms.Audit.LogManager", new DateTime(2026, 5, 18, 8, 24, 46, 707, DateTimeKind.Utc).AddTicks(6210), null, "", false, 2, "Internal", null, null, 1, "DMS", "svc/dms/audit", 2, "DMS-Team", "dms@dreif.de" },
                    { new Guid("a8d80263-3659-4588-8184-3c4c24862d3a"), "ElasticSearch Index", new DateTime(2026, 5, 18, 8, 24, 46, 707, DateTimeKind.Utc).AddTicks(6090), null, "", false, 2, "Internal", null, null, 1, "Data", "elastic.dreif.local", 4, "DBA", "dba@dreif.de" }
                });

            migrationBuilder.InsertData(
                table: "SoftwareAssets",
                columns: new[] { "Id", "BetroffeneNutzerZahl", "Bezeichnung", "CreatedAt", "DeletedAt", "DokumentationsLink", "IsDeleted", "Kritikalitaet", "Kundensegment", "LastAuditDate", "ModifiedAt", "Status", "SystemGruppe", "TechnischerPfad", "Typ", "Verantwortlicher", "VerantwortlicherEmail" },
                values: new object[] { new Guid("a952985e-3780-4487-8f6e-1ccdc24abb85"), 25000, "E-Akte Hauptdatenbank", new DateTime(2026, 5, 18, 8, 24, 46, 707, DateTimeKind.Utc).AddTicks(6090), null, "", false, 3, "Core", null, null, 1, "Data", "db-eakte.dreif.local", 4, "DBA", "dba@dreif.de" });

            migrationBuilder.InsertData(
                table: "SoftwareAssets",
                columns: new[] { "Id", "Bezeichnung", "CreatedAt", "DeletedAt", "DokumentationsLink", "IsDeleted", "Kritikalitaet", "Kundensegment", "LastAuditDate", "ModifiedAt", "Status", "SystemGruppe", "TechnischerPfad", "Typ", "Verantwortlicher", "VerantwortlicherEmail" },
                values: new object[,]
                {
                    { new Guid("aa640755-c5b0-42e7-a723-43c35e021913"), "Infrastructure.Messaging.RabbitMQ", new DateTime(2026, 5, 18, 8, 24, 46, 707, DateTimeKind.Utc).AddTicks(6210), null, "", false, 3, "Internal", null, null, 1, "Infrastructure", "svc/rabbitmq", 7, "DBA", "dba@dreif.de" },
                    { new Guid("aa71ad12-82c7-4de3-aacf-e366ffb0d771"), "Analyzer.Telemetry.OpenTelemetry", new DateTime(2026, 5, 18, 8, 24, 46, 707, DateTimeKind.Utc).AddTicks(6210), null, "", false, 1, "Internal", null, null, 1, "UI", "svc/otel", 2, "Core", "core@dreif.de" },
                    { new Guid("afec47c5-5a72-464c-bb24-75ce9fabcf95"), "Dms.Parser.PdfAValidator", new DateTime(2026, 5, 18, 8, 24, 46, 707, DateTimeKind.Utc).AddTicks(6210), null, "", false, 2, "Internal", null, null, 1, "DMS", "svc/dms/pdf", 2, "DMS-Team", "dms@dreif.de" },
                    { new Guid("b1580994-5afd-4191-981f-ad0261b9eef2"), "Dms.Security.VirusScanner", new DateTime(2026, 5, 18, 8, 24, 46, 707, DateTimeKind.Utc).AddTicks(6210), null, "", false, 3, "Internal", null, null, 1, "DMS", "svc/dms/av", 2, "Sec", "sec@dreif.de" },
                    { new Guid("b75edb44-199f-46a5-95c0-f7dd70da6dee"), "Dms.Service.MetadataExtractor", new DateTime(2026, 5, 18, 8, 24, 46, 707, DateTimeKind.Utc).AddTicks(6210), null, "", false, 2, "Internal", null, null, 1, "DMS", "svc/dms/meta", 2, "DMS-Team", "dms@dreif.de" },
                    { new Guid("ba18af7a-75b7-459b-9aca-df152a52ae93"), "Xbau.Workflow.Umweltamt", new DateTime(2026, 5, 18, 8, 24, 46, 707, DateTimeKind.Utc).AddTicks(6210), null, "", false, 1, "Internal", null, null, 1, "Workflow", "svc/xbau/umwelt", 2, "WF-Team", "wf@dreif.de" },
                    { new Guid("c18b44f7-acd7-4ecc-9706-ecb1e246e21e"), "Xbau.Service.BaulastenVerzeichnis", new DateTime(2026, 5, 18, 8, 24, 46, 707, DateTimeKind.Utc).AddTicks(6210), null, "", false, 2, "Internal", null, null, 1, "Workflow", "svc/xbau/baulast", 2, "WF-Team", "wf@dreif.de" },
                    { new Guid("c45d8030-d7d0-46be-be4b-325d692fefc3"), "Core.Graph.ExplicitStack", new DateTime(2026, 5, 18, 8, 24, 46, 707, DateTimeKind.Utc).AddTicks(6210), null, "", false, 2, "Internal", null, null, 1, "Core", "dll/stack", 3, "Core", "core@dreif.de" },
                    { new Guid("c747b8c0-c335-4d52-ace8-cf56a1012372"), "Xbau.Workflow.Denkmalschutz", new DateTime(2026, 5, 18, 8, 24, 46, 707, DateTimeKind.Utc).AddTicks(6210), null, "", false, 1, "Internal", null, null, 1, "Workflow", "svc/xbau/denkmal", 2, "WF-Team", "wf@dreif.de" }
                });

            migrationBuilder.InsertData(
                table: "SoftwareAssets",
                columns: new[] { "Id", "BetroffeneNutzerZahl", "Bezeichnung", "CreatedAt", "DeletedAt", "DokumentationsLink", "IsDeleted", "Kritikalitaet", "Kundensegment", "LastAuditDate", "ModifiedAt", "Status", "SystemGruppe", "TechnischerPfad", "Typ", "Verantwortlicher", "VerantwortlicherEmail" },
                values: new object[,]
                {
                    { new Guid("cc1006a0-bc94-48a4-8f3b-e57b8be8b486"), 10000, "E-Akte Core REST-API", new DateTime(2026, 5, 18, 8, 24, 46, 707, DateTimeKind.Utc).AddTicks(6090), null, "", false, 3, "Core", null, null, 1, "Business Logic", "/api/v2/akten", 2, "Core-Team", "core@dreif.de" },
                    { new Guid("ccac2016-2c23-4595-b4e2-71062a486e61"), 800, "Sachbearbeiter-Client", new DateTime(2026, 5, 18, 8, 24, 46, 707, DateTimeKind.Utc).AddTicks(6090), null, "", false, 3, "Gov-Staff", null, null, 1, "Frontend", "client.dreif.de", 1, "Web-Team", "web@dreif.de" },
                    { new Guid("cfe7aaab-d1fb-490d-8c60-d8f49b754974"), 100000, "Infrastructure.Shared.DataStore", new DateTime(2026, 5, 18, 8, 24, 46, 707, DateTimeKind.Utc).AddTicks(6210), null, "", false, 4, "Internal", null, null, 1, "Infrastructure", "db/shared", 4, "DBA", "dba@dreif.de" },
                    { new Guid("d061ffcf-40bf-4fc3-92b2-d23fc2241081"), 500, "Technik-Institut B2B Gateway", new DateTime(2026, 5, 18, 8, 24, 46, 707, DateTimeKind.Utc).AddTicks(6090), null, "", false, 3, "B2B", null, null, 1, "Integration", "/api/institut", 2, "Integration-Team", "int@dreif.de" },
                    { new Guid("d0ada40b-f601-4e46-adbc-0edfab104410"), 50000, "Infrastructure.Identity.Keycloak", new DateTime(2026, 5, 18, 8, 24, 46, 707, DateTimeKind.Utc).AddTicks(6210), null, "", false, 4, "Internal", null, null, 1, "Infrastructure", "svc/keycloak", 3, "Sec", "sec@dreif.de" }
                });

            migrationBuilder.InsertData(
                table: "SoftwareAssets",
                columns: new[] { "Id", "Bezeichnung", "CreatedAt", "DeletedAt", "DokumentationsLink", "IsDeleted", "Kritikalitaet", "Kundensegment", "LastAuditDate", "ModifiedAt", "Status", "SystemGruppe", "TechnischerPfad", "Typ", "Verantwortlicher", "VerantwortlicherEmail" },
                values: new object[,]
                {
                    { new Guid("daf6085e-93fc-455f-9b38-4643922e9af0"), "Standard.XBau.Absteckung", new DateTime(2026, 5, 18, 8, 24, 46, 707, DateTimeKind.Utc).AddTicks(6210), null, "", false, 2, "Internal", null, null, 1, "Standard", "xsd/absteckung", 3, "Architektur", "arch@dreif.de" },
                    { new Guid("e180a900-3897-4c36-a1c9-5b594b8c5117"), "Core.Graph.Engine", new DateTime(2026, 5, 18, 8, 24, 46, 707, DateTimeKind.Utc).AddTicks(6210), null, "", false, 3, "Internal", null, null, 1, "Core", "dll/graph", 2, "Core", "core@dreif.de" }
                });

            migrationBuilder.InsertData(
                table: "SoftwareAssets",
                columns: new[] { "Id", "BetroffeneNutzerZahl", "Bezeichnung", "CreatedAt", "DeletedAt", "DokumentationsLink", "IsDeleted", "Kritikalitaet", "Kundensegment", "LastAuditDate", "ModifiedAt", "Status", "SystemGruppe", "TechnischerPfad", "Typ", "Verantwortlicher", "VerantwortlicherEmail" },
                values: new object[,]
                {
                    { new Guid("e8ae6160-dd40-48c0-b2a5-5cb890d499ad"), 20000, "External.FitConnect.Router", new DateTime(2026, 5, 18, 8, 24, 46, 707, DateTimeKind.Utc).AddTicks(6210), null, "", false, 3, "System", null, null, 1, "External", "ext/fit-connect", 2, "Router-Team", "router@dreif.de" },
                    { new Guid("f5c13502-5921-4d13-9613-ef3d5ecd305c"), 500, "Instituts-Extranet", new DateTime(2026, 5, 18, 8, 24, 46, 707, DateTimeKind.Utc).AddTicks(6090), null, "", false, 3, "B2B", null, null, 1, "Frontend", "extranet.dreif.de", 1, "Web-Team", "web@dreif.de" }
                });

            migrationBuilder.InsertData(
                table: "SoftwareAssets",
                columns: new[] { "Id", "Bezeichnung", "CreatedAt", "DeletedAt", "DokumentationsLink", "IsDeleted", "Kritikalitaet", "Kundensegment", "LastAuditDate", "ModifiedAt", "Status", "SystemGruppe", "TechnischerPfad", "Typ", "Verantwortlicher", "VerantwortlicherEmail" },
                values: new object[,]
                {
                    { new Guid("fb0c1f89-e3c9-4d67-88f5-1734d557084c"), "Analyzer.Service.RiskEvaluator", new DateTime(2026, 5, 18, 8, 24, 46, 707, DateTimeKind.Utc).AddTicks(6210), null, "", false, 2, "Internal", null, null, 1, "UI", "svc/risk", 2, "UI", "ui@dreif.de" },
                    { new Guid("fd800f8c-bd2c-4586-8445-c03b7380b8c2"), "Akten-Status Sync Job", new DateTime(2026, 5, 18, 8, 24, 46, 707, DateTimeKind.Utc).AddTicks(6090), null, "", false, 2, "Internal", null, null, 1, "Automation", "cron/status", 6, "Core-Team", "core@dreif.de" }
                });

            migrationBuilder.InsertData(
                table: "SoftwareAssets",
                columns: new[] { "Id", "BetroffeneNutzerZahl", "Bezeichnung", "CreatedAt", "DeletedAt", "DokumentationsLink", "IsDeleted", "Kritikalitaet", "Kundensegment", "LastAuditDate", "ModifiedAt", "Status", "SystemGruppe", "TechnischerPfad", "Typ", "Verantwortlicher", "VerantwortlicherEmail" },
                values: new object[] { new Guid("ffb0f251-347b-4be6-8eb8-2fbef01d8107"), 50, "Analyzer.Mvc.GraphVisualizer", new DateTime(2026, 5, 18, 8, 24, 46, 707, DateTimeKind.Utc).AddTicks(6210), null, "", false, 1, "Admin", null, null, 1, "UI", "web/graph", 1, "UI", "ui@dreif.de" });

            migrationBuilder.InsertData(
                table: "AssetAbhaengigkeiten",
                columns: new[] { "QuellAssetId", "ZielAssetId", "CreatedAt", "DeletedAt", "IsDeleted", "IstKritisch", "ModifiedAt", "Nutzungskontext" },
                values: new object[,]
                {
                    { new Guid("01fd41e9-f98f-4f47-a279-52dfc3ff1ffd"), new Guid("aa640755-c5b0-42e7-a723-43c35e021913"), new DateTime(2026, 5, 18, 8, 24, 46, 707, DateTimeKind.Utc).AddTicks(6210), null, false, true, null, "Event-Publishing via RabbitMQ" },
                    { new Guid("01fd41e9-f98f-4f47-a279-52dfc3ff1ffd"), new Guid("b75edb44-199f-46a5-95c0-f7dd70da6dee"), new DateTime(2026, 5, 18, 8, 24, 46, 707, DateTimeKind.Utc).AddTicks(6210), null, false, true, null, "Triggert Metadaten-Extraktion" },
                    { new Guid("09f573ba-ac0a-4218-bb2b-1fea1179bc28"), new Guid("2ff5e0db-3587-43cb-94c7-fa4fe9951efd"), new DateTime(2026, 5, 18, 8, 24, 46, 707, DateTimeKind.Utc).AddTicks(6210), null, false, true, null, "Archivierung des Bescheids" },
                    { new Guid("2725022c-c1e6-4bbb-abc7-35c73041c03f"), new Guid("38c78e89-f4e9-4ee1-a74f-989555069821"), new DateTime(2026, 5, 18, 8, 24, 46, 707, DateTimeKind.Utc).AddTicks(6210), null, false, true, null, "Weiterleitung Baugenehmigung (Nhánh trái)" },
                    { new Guid("2725022c-c1e6-4bbb-abc7-35c73041c03f"), new Guid("3959039a-8c45-4f98-aee3-299b30669e37"), new DateTime(2026, 5, 18, 8, 24, 46, 707, DateTimeKind.Utc).AddTicks(6210), null, false, true, null, "Weiterleitung Bauvorbescheid (Nhánh phải)" },
                    { new Guid("38c78e89-f4e9-4ee1-a74f-989555069821"), new Guid("cfe7aaab-d1fb-490d-8c60-d8f49b754974"), new DateTime(2026, 5, 18, 8, 24, 46, 707, DateTimeKind.Utc).AddTicks(6210), null, false, true, null, "Speicherung Antragsdaten (Đáy bẫy)" },
                    { new Guid("3959039a-8c45-4f98-aee3-299b30669e37"), new Guid("cfe7aaab-d1fb-490d-8c60-d8f49b754974"), new DateTime(2026, 5, 18, 8, 24, 46, 707, DateTimeKind.Utc).AddTicks(6210), null, false, true, null, "Abruf Vorbescheiddaten (Đáy bẫy)" }
                });

            migrationBuilder.InsertData(
                table: "AssetAbhaengigkeiten",
                columns: new[] { "QuellAssetId", "ZielAssetId", "CreatedAt", "DeletedAt", "IsDeleted", "ModifiedAt", "Nutzungskontext" },
                values: new object[] { new Guid("3acd84ff-6371-42f0-bf01-43f949868508"), new Guid("a952985e-3780-4487-8f6e-1ccdc24abb85"), new DateTime(2026, 5, 18, 8, 24, 46, 707, DateTimeKind.Utc).AddTicks(6090), null, false, null, "Lấy file PDF quét chữ và lưu text lại vào DB" });

            migrationBuilder.InsertData(
                table: "AssetAbhaengigkeiten",
                columns: new[] { "QuellAssetId", "ZielAssetId", "CreatedAt", "DeletedAt", "IsDeleted", "IstKritisch", "ModifiedAt", "Nutzungskontext" },
                values: new object[,]
                {
                    { new Guid("448cae81-8cf7-4b58-8a14-cc313d04a0d5"), new Guid("cc1006a0-bc94-48a4-8f3b-e57b8be8b486"), new DateTime(2026, 5, 18, 8, 24, 46, 707, DateTimeKind.Utc).AddTicks(6090), null, false, true, null, "Người dân/doanh nghiệp nộp hồ sơ mới" },
                    { new Guid("44ccde4e-77d9-4b91-aed7-e5b630882115"), new Guid("82dfb62a-67e0-4510-ae3a-bbf123dfe1b0"), new DateTime(2026, 5, 18, 8, 24, 46, 707, DateTimeKind.Utc).AddTicks(6210), null, false, true, null, "Regelwerksprüfung für Anträge" }
                });

            migrationBuilder.InsertData(
                table: "AssetAbhaengigkeiten",
                columns: new[] { "QuellAssetId", "ZielAssetId", "CreatedAt", "DeletedAt", "IsDeleted", "ModifiedAt", "Nutzungskontext" },
                values: new object[] { new Guid("49dd254d-8905-48d4-88da-566c206e52e3"), new Guid("4661679f-6708-4d3f-8485-cb955379a111"), new DateTime(2026, 5, 18, 8, 24, 46, 707, DateTimeKind.Utc).AddTicks(6210), null, false, null, "Asynchrone Benachrichtigung bei Erfolg" });

            migrationBuilder.InsertData(
                table: "AssetAbhaengigkeiten",
                columns: new[] { "QuellAssetId", "ZielAssetId", "CreatedAt", "DeletedAt", "IsDeleted", "IstKritisch", "ModifiedAt", "Nutzungskontext" },
                values: new object[] { new Guid("4cdcc08a-c718-4555-b5c4-8567604d353c"), new Guid("d0ada40b-f601-4e46-adbc-0edfab104410"), new DateTime(2026, 5, 18, 8, 24, 46, 707, DateTimeKind.Utc).AddTicks(6210), null, false, true, null, "Authentifizierung via Keycloak" });

            migrationBuilder.InsertData(
                table: "AssetAbhaengigkeiten",
                columns: new[] { "QuellAssetId", "ZielAssetId", "CreatedAt", "DeletedAt", "IsDeleted", "ModifiedAt", "Nutzungskontext" },
                values: new object[] { new Guid("5436ea61-e06d-4400-80c3-4593ec10c696"), new Guid("844ccbbb-1f3e-426c-8ded-c3aa3bcfda05"), new DateTime(2026, 5, 18, 8, 24, 46, 707, DateTimeKind.Utc).AddTicks(6210), null, false, null, "Nutzung des ValueObjects" });

            migrationBuilder.InsertData(
                table: "AssetAbhaengigkeiten",
                columns: new[] { "QuellAssetId", "ZielAssetId", "CreatedAt", "DeletedAt", "IsDeleted", "IstKritisch", "ModifiedAt", "Nutzungskontext" },
                values: new object[,]
                {
                    { new Guid("68ec167c-a767-48a0-b9b8-2a9d50cb3a77"), new Guid("09f573ba-ac0a-4218-bb2b-1fea1179bc28"), new DateTime(2026, 5, 18, 8, 24, 46, 707, DateTimeKind.Utc).AddTicks(6210), null, false, true, null, "Bescheid-Generierung nach Entscheidung" },
                    { new Guid("75d2a5ef-82b9-42ea-811c-e88f1278be34"), new Guid("e180a900-3897-4c36-a1c9-5b594b8c5117"), new DateTime(2026, 5, 18, 8, 24, 46, 707, DateTimeKind.Utc).AddTicks(6210), null, false, true, null, "Aufruf der Graph Engine" }
                });

            migrationBuilder.InsertData(
                table: "AssetAbhaengigkeiten",
                columns: new[] { "QuellAssetId", "ZielAssetId", "CreatedAt", "DeletedAt", "IsDeleted", "ModifiedAt", "Nutzungskontext" },
                values: new object[] { new Guid("8150e861-5e5a-4500-ac6f-e4fa6596229e"), new Guid("a952985e-3780-4487-8f6e-1ccdc24abb85"), new DateTime(2026, 5, 18, 8, 24, 46, 707, DateTimeKind.Utc).AddTicks(6090), null, false, null, "Trích xuất nhật ký truy cập hồ sơ mật" });

            migrationBuilder.InsertData(
                table: "AssetAbhaengigkeiten",
                columns: new[] { "QuellAssetId", "ZielAssetId", "CreatedAt", "DeletedAt", "IsDeleted", "IstKritisch", "ModifiedAt", "Nutzungskontext" },
                values: new object[] { new Guid("82dfb62a-67e0-4510-ae3a-bbf123dfe1b0"), new Guid("693d9392-6fd7-4dec-9c7d-bad9f4f6da19"), new DateTime(2026, 5, 18, 8, 24, 46, 707, DateTimeKind.Utc).AddTicks(6210), null, false, true, null, "Geodaten-Validierung" });

            migrationBuilder.InsertData(
                table: "AssetAbhaengigkeiten",
                columns: new[] { "QuellAssetId", "ZielAssetId", "CreatedAt", "DeletedAt", "IsDeleted", "ModifiedAt", "Nutzungskontext" },
                values: new object[] { new Guid("82dfb62a-67e0-4510-ae3a-bbf123dfe1b0"), new Guid("c18b44f7-acd7-4ecc-9706-ecb1e246e21e"), new DateTime(2026, 5, 18, 8, 24, 46, 707, DateTimeKind.Utc).AddTicks(6210), null, false, null, "Prüfung auf Baulasten" });

            migrationBuilder.InsertData(
                table: "AssetAbhaengigkeiten",
                columns: new[] { "QuellAssetId", "ZielAssetId", "CreatedAt", "DeletedAt", "IsDeleted", "IstKritisch", "ModifiedAt", "Nutzungskontext" },
                values: new object[,]
                {
                    { new Guid("88b8c926-a509-4bac-b7bd-93f58cb361f2"), new Guid("cfe7aaab-d1fb-490d-8c60-d8f49b754974"), new DateTime(2026, 5, 18, 8, 24, 46, 707, DateTimeKind.Utc).AddTicks(6210), null, false, true, null, "Hintergrund-Scan im DataStore" },
                    { new Guid("94922ded-a3d7-4348-80eb-3fa4f7594bca"), new Guid("75d2a5ef-82b9-42ea-811c-e88f1278be34"), new DateTime(2026, 5, 18, 8, 24, 46, 707, DateTimeKind.Utc).AddTicks(6210), null, false, true, null, "Laden der Dashboard-Daten" },
                    { new Guid("97243e46-c5a5-4dec-bad7-c23d05eb9e71"), new Guid("cfe7aaab-d1fb-490d-8c60-d8f49b754974"), new DateTime(2026, 5, 18, 8, 24, 46, 707, DateTimeKind.Utc).AddTicks(6210), null, false, true, null, "SQL Persistenz" },
                    { new Guid("99c4ff89-edef-4066-9cda-ae8158de6747"), new Guid("8fc6aeab-d527-4f8d-be52-4a184e4d300a"), new DateTime(2026, 5, 18, 8, 24, 46, 707, DateTimeKind.Utc).AddTicks(6090), null, false, true, null, "Lưu hồ sơ vào kho lưu trữ lạnh 10 năm" },
                    { new Guid("99c4ff89-edef-4066-9cda-ae8158de6747"), new Guid("9b7c9eae-437b-4d66-888c-fa5b312c9a55"), new DateTime(2026, 5, 18, 8, 24, 46, 707, DateTimeKind.Utc).AddTicks(6090), null, false, true, null, "Đóng dấu thời gian (Time-stamp) trước khi lưu trữ" },
                    { new Guid("99c4ff89-edef-4066-9cda-ae8158de6747"), new Guid("a952985e-3780-4487-8f6e-1ccdc24abb85"), new DateTime(2026, 5, 18, 8, 24, 46, 707, DateTimeKind.Utc).AddTicks(6090), null, false, true, null, "Đọc các hồ sơ đã đóng (geschlossen)" },
                    { new Guid("afec47c5-5a72-464c-bb24-75ce9fabcf95"), new Guid("49dd254d-8905-48d4-88da-566c206e52e3"), new DateTime(2026, 5, 18, 8, 24, 46, 707, DateTimeKind.Utc).AddTicks(6210), null, false, true, null, "Ablage in physischem Speicher" },
                    { new Guid("b1580994-5afd-4191-981f-ad0261b9eef2"), new Guid("afec47c5-5a72-464c-bb24-75ce9fabcf95"), new DateTime(2026, 5, 18, 8, 24, 46, 707, DateTimeKind.Utc).AddTicks(6210), null, false, true, null, "Formatprüfung nach PDF/A Standard" },
                    { new Guid("b75edb44-199f-46a5-95c0-f7dd70da6dee"), new Guid("b1580994-5afd-4191-981f-ad0261b9eef2"), new DateTime(2026, 5, 18, 8, 24, 46, 707, DateTimeKind.Utc).AddTicks(6210), null, false, true, null, "Sicherheitsprüfung der Anhänge" },
                    { new Guid("cc1006a0-bc94-48a4-8f3b-e57b8be8b486"), new Guid("7d0c4037-803c-4c48-88dd-dbc767ead66b"), new DateTime(2026, 5, 18, 8, 24, 46, 707, DateTimeKind.Utc).AddTicks(6090), null, false, true, null, "Validate định dạng Aktenzeichen" }
                });

            migrationBuilder.InsertData(
                table: "AssetAbhaengigkeiten",
                columns: new[] { "QuellAssetId", "ZielAssetId", "CreatedAt", "DeletedAt", "IsDeleted", "ModifiedAt", "Nutzungskontext" },
                values: new object[] { new Guid("cc1006a0-bc94-48a4-8f3b-e57b8be8b486"), new Guid("a8d80263-3659-4588-8184-3c4c24862d3a"), new DateTime(2026, 5, 18, 8, 24, 46, 707, DateTimeKind.Utc).AddTicks(6090), null, false, null, "Tìm kiếm hồ sơ nhanh qua Elastic" });

            migrationBuilder.InsertData(
                table: "AssetAbhaengigkeiten",
                columns: new[] { "QuellAssetId", "ZielAssetId", "CreatedAt", "DeletedAt", "IsDeleted", "IstKritisch", "ModifiedAt", "Nutzungskontext" },
                values: new object[,]
                {
                    { new Guid("cc1006a0-bc94-48a4-8f3b-e57b8be8b486"), new Guid("a952985e-3780-4487-8f6e-1ccdc24abb85"), new DateTime(2026, 5, 18, 8, 24, 46, 707, DateTimeKind.Utc).AddTicks(6090), null, false, true, null, "Đọc/Ghi dữ liệu hồ sơ chính" },
                    { new Guid("ccac2016-2c23-4595-b4e2-71062a486e61"), new Guid("4846ffa7-6aa3-49a0-90c5-96a76491b305"), new DateTime(2026, 5, 18, 8, 24, 46, 707, DateTimeKind.Utc).AddTicks(6090), null, false, true, null, "Xác thực SSO của cơ quan" },
                    { new Guid("ccac2016-2c23-4595-b4e2-71062a486e61"), new Guid("cc1006a0-bc94-48a4-8f3b-e57b8be8b486"), new DateTime(2026, 5, 18, 8, 24, 46, 707, DateTimeKind.Utc).AddTicks(6090), null, false, true, null, "Chuyên viên tra cứu và duyệt hồ sơ" },
                    { new Guid("d061ffcf-40bf-4fc3-92b2-d23fc2241081"), new Guid("9b7c9eae-437b-4d66-888c-fa5b312c9a55"), new DateTime(2026, 5, 18, 8, 24, 46, 707, DateTimeKind.Utc).AddTicks(6090), null, false, true, null, "Ký số biên bản cấp phép kỹ thuật" },
                    { new Guid("d061ffcf-40bf-4fc3-92b2-d23fc2241081"), new Guid("cc1006a0-bc94-48a4-8f3b-e57b8be8b486"), new DateTime(2026, 5, 18, 8, 24, 46, 707, DateTimeKind.Utc).AddTicks(6090), null, false, true, null, "Chuyển tiếp yêu cầu từ Viện kỹ thuật vào Core" },
                    { new Guid("e180a900-3897-4c36-a1c9-5b594b8c5117"), new Guid("0431d746-42fc-4371-903e-8165cfb52c36"), new DateTime(2026, 5, 18, 8, 24, 46, 707, DateTimeKind.Utc).AddTicks(6210), null, false, true, null, "DFS Algorithmus Nutzung" },
                    { new Guid("e180a900-3897-4c36-a1c9-5b594b8c5117"), new Guid("97243e46-c5a5-4dec-bad7-c23d05eb9e71"), new DateTime(2026, 5, 18, 8, 24, 46, 707, DateTimeKind.Utc).AddTicks(6210), null, false, true, null, "Datenbankverbindung via EF Core" },
                    { new Guid("e180a900-3897-4c36-a1c9-5b594b8c5117"), new Guid("c45d8030-d7d0-46be-be4b-325d692fefc3"), new DateTime(2026, 5, 18, 8, 24, 46, 707, DateTimeKind.Utc).AddTicks(6210), null, false, true, null, "Stack-Verarbeitung ohne Rekursion" },
                    { new Guid("e8ae6160-dd40-48c0-b2a5-5cb890d499ad"), new Guid("4cdcc08a-c718-4555-b5c4-8567604d353c"), new DateTime(2026, 5, 18, 8, 24, 46, 707, DateTimeKind.Utc).AddTicks(6210), null, false, true, null, "Token validierung" },
                    { new Guid("f5c13502-5921-4d13-9613-ef3d5ecd305c"), new Guid("d061ffcf-40bf-4fc3-92b2-d23fc2241081"), new DateTime(2026, 5, 18, 8, 24, 46, 707, DateTimeKind.Utc).AddTicks(6090), null, false, true, null, "Cán bộ Viện tải hồ sơ kỹ thuật về xem" },
                    { new Guid("fb0c1f89-e3c9-4d67-88f5-1734d557084c"), new Guid("5436ea61-e06d-4400-80c3-4593ec10c696"), new DateTime(2026, 5, 18, 8, 24, 46, 707, DateTimeKind.Utc).AddTicks(6210), null, false, true, null, "Berechnung des Blast-Radius" },
                    { new Guid("ffb0f251-347b-4be6-8eb8-2fbef01d8107"), new Guid("75d2a5ef-82b9-42ea-811c-e88f1278be34"), new DateTime(2026, 5, 18, 8, 24, 46, 707, DateTimeKind.Utc).AddTicks(6210), null, false, true, null, "Abfrage der Graph-Knoten" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AssetAbhaengigkeiten",
                keyColumns: new[] { "QuellAssetId", "ZielAssetId" },
                keyValues: new object[] { new Guid("01fd41e9-f98f-4f47-a279-52dfc3ff1ffd"), new Guid("aa640755-c5b0-42e7-a723-43c35e021913") });

            migrationBuilder.DeleteData(
                table: "AssetAbhaengigkeiten",
                keyColumns: new[] { "QuellAssetId", "ZielAssetId" },
                keyValues: new object[] { new Guid("01fd41e9-f98f-4f47-a279-52dfc3ff1ffd"), new Guid("b75edb44-199f-46a5-95c0-f7dd70da6dee") });

            migrationBuilder.DeleteData(
                table: "AssetAbhaengigkeiten",
                keyColumns: new[] { "QuellAssetId", "ZielAssetId" },
                keyValues: new object[] { new Guid("09f573ba-ac0a-4218-bb2b-1fea1179bc28"), new Guid("2ff5e0db-3587-43cb-94c7-fa4fe9951efd") });

            migrationBuilder.DeleteData(
                table: "AssetAbhaengigkeiten",
                keyColumns: new[] { "QuellAssetId", "ZielAssetId" },
                keyValues: new object[] { new Guid("2725022c-c1e6-4bbb-abc7-35c73041c03f"), new Guid("38c78e89-f4e9-4ee1-a74f-989555069821") });

            migrationBuilder.DeleteData(
                table: "AssetAbhaengigkeiten",
                keyColumns: new[] { "QuellAssetId", "ZielAssetId" },
                keyValues: new object[] { new Guid("2725022c-c1e6-4bbb-abc7-35c73041c03f"), new Guid("3959039a-8c45-4f98-aee3-299b30669e37") });

            migrationBuilder.DeleteData(
                table: "AssetAbhaengigkeiten",
                keyColumns: new[] { "QuellAssetId", "ZielAssetId" },
                keyValues: new object[] { new Guid("38c78e89-f4e9-4ee1-a74f-989555069821"), new Guid("cfe7aaab-d1fb-490d-8c60-d8f49b754974") });

            migrationBuilder.DeleteData(
                table: "AssetAbhaengigkeiten",
                keyColumns: new[] { "QuellAssetId", "ZielAssetId" },
                keyValues: new object[] { new Guid("3959039a-8c45-4f98-aee3-299b30669e37"), new Guid("cfe7aaab-d1fb-490d-8c60-d8f49b754974") });

            migrationBuilder.DeleteData(
                table: "AssetAbhaengigkeiten",
                keyColumns: new[] { "QuellAssetId", "ZielAssetId" },
                keyValues: new object[] { new Guid("3acd84ff-6371-42f0-bf01-43f949868508"), new Guid("a952985e-3780-4487-8f6e-1ccdc24abb85") });

            migrationBuilder.DeleteData(
                table: "AssetAbhaengigkeiten",
                keyColumns: new[] { "QuellAssetId", "ZielAssetId" },
                keyValues: new object[] { new Guid("448cae81-8cf7-4b58-8a14-cc313d04a0d5"), new Guid("cc1006a0-bc94-48a4-8f3b-e57b8be8b486") });

            migrationBuilder.DeleteData(
                table: "AssetAbhaengigkeiten",
                keyColumns: new[] { "QuellAssetId", "ZielAssetId" },
                keyValues: new object[] { new Guid("44ccde4e-77d9-4b91-aed7-e5b630882115"), new Guid("82dfb62a-67e0-4510-ae3a-bbf123dfe1b0") });

            migrationBuilder.DeleteData(
                table: "AssetAbhaengigkeiten",
                keyColumns: new[] { "QuellAssetId", "ZielAssetId" },
                keyValues: new object[] { new Guid("49dd254d-8905-48d4-88da-566c206e52e3"), new Guid("4661679f-6708-4d3f-8485-cb955379a111") });

            migrationBuilder.DeleteData(
                table: "AssetAbhaengigkeiten",
                keyColumns: new[] { "QuellAssetId", "ZielAssetId" },
                keyValues: new object[] { new Guid("4cdcc08a-c718-4555-b5c4-8567604d353c"), new Guid("d0ada40b-f601-4e46-adbc-0edfab104410") });

            migrationBuilder.DeleteData(
                table: "AssetAbhaengigkeiten",
                keyColumns: new[] { "QuellAssetId", "ZielAssetId" },
                keyValues: new object[] { new Guid("5436ea61-e06d-4400-80c3-4593ec10c696"), new Guid("844ccbbb-1f3e-426c-8ded-c3aa3bcfda05") });

            migrationBuilder.DeleteData(
                table: "AssetAbhaengigkeiten",
                keyColumns: new[] { "QuellAssetId", "ZielAssetId" },
                keyValues: new object[] { new Guid("68ec167c-a767-48a0-b9b8-2a9d50cb3a77"), new Guid("09f573ba-ac0a-4218-bb2b-1fea1179bc28") });

            migrationBuilder.DeleteData(
                table: "AssetAbhaengigkeiten",
                keyColumns: new[] { "QuellAssetId", "ZielAssetId" },
                keyValues: new object[] { new Guid("75d2a5ef-82b9-42ea-811c-e88f1278be34"), new Guid("e180a900-3897-4c36-a1c9-5b594b8c5117") });

            migrationBuilder.DeleteData(
                table: "AssetAbhaengigkeiten",
                keyColumns: new[] { "QuellAssetId", "ZielAssetId" },
                keyValues: new object[] { new Guid("8150e861-5e5a-4500-ac6f-e4fa6596229e"), new Guid("a952985e-3780-4487-8f6e-1ccdc24abb85") });

            migrationBuilder.DeleteData(
                table: "AssetAbhaengigkeiten",
                keyColumns: new[] { "QuellAssetId", "ZielAssetId" },
                keyValues: new object[] { new Guid("82dfb62a-67e0-4510-ae3a-bbf123dfe1b0"), new Guid("693d9392-6fd7-4dec-9c7d-bad9f4f6da19") });

            migrationBuilder.DeleteData(
                table: "AssetAbhaengigkeiten",
                keyColumns: new[] { "QuellAssetId", "ZielAssetId" },
                keyValues: new object[] { new Guid("82dfb62a-67e0-4510-ae3a-bbf123dfe1b0"), new Guid("c18b44f7-acd7-4ecc-9706-ecb1e246e21e") });

            migrationBuilder.DeleteData(
                table: "AssetAbhaengigkeiten",
                keyColumns: new[] { "QuellAssetId", "ZielAssetId" },
                keyValues: new object[] { new Guid("88b8c926-a509-4bac-b7bd-93f58cb361f2"), new Guid("cfe7aaab-d1fb-490d-8c60-d8f49b754974") });

            migrationBuilder.DeleteData(
                table: "AssetAbhaengigkeiten",
                keyColumns: new[] { "QuellAssetId", "ZielAssetId" },
                keyValues: new object[] { new Guid("94922ded-a3d7-4348-80eb-3fa4f7594bca"), new Guid("75d2a5ef-82b9-42ea-811c-e88f1278be34") });

            migrationBuilder.DeleteData(
                table: "AssetAbhaengigkeiten",
                keyColumns: new[] { "QuellAssetId", "ZielAssetId" },
                keyValues: new object[] { new Guid("97243e46-c5a5-4dec-bad7-c23d05eb9e71"), new Guid("cfe7aaab-d1fb-490d-8c60-d8f49b754974") });

            migrationBuilder.DeleteData(
                table: "AssetAbhaengigkeiten",
                keyColumns: new[] { "QuellAssetId", "ZielAssetId" },
                keyValues: new object[] { new Guid("99c4ff89-edef-4066-9cda-ae8158de6747"), new Guid("8fc6aeab-d527-4f8d-be52-4a184e4d300a") });

            migrationBuilder.DeleteData(
                table: "AssetAbhaengigkeiten",
                keyColumns: new[] { "QuellAssetId", "ZielAssetId" },
                keyValues: new object[] { new Guid("99c4ff89-edef-4066-9cda-ae8158de6747"), new Guid("9b7c9eae-437b-4d66-888c-fa5b312c9a55") });

            migrationBuilder.DeleteData(
                table: "AssetAbhaengigkeiten",
                keyColumns: new[] { "QuellAssetId", "ZielAssetId" },
                keyValues: new object[] { new Guid("99c4ff89-edef-4066-9cda-ae8158de6747"), new Guid("a952985e-3780-4487-8f6e-1ccdc24abb85") });

            migrationBuilder.DeleteData(
                table: "AssetAbhaengigkeiten",
                keyColumns: new[] { "QuellAssetId", "ZielAssetId" },
                keyValues: new object[] { new Guid("afec47c5-5a72-464c-bb24-75ce9fabcf95"), new Guid("49dd254d-8905-48d4-88da-566c206e52e3") });

            migrationBuilder.DeleteData(
                table: "AssetAbhaengigkeiten",
                keyColumns: new[] { "QuellAssetId", "ZielAssetId" },
                keyValues: new object[] { new Guid("b1580994-5afd-4191-981f-ad0261b9eef2"), new Guid("afec47c5-5a72-464c-bb24-75ce9fabcf95") });

            migrationBuilder.DeleteData(
                table: "AssetAbhaengigkeiten",
                keyColumns: new[] { "QuellAssetId", "ZielAssetId" },
                keyValues: new object[] { new Guid("b75edb44-199f-46a5-95c0-f7dd70da6dee"), new Guid("b1580994-5afd-4191-981f-ad0261b9eef2") });

            migrationBuilder.DeleteData(
                table: "AssetAbhaengigkeiten",
                keyColumns: new[] { "QuellAssetId", "ZielAssetId" },
                keyValues: new object[] { new Guid("cc1006a0-bc94-48a4-8f3b-e57b8be8b486"), new Guid("7d0c4037-803c-4c48-88dd-dbc767ead66b") });

            migrationBuilder.DeleteData(
                table: "AssetAbhaengigkeiten",
                keyColumns: new[] { "QuellAssetId", "ZielAssetId" },
                keyValues: new object[] { new Guid("cc1006a0-bc94-48a4-8f3b-e57b8be8b486"), new Guid("a8d80263-3659-4588-8184-3c4c24862d3a") });

            migrationBuilder.DeleteData(
                table: "AssetAbhaengigkeiten",
                keyColumns: new[] { "QuellAssetId", "ZielAssetId" },
                keyValues: new object[] { new Guid("cc1006a0-bc94-48a4-8f3b-e57b8be8b486"), new Guid("a952985e-3780-4487-8f6e-1ccdc24abb85") });

            migrationBuilder.DeleteData(
                table: "AssetAbhaengigkeiten",
                keyColumns: new[] { "QuellAssetId", "ZielAssetId" },
                keyValues: new object[] { new Guid("ccac2016-2c23-4595-b4e2-71062a486e61"), new Guid("4846ffa7-6aa3-49a0-90c5-96a76491b305") });

            migrationBuilder.DeleteData(
                table: "AssetAbhaengigkeiten",
                keyColumns: new[] { "QuellAssetId", "ZielAssetId" },
                keyValues: new object[] { new Guid("ccac2016-2c23-4595-b4e2-71062a486e61"), new Guid("cc1006a0-bc94-48a4-8f3b-e57b8be8b486") });

            migrationBuilder.DeleteData(
                table: "AssetAbhaengigkeiten",
                keyColumns: new[] { "QuellAssetId", "ZielAssetId" },
                keyValues: new object[] { new Guid("d061ffcf-40bf-4fc3-92b2-d23fc2241081"), new Guid("9b7c9eae-437b-4d66-888c-fa5b312c9a55") });

            migrationBuilder.DeleteData(
                table: "AssetAbhaengigkeiten",
                keyColumns: new[] { "QuellAssetId", "ZielAssetId" },
                keyValues: new object[] { new Guid("d061ffcf-40bf-4fc3-92b2-d23fc2241081"), new Guid("cc1006a0-bc94-48a4-8f3b-e57b8be8b486") });

            migrationBuilder.DeleteData(
                table: "AssetAbhaengigkeiten",
                keyColumns: new[] { "QuellAssetId", "ZielAssetId" },
                keyValues: new object[] { new Guid("e180a900-3897-4c36-a1c9-5b594b8c5117"), new Guid("0431d746-42fc-4371-903e-8165cfb52c36") });

            migrationBuilder.DeleteData(
                table: "AssetAbhaengigkeiten",
                keyColumns: new[] { "QuellAssetId", "ZielAssetId" },
                keyValues: new object[] { new Guid("e180a900-3897-4c36-a1c9-5b594b8c5117"), new Guid("97243e46-c5a5-4dec-bad7-c23d05eb9e71") });

            migrationBuilder.DeleteData(
                table: "AssetAbhaengigkeiten",
                keyColumns: new[] { "QuellAssetId", "ZielAssetId" },
                keyValues: new object[] { new Guid("e180a900-3897-4c36-a1c9-5b594b8c5117"), new Guid("c45d8030-d7d0-46be-be4b-325d692fefc3") });

            migrationBuilder.DeleteData(
                table: "AssetAbhaengigkeiten",
                keyColumns: new[] { "QuellAssetId", "ZielAssetId" },
                keyValues: new object[] { new Guid("e8ae6160-dd40-48c0-b2a5-5cb890d499ad"), new Guid("4cdcc08a-c718-4555-b5c4-8567604d353c") });

            migrationBuilder.DeleteData(
                table: "AssetAbhaengigkeiten",
                keyColumns: new[] { "QuellAssetId", "ZielAssetId" },
                keyValues: new object[] { new Guid("f5c13502-5921-4d13-9613-ef3d5ecd305c"), new Guid("d061ffcf-40bf-4fc3-92b2-d23fc2241081") });

            migrationBuilder.DeleteData(
                table: "AssetAbhaengigkeiten",
                keyColumns: new[] { "QuellAssetId", "ZielAssetId" },
                keyValues: new object[] { new Guid("fb0c1f89-e3c9-4d67-88f5-1734d557084c"), new Guid("5436ea61-e06d-4400-80c3-4593ec10c696") });

            migrationBuilder.DeleteData(
                table: "AssetAbhaengigkeiten",
                keyColumns: new[] { "QuellAssetId", "ZielAssetId" },
                keyValues: new object[] { new Guid("ffb0f251-347b-4be6-8eb8-2fbef01d8107"), new Guid("75d2a5ef-82b9-42ea-811c-e88f1278be34") });

            migrationBuilder.DeleteData(
                table: "SoftwareAssets",
                keyColumn: "Id",
                keyValue: new Guid("016814ab-3459-4aed-b5c1-2728b3b763f1"));

            migrationBuilder.DeleteData(
                table: "SoftwareAssets",
                keyColumn: "Id",
                keyValue: new Guid("105f33ae-03a2-4b85-a2bc-4bf8143b4919"));

            migrationBuilder.DeleteData(
                table: "SoftwareAssets",
                keyColumn: "Id",
                keyValue: new Guid("31382126-a2c0-4d69-84b5-751d57fef2de"));

            migrationBuilder.DeleteData(
                table: "SoftwareAssets",
                keyColumn: "Id",
                keyValue: new Guid("3b2ef621-2666-480a-8247-7826de4ae32b"));

            migrationBuilder.DeleteData(
                table: "SoftwareAssets",
                keyColumn: "Id",
                keyValue: new Guid("3c4d6f69-4a14-4125-a23b-45d030b036c9"));

            migrationBuilder.DeleteData(
                table: "SoftwareAssets",
                keyColumn: "Id",
                keyValue: new Guid("508f691b-0a4d-4fe4-8c85-84c9dff1fe38"));

            migrationBuilder.DeleteData(
                table: "SoftwareAssets",
                keyColumn: "Id",
                keyValue: new Guid("6c6e1280-9e5a-44c2-be3e-6608f48649e2"));

            migrationBuilder.DeleteData(
                table: "SoftwareAssets",
                keyColumn: "Id",
                keyValue: new Guid("70b98920-7e21-43a3-8d5d-97139a7f9274"));

            migrationBuilder.DeleteData(
                table: "SoftwareAssets",
                keyColumn: "Id",
                keyValue: new Guid("7894eec6-d8c6-41ef-bfd4-92a29e4170ef"));

            migrationBuilder.DeleteData(
                table: "SoftwareAssets",
                keyColumn: "Id",
                keyValue: new Guid("827a5e51-40c7-4b77-bb01-7699db3c1e56"));

            migrationBuilder.DeleteData(
                table: "SoftwareAssets",
                keyColumn: "Id",
                keyValue: new Guid("912fe96e-ebbf-4500-ba94-ae78615adb7b"));

            migrationBuilder.DeleteData(
                table: "SoftwareAssets",
                keyColumn: "Id",
                keyValue: new Guid("91444b98-89fc-42b4-b9e6-d159820b82db"));

            migrationBuilder.DeleteData(
                table: "SoftwareAssets",
                keyColumn: "Id",
                keyValue: new Guid("998dba8c-3ff5-478a-bc63-cc1fa3c8f381"));

            migrationBuilder.DeleteData(
                table: "SoftwareAssets",
                keyColumn: "Id",
                keyValue: new Guid("9e0efba5-e72d-4970-aba3-60be43e4e730"));

            migrationBuilder.DeleteData(
                table: "SoftwareAssets",
                keyColumn: "Id",
                keyValue: new Guid("aa71ad12-82c7-4de3-aacf-e366ffb0d771"));

            migrationBuilder.DeleteData(
                table: "SoftwareAssets",
                keyColumn: "Id",
                keyValue: new Guid("ba18af7a-75b7-459b-9aca-df152a52ae93"));

            migrationBuilder.DeleteData(
                table: "SoftwareAssets",
                keyColumn: "Id",
                keyValue: new Guid("c747b8c0-c335-4d52-ace8-cf56a1012372"));

            migrationBuilder.DeleteData(
                table: "SoftwareAssets",
                keyColumn: "Id",
                keyValue: new Guid("daf6085e-93fc-455f-9b38-4643922e9af0"));

            migrationBuilder.DeleteData(
                table: "SoftwareAssets",
                keyColumn: "Id",
                keyValue: new Guid("fd800f8c-bd2c-4586-8445-c03b7380b8c2"));

            migrationBuilder.DeleteData(
                table: "SoftwareAssets",
                keyColumn: "Id",
                keyValue: new Guid("01fd41e9-f98f-4f47-a279-52dfc3ff1ffd"));

            migrationBuilder.DeleteData(
                table: "SoftwareAssets",
                keyColumn: "Id",
                keyValue: new Guid("0431d746-42fc-4371-903e-8165cfb52c36"));

            migrationBuilder.DeleteData(
                table: "SoftwareAssets",
                keyColumn: "Id",
                keyValue: new Guid("09f573ba-ac0a-4218-bb2b-1fea1179bc28"));

            migrationBuilder.DeleteData(
                table: "SoftwareAssets",
                keyColumn: "Id",
                keyValue: new Guid("2725022c-c1e6-4bbb-abc7-35c73041c03f"));

            migrationBuilder.DeleteData(
                table: "SoftwareAssets",
                keyColumn: "Id",
                keyValue: new Guid("2ff5e0db-3587-43cb-94c7-fa4fe9951efd"));

            migrationBuilder.DeleteData(
                table: "SoftwareAssets",
                keyColumn: "Id",
                keyValue: new Guid("38c78e89-f4e9-4ee1-a74f-989555069821"));

            migrationBuilder.DeleteData(
                table: "SoftwareAssets",
                keyColumn: "Id",
                keyValue: new Guid("3959039a-8c45-4f98-aee3-299b30669e37"));

            migrationBuilder.DeleteData(
                table: "SoftwareAssets",
                keyColumn: "Id",
                keyValue: new Guid("3acd84ff-6371-42f0-bf01-43f949868508"));

            migrationBuilder.DeleteData(
                table: "SoftwareAssets",
                keyColumn: "Id",
                keyValue: new Guid("448cae81-8cf7-4b58-8a14-cc313d04a0d5"));

            migrationBuilder.DeleteData(
                table: "SoftwareAssets",
                keyColumn: "Id",
                keyValue: new Guid("44ccde4e-77d9-4b91-aed7-e5b630882115"));

            migrationBuilder.DeleteData(
                table: "SoftwareAssets",
                keyColumn: "Id",
                keyValue: new Guid("4661679f-6708-4d3f-8485-cb955379a111"));

            migrationBuilder.DeleteData(
                table: "SoftwareAssets",
                keyColumn: "Id",
                keyValue: new Guid("4846ffa7-6aa3-49a0-90c5-96a76491b305"));

            migrationBuilder.DeleteData(
                table: "SoftwareAssets",
                keyColumn: "Id",
                keyValue: new Guid("49dd254d-8905-48d4-88da-566c206e52e3"));

            migrationBuilder.DeleteData(
                table: "SoftwareAssets",
                keyColumn: "Id",
                keyValue: new Guid("4cdcc08a-c718-4555-b5c4-8567604d353c"));

            migrationBuilder.DeleteData(
                table: "SoftwareAssets",
                keyColumn: "Id",
                keyValue: new Guid("5436ea61-e06d-4400-80c3-4593ec10c696"));

            migrationBuilder.DeleteData(
                table: "SoftwareAssets",
                keyColumn: "Id",
                keyValue: new Guid("68ec167c-a767-48a0-b9b8-2a9d50cb3a77"));

            migrationBuilder.DeleteData(
                table: "SoftwareAssets",
                keyColumn: "Id",
                keyValue: new Guid("693d9392-6fd7-4dec-9c7d-bad9f4f6da19"));

            migrationBuilder.DeleteData(
                table: "SoftwareAssets",
                keyColumn: "Id",
                keyValue: new Guid("75d2a5ef-82b9-42ea-811c-e88f1278be34"));

            migrationBuilder.DeleteData(
                table: "SoftwareAssets",
                keyColumn: "Id",
                keyValue: new Guid("7d0c4037-803c-4c48-88dd-dbc767ead66b"));

            migrationBuilder.DeleteData(
                table: "SoftwareAssets",
                keyColumn: "Id",
                keyValue: new Guid("8150e861-5e5a-4500-ac6f-e4fa6596229e"));

            migrationBuilder.DeleteData(
                table: "SoftwareAssets",
                keyColumn: "Id",
                keyValue: new Guid("82dfb62a-67e0-4510-ae3a-bbf123dfe1b0"));

            migrationBuilder.DeleteData(
                table: "SoftwareAssets",
                keyColumn: "Id",
                keyValue: new Guid("844ccbbb-1f3e-426c-8ded-c3aa3bcfda05"));

            migrationBuilder.DeleteData(
                table: "SoftwareAssets",
                keyColumn: "Id",
                keyValue: new Guid("88b8c926-a509-4bac-b7bd-93f58cb361f2"));

            migrationBuilder.DeleteData(
                table: "SoftwareAssets",
                keyColumn: "Id",
                keyValue: new Guid("8fc6aeab-d527-4f8d-be52-4a184e4d300a"));

            migrationBuilder.DeleteData(
                table: "SoftwareAssets",
                keyColumn: "Id",
                keyValue: new Guid("94922ded-a3d7-4348-80eb-3fa4f7594bca"));

            migrationBuilder.DeleteData(
                table: "SoftwareAssets",
                keyColumn: "Id",
                keyValue: new Guid("97243e46-c5a5-4dec-bad7-c23d05eb9e71"));

            migrationBuilder.DeleteData(
                table: "SoftwareAssets",
                keyColumn: "Id",
                keyValue: new Guid("99c4ff89-edef-4066-9cda-ae8158de6747"));

            migrationBuilder.DeleteData(
                table: "SoftwareAssets",
                keyColumn: "Id",
                keyValue: new Guid("9b7c9eae-437b-4d66-888c-fa5b312c9a55"));

            migrationBuilder.DeleteData(
                table: "SoftwareAssets",
                keyColumn: "Id",
                keyValue: new Guid("a8d80263-3659-4588-8184-3c4c24862d3a"));

            migrationBuilder.DeleteData(
                table: "SoftwareAssets",
                keyColumn: "Id",
                keyValue: new Guid("a952985e-3780-4487-8f6e-1ccdc24abb85"));

            migrationBuilder.DeleteData(
                table: "SoftwareAssets",
                keyColumn: "Id",
                keyValue: new Guid("aa640755-c5b0-42e7-a723-43c35e021913"));

            migrationBuilder.DeleteData(
                table: "SoftwareAssets",
                keyColumn: "Id",
                keyValue: new Guid("afec47c5-5a72-464c-bb24-75ce9fabcf95"));

            migrationBuilder.DeleteData(
                table: "SoftwareAssets",
                keyColumn: "Id",
                keyValue: new Guid("b1580994-5afd-4191-981f-ad0261b9eef2"));

            migrationBuilder.DeleteData(
                table: "SoftwareAssets",
                keyColumn: "Id",
                keyValue: new Guid("b75edb44-199f-46a5-95c0-f7dd70da6dee"));

            migrationBuilder.DeleteData(
                table: "SoftwareAssets",
                keyColumn: "Id",
                keyValue: new Guid("c18b44f7-acd7-4ecc-9706-ecb1e246e21e"));

            migrationBuilder.DeleteData(
                table: "SoftwareAssets",
                keyColumn: "Id",
                keyValue: new Guid("c45d8030-d7d0-46be-be4b-325d692fefc3"));

            migrationBuilder.DeleteData(
                table: "SoftwareAssets",
                keyColumn: "Id",
                keyValue: new Guid("cc1006a0-bc94-48a4-8f3b-e57b8be8b486"));

            migrationBuilder.DeleteData(
                table: "SoftwareAssets",
                keyColumn: "Id",
                keyValue: new Guid("ccac2016-2c23-4595-b4e2-71062a486e61"));

            migrationBuilder.DeleteData(
                table: "SoftwareAssets",
                keyColumn: "Id",
                keyValue: new Guid("cfe7aaab-d1fb-490d-8c60-d8f49b754974"));

            migrationBuilder.DeleteData(
                table: "SoftwareAssets",
                keyColumn: "Id",
                keyValue: new Guid("d061ffcf-40bf-4fc3-92b2-d23fc2241081"));

            migrationBuilder.DeleteData(
                table: "SoftwareAssets",
                keyColumn: "Id",
                keyValue: new Guid("d0ada40b-f601-4e46-adbc-0edfab104410"));

            migrationBuilder.DeleteData(
                table: "SoftwareAssets",
                keyColumn: "Id",
                keyValue: new Guid("e180a900-3897-4c36-a1c9-5b594b8c5117"));

            migrationBuilder.DeleteData(
                table: "SoftwareAssets",
                keyColumn: "Id",
                keyValue: new Guid("e8ae6160-dd40-48c0-b2a5-5cb890d499ad"));

            migrationBuilder.DeleteData(
                table: "SoftwareAssets",
                keyColumn: "Id",
                keyValue: new Guid("f5c13502-5921-4d13-9613-ef3d5ecd305c"));

            migrationBuilder.DeleteData(
                table: "SoftwareAssets",
                keyColumn: "Id",
                keyValue: new Guid("fb0c1f89-e3c9-4d67-88f5-1734d557084c"));

            migrationBuilder.DeleteData(
                table: "SoftwareAssets",
                keyColumn: "Id",
                keyValue: new Guid("ffb0f251-347b-4be6-8eb8-2fbef01d8107"));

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
    }
}
