using DreiF.ImpactAnalyzer.Api.Domain.Common;
using DreiF.ImpactAnalyzer.Api.Domain.Entities;
using DreiF.ImpactAnalyzer.Api.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace DreiF.ImpactAnalyzer.Api.Infrastructure.Data.DbContext;

public class ImpactAnalyzerDbContext : Microsoft.EntityFrameworkCore.DbContext
{
    public ImpactAnalyzerDbContext(DbContextOptions<ImpactAnalyzerDbContext> options) : base(options)
    {
    }

    public DbSet<SoftwareAsset> SoftwareAssets { get; set; }
    public DbSet<AssetAbhaengigkeit> AssetAbhaengigkeiten { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        // Cấu hình bảng SoftwareAssets
        modelBuilder.Entity<SoftwareAsset>(entity =>
        {
            // -- Primary Key -- //
            entity.HasKey(e => e.Id);

            // -- Check Constraints cho trường hợp BetroffeneNutzerZahl không được âm -- //
            entity.ToTable(t =>
                t.HasCheckConstraint("CK_SoftwareAsset_NutzerZahl_Positive", "[BetroffeneNutzerZahl] >= 0"));
            // -- Tên không được rỗng hoặc trùng -- //
            // -- Định danh -- //
            entity.Property(e => e.Bezeichnung)
                .IsRequired()
                .HasMaxLength(255);
            entity.HasIndex(e => e.Bezeichnung)
                .IsUnique()
                .HasDatabaseName("IDX_SoftwareAsset_Bezeichnung");
            entity.Property(e => e.TechnischerPfad)
                .IsRequired()
                .HasMaxLength(255);

            // -- Liên hệ & trách nhiệm -- //
            entity.Property(e => e.Verantwortlicher)
                .IsRequired()
                .HasMaxLength(100);
            entity.Property(e => e.VerantwortlicherEmail)
                .IsRequired()
                .HasMaxLength(150);
            entity.Property(e => e.SystemGruppe)
                .HasMaxLength(100);

            // -- Business Impact -- //
            entity.Property(e => e.BetroffeneNutzerZahl)
                .IsRequired()
                .HasDefaultValue(0);
            entity.Property(e => e.Kundensegment)
                .HasMaxLength(100);

            // Đánh giá & tài liệu
            entity.Property(e => e.Kritikalitaet)
                .IsRequired()
                .HasDefaultValue(AssetKritikalitaet.Mittel)
                .HasSentinel((AssetKritikalitaet)0);
            entity.Property(e => e.DokumentationsLink)
                .HasMaxLength(500);
        });

        // Cấu hình bảng quan hệ (AssetAbhaengigkeit)
        modelBuilder.Entity<AssetAbhaengigkeit>(entity =>
        {
            // -- khóa chính kép -- //
            entity.HasKey(a => new { a.QuellAssetId, a.ZielAssetId });

            // -- Cấm tự tham chiếu (Check Constraint A gọi A)
            entity.ToTable(t =>
                t.HasCheckConstraint("CK_AssetAbhaengigkeit_NoSelfReference", "[QuellAssetId] <> [ZielAssetId]"));

            // -- Hướng đi ra (A -> B): 1 AssetsAbhangigkeit chỉ thuộc duy nhất 1 thằng cha là QuellAsset và thằng cha QuellAsset có thể gọi nhiều Abhangigkeit (tức gọi nhiều Assets khác) -- //
            entity.HasOne(a => a.QuellAsset)
                .WithMany(s => s.AusgehendeAbhaengigkeiten)
                .HasForeignKey(a => a.QuellAssetId)
                .OnDelete(DeleteBehavior.Restrict);

            // -- Hướng đi vào (B <- A): 1 AssetAbhaengigkeit chỉ trỏ về duy nhất 1 thằng cha là ZielAsset và thằng cha ZielAsset cũng có thể có 1 bầy con AssetAbhaengigkeit đâm vào -- //
            entity.HasOne(a => a.ZielAsset)
                .WithMany(s => s.EingehendeAbhaengigkeiten)
                .HasForeignKey(a => a.ZielAssetId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.Property(e => e.Nutzungskontext)
                .HasMaxLength(500);
            entity.Property(e => e.IstKritisch)
                .IsRequired()
                .HasDefaultValue(false);
        });

        // == SEED DATA == //
        // 1. Định nghĩa sẵn 15 GUID để tái sử dụng
        var idAd = Guid.NewGuid(); // Active Directory
        var idDbEAkte = Guid.NewGuid(); // DB Lưu trữ hồ sơ chính
        var idDbCache = Guid.NewGuid(); // Redis Cache cho tìm kiếm
        var idApiAkten = Guid.NewGuid(); // Core API xử lý hồ sơ
        var idApiInstitut = Guid.NewGuid(); // Gateway kết nối viện kỹ thuật
        var idServiceSignatur = Guid.NewGuid(); // Dịch vụ Ký số điện tử
        var idDllAz = Guid.NewGuid(); // DLL Validate Aktenzeichen
        var idWebSachbearbeiter = Guid.NewGuid(); // Web cho chuyên viên xử lý
        var idWebInstitut = Guid.NewGuid(); // Extranet cho người của Viện
        var idWebPortal = Guid.NewGuid(); // Cổng nộp hồ sơ công cộng
        var idWorkerOcr = Guid.NewGuid(); // Worker quét OCR tài liệu PDF
        var idJobArchiv = Guid.NewGuid(); // Batch lưu trữ dài hạn
        var idJobStatus = Guid.NewGuid(); // Batch cập nhật trạng thái
        var idDbArchiv = Guid.NewGuid(); // DB Lưu trữ lạnh (Cold Storage)
        var idScriptAudit = Guid.NewGuid(); // Script xuất log kiểm toán

        var now = DateTime.UtcNow;

        // 2. Insert 15 SoftwareAssets (Dùng Anonymous Object để ép ID cố định)
        // 2. Insert 15 SoftwareAssets
        modelBuilder.Entity<SoftwareAsset>().HasData(
            // --- TẦNG INFRASTRUCTURE ---
            new
            {
                Id = idAd, Bezeichnung = "Behörden AD Service", Typ = AssetTyp.Infrastructure, Status = (AssetStatus)1,
                Kritikalitaet = AssetKritikalitaet.Hoch, BetroffeneNutzerZahl = 800, SystemGruppe = "Identity",
                TechnischerPfad = "auth.dreif.local", Verantwortlicher = "IT-Sec",
                VerantwortlicherEmail = "sec@dreif.de", CreatedAt = now, Kundensegment = "Internal",
                DokumentationsLink = "", IsDeleted = false // <-- Thêm ở đây
            },
            new
            {
                Id = idDbEAkte, Bezeichnung = "E-Akte Hauptdatenbank", Typ = AssetTyp.DB, Status = (AssetStatus)1,
                Kritikalitaet = AssetKritikalitaet.Hoch, BetroffeneNutzerZahl = 25000, SystemGruppe = "Data",
                TechnischerPfad = "db-eakte.dreif.local", Verantwortlicher = "DBA",
                VerantwortlicherEmail = "dba@dreif.de", CreatedAt = now, Kundensegment = "Core",
                DokumentationsLink = "", IsDeleted = false
            },
            new
            {
                Id = idDbArchiv, Bezeichnung = "Langzeitarchiv (TR-03125)", Typ = AssetTyp.DB, Status = (AssetStatus)1,
                Kritikalitaet = AssetKritikalitaet.Hoch, BetroffeneNutzerZahl = 0, SystemGruppe = "Data",
                TechnischerPfad = "archiv.dreif.local", Verantwortlicher = "Compliance",
                VerantwortlicherEmail = "comp@dreif.de", CreatedAt = now, Kundensegment = "Compliance",
                DokumentationsLink = "", IsDeleted = false
            },
            new
            {
                Id = idDbCache, Bezeichnung = "ElasticSearch Index", Typ = AssetTyp.DB, Status = (AssetStatus)1,
                Kritikalitaet = AssetKritikalitaet.Mittel, BetroffeneNutzerZahl = 0, SystemGruppe = "Data",
                TechnischerPfad = "elastic.dreif.local", Verantwortlicher = "DBA",
                VerantwortlicherEmail = "dba@dreif.de", CreatedAt = now, Kundensegment = "Internal",
                DokumentationsLink = "", IsDeleted = false
            },

            // --- TẦNG SERVICE/API/DLL ---
            new
            {
                Id = idApiAkten, Bezeichnung = "E-Akte Core REST-API", Typ = AssetTyp.API, Status = (AssetStatus)1,
                Kritikalitaet = AssetKritikalitaet.Hoch, BetroffeneNutzerZahl = 10000, SystemGruppe = "Business Logic",
                TechnischerPfad = "/api/v2/akten", Verantwortlicher = "Core-Team",
                VerantwortlicherEmail = "core@dreif.de", CreatedAt = now, Kundensegment = "Core",
                DokumentationsLink = "", IsDeleted = false
            },
            new
            {
                Id = idApiInstitut, Bezeichnung = "Technik-Institut B2B Gateway", Typ = AssetTyp.API,
                Status = (AssetStatus)1, Kritikalitaet = AssetKritikalitaet.Hoch, BetroffeneNutzerZahl = 500,
                SystemGruppe = "Integration", TechnischerPfad = "/api/institut", Verantwortlicher = "Integration-Team",
                VerantwortlicherEmail = "int@dreif.de", CreatedAt = now, Kundensegment = "B2B",
                DokumentationsLink = "", IsDeleted = false
            },
            new
            {
                Id = idServiceSignatur, Bezeichnung = "Digitale Signatur Service", Typ = AssetTyp.API,
                Status = (AssetStatus)1, Kritikalitaet = AssetKritikalitaet.Hoch, BetroffeneNutzerZahl = 8000,
                SystemGruppe = "Security", TechnischerPfad = "/api/sign", Verantwortlicher = "IT-Sec",
                VerantwortlicherEmail = "sec@dreif.de", CreatedAt = now, Kundensegment = "Security",
                DokumentationsLink = "", IsDeleted = false
            },
            new
            {
                Id = idDllAz, Bezeichnung = "DreiF.Aktenzeichen.Parser.dll", Typ = AssetTyp.DLL,
                Status = (AssetStatus)1, Kritikalitaet = AssetKritikalitaet.Mittel, BetroffeneNutzerZahl = 0,
                SystemGruppe = "Shared", TechnischerPfad = "nuget/Aktenzeichen", Verantwortlicher = "Core-Team",
                VerantwortlicherEmail = "core@dreif.de", CreatedAt = now, Kundensegment = "Dev",
                DokumentationsLink = "", IsDeleted = false
            },

            // --- TẦNG FRONTEND / WEB APP ---
            new
            {
                Id = idWebSachbearbeiter, Bezeichnung = "Sachbearbeiter-Client", Typ = AssetTyp.Web,
                Status = (AssetStatus)1, Kritikalitaet = AssetKritikalitaet.Hoch, BetroffeneNutzerZahl = 800,
                SystemGruppe = "Frontend", TechnischerPfad = "client.dreif.de", Verantwortlicher = "Web-Team",
                VerantwortlicherEmail = "web@dreif.de", CreatedAt = now, Kundensegment = "Gov-Staff",
                DokumentationsLink = "", IsDeleted = false
            },
            new
            {
                Id = idWebInstitut, Bezeichnung = "Instituts-Extranet", Typ = AssetTyp.Web, Status = (AssetStatus)1,
                Kritikalitaet = AssetKritikalitaet.Hoch, BetroffeneNutzerZahl = 500, SystemGruppe = "Frontend",
                TechnischerPfad = "extranet.dreif.de", Verantwortlicher = "Web-Team",
                VerantwortlicherEmail = "web@dreif.de", CreatedAt = now, Kundensegment = "B2B",
                DokumentationsLink = "", IsDeleted = false
            },
            new
            {
                Id = idWebPortal, Bezeichnung = "Bürger-Antragsportal", Typ = AssetTyp.Web, Status = (AssetStatus)1,
                Kritikalitaet = AssetKritikalitaet.Mittel, BetroffeneNutzerZahl = 25000, SystemGruppe = "Frontend",
                TechnischerPfad = "portal.dreif.de", Verantwortlicher = "Web-Team",
                VerantwortlicherEmail = "web@dreif.de", CreatedAt = now, Kundensegment = "Public",
                DokumentationsLink = "", IsDeleted = false
            },

            // --- TẦNG BACKGROUND JOB / WORKER ---
            new
            {
                Id = idWorkerOcr, Bezeichnung = "Dokumenten-OCR-Worker", Typ = AssetTyp.BatchLauf,
                Status = (AssetStatus)1, Kritikalitaet = AssetKritikalitaet.Mittel, BetroffeneNutzerZahl = 0,
                SystemGruppe = "Processing", TechnischerPfad = "worker/ocr", Verantwortlicher = "AI-Team",
                VerantwortlicherEmail = "ai@dreif.de", CreatedAt = now, Kundensegment = "Internal",
                DokumentationsLink = "", IsDeleted = false
            },
            new
            {
                Id = idJobArchiv, Bezeichnung = "Langzeit-Archivierung Job", Typ = AssetTyp.BatchLauf,
                Status = (AssetStatus)1, Kritikalitaet = AssetKritikalitaet.Hoch, BetroffeneNutzerZahl = 0,
                SystemGruppe = "Automation", TechnischerPfad = "cron/archiv", Verantwortlicher = "Compliance",
                VerantwortlicherEmail = "comp@dreif.de", CreatedAt = now, Kundensegment = "Compliance",
                DokumentationsLink = "", IsDeleted = false
            },
            new
            {
                Id = idJobStatus, Bezeichnung = "Akten-Status Sync Job", Typ = AssetTyp.BatchLauf,
                Status = (AssetStatus)1, Kritikalitaet = AssetKritikalitaet.Mittel, BetroffeneNutzerZahl = 0,
                SystemGruppe = "Automation", TechnischerPfad = "cron/status", Verantwortlicher = "Core-Team",
                VerantwortlicherEmail = "core@dreif.de", CreatedAt = now, Kundensegment = "Internal",
                DokumentationsLink = "", IsDeleted = false
            },
            new
            {
                Id = idScriptAudit, Bezeichnung = "Audit-Log Exporter", Typ = AssetTyp.Script, Status = (AssetStatus)1,
                Kritikalitaet = AssetKritikalitaet.Niedrig, BetroffeneNutzerZahl = 0, SystemGruppe = "Security",
                TechnischerPfad = "ps/audit.ps1", Verantwortlicher = "IT-Sec", VerantwortlicherEmail = "sec@dreif.de",
                CreatedAt = now, Kundensegment = "Audit", DokumentationsLink = "", IsDeleted = false
            }
        );

        // 3. Insert Quan hệ (E-Akte Dependency Graph)
        // 3. Insert Quan hệ
        modelBuilder.Entity<AssetAbhaengigkeit>().HasData(
            new
            {
                QuellAssetId = idApiAkten, ZielAssetId = idDbEAkte, Nutzungskontext = "Đọc/Ghi dữ liệu hồ sơ chính",
                IstKritisch = true, CreatedAt = now, IsDeleted = false
            },
            new
            {
                QuellAssetId = idApiAkten, ZielAssetId = idDbCache,
                Nutzungskontext = "Tìm kiếm hồ sơ nhanh qua Elastic", IstKritisch = false, CreatedAt = now,
                IsDeleted = false
            },
            new
            {
                QuellAssetId = idApiAkten, ZielAssetId = idDllAz, Nutzungskontext = "Validate định dạng Aktenzeichen",
                IstKritisch = true, CreatedAt = now, IsDeleted = false
            },
            new
            {
                QuellAssetId = idApiInstitut, ZielAssetId = idApiAkten,
                Nutzungskontext = "Chuyển tiếp yêu cầu từ Viện kỹ thuật vào Core", IstKritisch = true, CreatedAt = now,
                IsDeleted = false
            },
            new
            {
                QuellAssetId = idApiInstitut, ZielAssetId = idServiceSignatur,
                Nutzungskontext = "Ký số biên bản cấp phép kỹ thuật", IstKritisch = true, CreatedAt = now,
                IsDeleted = false
            },
            new
            {
                QuellAssetId = idWebSachbearbeiter, ZielAssetId = idApiAkten,
                Nutzungskontext = "Chuyên viên tra cứu và duyệt hồ sơ", IstKritisch = true, CreatedAt = now,
                IsDeleted = false
            },
            new
            {
                QuellAssetId = idWebSachbearbeiter, ZielAssetId = idAd, Nutzungskontext = "Xác thực SSO của cơ quan",
                IstKritisch = true, CreatedAt = now, IsDeleted = false
            },
            new
            {
                QuellAssetId = idWebInstitut, ZielAssetId = idApiInstitut,
                Nutzungskontext = "Cán bộ Viện tải hồ sơ kỹ thuật về xem", IstKritisch = true, CreatedAt = now,
                IsDeleted = false
            },
            new
            {
                QuellAssetId = idWebPortal, ZielAssetId = idApiAkten,
                Nutzungskontext = "Người dân/doanh nghiệp nộp hồ sơ mới", IstKritisch = true, CreatedAt = now,
                IsDeleted = false
            },
            new
            {
                QuellAssetId = idWorkerOcr, ZielAssetId = idDbEAkte,
                Nutzungskontext = "Lấy file PDF quét chữ và lưu text lại vào DB", IstKritisch = false, CreatedAt = now,
                IsDeleted = false
            },
            new
            {
                QuellAssetId = idJobArchiv, ZielAssetId = idDbEAkte,
                Nutzungskontext = "Đọc các hồ sơ đã đóng (geschlossen)", IstKritisch = true, CreatedAt = now,
                IsDeleted = false
            },
            new
            {
                QuellAssetId = idJobArchiv, ZielAssetId = idDbArchiv,
                Nutzungskontext = "Lưu hồ sơ vào kho lưu trữ lạnh 10 năm", IstKritisch = true, CreatedAt = now,
                IsDeleted = false
            },
            new
            {
                QuellAssetId = idJobArchiv, ZielAssetId = idServiceSignatur,
                Nutzungskontext = "Đóng dấu thời gian (Time-stamp) trước khi lưu trữ", IstKritisch = true,
                CreatedAt = now, IsDeleted = false
            },
            new
            {
                QuellAssetId = idScriptAudit, ZielAssetId = idDbEAkte,
                Nutzungskontext = "Trích xuất nhật ký truy cập hồ sơ mật", IstKritisch = false, CreatedAt = now,
                IsDeleted = false
            }
        );
        // -- Ép EF Core tự động bỏ qua những thằng IsDeleted = true -- //
        modelBuilder.Entity<SoftwareAsset>().HasQueryFilter(s => !s.IsDeleted);
        SeedArrchitectureTestData(modelBuilder);
    }

    private void SeedArrchitectureTestData(ModelBuilder modelBuilder)
    {
        var now = DateTime.UtcNow;
        var a01 = Guid.NewGuid();
        var a02 = Guid.NewGuid();
        var a03 = Guid.NewGuid();
        var a04 = Guid.NewGuid();
        var a05 = Guid.NewGuid();
        var a06 = Guid.NewGuid();
        var a07 = Guid.NewGuid();
        var a08 = Guid.NewGuid();
        var a09 = Guid.NewGuid();
        var a10 = Guid.NewGuid();
        var a11 = Guid.NewGuid();
        var a12 = Guid.NewGuid();
        var a13 = Guid.NewGuid();
        var a14 = Guid.NewGuid();
        var a15 = Guid.NewGuid();
        var a16 = Guid.NewGuid();
        var a17 = Guid.NewGuid();
        var a18 = Guid.NewGuid();
        var a19 = Guid.NewGuid();
        var a20 = Guid.NewGuid();
        var a21 = Guid.NewGuid();
        var a22 = Guid.NewGuid();
        var a23 = Guid.NewGuid();
        var a24 = Guid.NewGuid();
        var a25 = Guid.NewGuid();
        var a26 = Guid.NewGuid();
        var a27 = Guid.NewGuid();
        var a28 = Guid.NewGuid();
        var a29 = Guid.NewGuid();
        var a30 = Guid.NewGuid();
        var a31 = Guid.NewGuid();
        var a32 = Guid.NewGuid();
        var a33 = Guid.NewGuid();
        var a34 = Guid.NewGuid();
        var a35 = Guid.NewGuid();
        var a36 = Guid.NewGuid();
        var a37 = Guid.NewGuid();
        var a38 = Guid.NewGuid();
        var a39 = Guid.NewGuid();
        var a40 = Guid.NewGuid();
        var a41 = Guid.NewGuid();
        var a42 = Guid.NewGuid();
        var a43 = Guid.NewGuid();
        var a44 = Guid.NewGuid();
        var a45 = Guid.NewGuid();
        var a46 = Guid.NewGuid();
        var a47 = Guid.NewGuid();
        var a48 = Guid.NewGuid();
        var a49 = Guid.NewGuid();
        var a50 = Guid.NewGuid();

        // 1. INSERT 50 ASSETS
        modelBuilder.Entity<SoftwareAsset>().HasData(
            // === NHÓM 1: External Gateways & Federal Standards ===
            new
            {
                Id = a01, Bezeichnung = "Gateway.BundID.Auth", Typ = AssetTyp.API, Status = (AssetStatus)1,
                Kritikalitaet = AssetKritikalitaet.Kritisch, BetroffeneNutzerZahl = 100000, SystemGruppe = "External",
                TechnischerPfad = "ext/bund-id", Verantwortlicher = "Bund", VerantwortlicherEmail = "info@bund.de",
                CreatedAt = now, Kundensegment = "Bürger", DokumentationsLink = "", IsDeleted = false
            },
            new
            {
                Id = a02, Bezeichnung = "Gateway.XBau.Ingress", Typ = AssetTyp.API, Status = (AssetStatus)1,
                Kritikalitaet = AssetKritikalitaet.Kritisch, BetroffeneNutzerZahl = 50000, SystemGruppe = "External",
                TechnischerPfad = "ext/xbau-in", Verantwortlicher = "Integration",
                VerantwortlicherEmail = "int@dreif.de", CreatedAt = now, Kundensegment = "B2B", DokumentationsLink = "",
                IsDeleted = false
            },
            new
            {
                Id = a03, Bezeichnung = "Gateway.DIBt.Registry", Typ = AssetTyp.DLL, Status = (AssetStatus)1,
                Kritikalitaet = AssetKritikalitaet.Mittel, BetroffeneNutzerZahl = 1000, SystemGruppe = "External",
                TechnischerPfad = "ext/dibt", Verantwortlicher = "Gov", VerantwortlicherEmail = "gov@bund.de",
                CreatedAt = now, Kundensegment = "System", DokumentationsLink = "", IsDeleted = false
            },
            new
            {
                Id = a04, Bezeichnung = "External.FitConnect.Router", Typ = AssetTyp.API, Status = (AssetStatus)1,
                Kritikalitaet = AssetKritikalitaet.Hoch, BetroffeneNutzerZahl = 20000, SystemGruppe = "External",
                TechnischerPfad = "ext/fit-connect", Verantwortlicher = "Router-Team",
                VerantwortlicherEmail = "router@dreif.de", CreatedAt = now, Kundensegment = "System",
                DokumentationsLink = "", IsDeleted = false
            },
            new
            {
                Id = a05, Bezeichnung = "External.DVDV.Service", Typ = AssetTyp.DLL, Status = (AssetStatus)1,
                Kritikalitaet = AssetKritikalitaet.Mittel, BetroffeneNutzerZahl = 5000, SystemGruppe = "External",
                TechnischerPfad = "ext/dvdv", Verantwortlicher = "Router-Team",
                VerantwortlicherEmail = "router@dreif.de", CreatedAt = now, Kundensegment = "System",
                DokumentationsLink = "", IsDeleted = false
            },
            new
            {
                Id = a06, Bezeichnung = "Standard.XBau.Baugenehmigung", Typ = AssetTyp.DLL,
                Status = (AssetStatus)1, Kritikalitaet = AssetKritikalitaet.Hoch, BetroffeneNutzerZahl = 0,
                SystemGruppe = "Standard", TechnischerPfad = "xsd/baugenehmigung", Verantwortlicher = "Architektur",
                VerantwortlicherEmail = "arch@dreif.de", CreatedAt = now, Kundensegment = "Internal",
                DokumentationsLink = "", IsDeleted = false
            },
            new
            {
                Id = a07, Bezeichnung = "Standard.XBau.Bauvorbescheid", Typ = AssetTyp.DLL,
                Status = (AssetStatus)1, Kritikalitaet = AssetKritikalitaet.Hoch, BetroffeneNutzerZahl = 0,
                SystemGruppe = "Standard", TechnischerPfad = "xsd/bauvorbescheid", Verantwortlicher = "Architektur",
                VerantwortlicherEmail = "arch@dreif.de", CreatedAt = now, Kundensegment = "Internal",
                DokumentationsLink = "", IsDeleted = false
            },
            new
            {
                Id = a08, Bezeichnung = "Standard.XBau.Absteckung", Typ = AssetTyp.DLL, Status = (AssetStatus)1,
                Kritikalitaet = AssetKritikalitaet.Mittel, BetroffeneNutzerZahl = 0, SystemGruppe = "Standard",
                TechnischerPfad = "xsd/absteckung", Verantwortlicher = "Architektur",
                VerantwortlicherEmail = "arch@dreif.de", CreatedAt = now, Kundensegment = "Internal",
                DokumentationsLink = "", IsDeleted = false
            },
            new
            {
                Id = a09, Bezeichnung = "Standard.XInneres.Meldedaten", Typ = AssetTyp.DLL,
                Status = (AssetStatus)1, Kritikalitaet = AssetKritikalitaet.Mittel, BetroffeneNutzerZahl = 0,
                SystemGruppe = "Standard", TechnischerPfad = "xsd/meldedaten", Verantwortlicher = "Architektur",
                VerantwortlicherEmail = "arch@dreif.de", CreatedAt = now, Kundensegment = "Internal",
                DokumentationsLink = "", IsDeleted = false
            },

            // === NHÓM 2: Core Engine & Shared Infrastructure ===
            new
            {
                Id = a10, Bezeichnung = "Infrastructure.Shared.DataStore", Typ = AssetTyp.DB,
                Status = (AssetStatus)1, Kritikalitaet = AssetKritikalitaet.Kritisch, BetroffeneNutzerZahl = 100000,
                SystemGruppe = "Infrastructure", TechnischerPfad = "db/shared", Verantwortlicher = "DBA",
                VerantwortlicherEmail = "dba@dreif.de", CreatedAt = now, Kundensegment = "Internal",
                DokumentationsLink = "", IsDeleted = false
            },
            new
            {
                Id = a11, Bezeichnung = "Infrastructure.Persistence.SqlDbContext", Typ = AssetTyp.DB,
                Status = (AssetStatus)1, Kritikalitaet = AssetKritikalitaet.Hoch, BetroffeneNutzerZahl = 0,
                SystemGruppe = "Infrastructure", TechnischerPfad = "dll/efcore", Verantwortlicher = "Core",
                VerantwortlicherEmail = "core@dreif.de", CreatedAt = now, Kundensegment = "Internal",
                DokumentationsLink = "", IsDeleted = false
            },
            new
            {
                Id = a12, Bezeichnung = "Infrastructure.Logging.Serilog", Typ = AssetTyp.DLL,
                Status = (AssetStatus)1, Kritikalitaet = AssetKritikalitaet.Mittel, BetroffeneNutzerZahl = 0,
                SystemGruppe = "Infrastructure", TechnischerPfad = "dll/serilog", Verantwortlicher = "Core",
                VerantwortlicherEmail = "core@dreif.de", CreatedAt = now, Kundensegment = "Internal",
                DokumentationsLink = "", IsDeleted = false
            },
            new
            {
                Id = a13, Bezeichnung = "Infrastructure.Identity.Keycloak", Typ = AssetTyp.DLL,
                Status = (AssetStatus)1, Kritikalitaet = AssetKritikalitaet.Kritisch, BetroffeneNutzerZahl = 50000,
                SystemGruppe = "Infrastructure", TechnischerPfad = "svc/keycloak", Verantwortlicher = "Sec",
                VerantwortlicherEmail = "sec@dreif.de", CreatedAt = now, Kundensegment = "Internal",
                DokumentationsLink = "", IsDeleted = false
            },
            new
            {
                Id = a14, Bezeichnung = "Core.Common.ResultPattern", Typ = AssetTyp.DLL, Status = (AssetStatus)1,
                Kritikalitaet = AssetKritikalitaet.Niedrig, BetroffeneNutzerZahl = 0, SystemGruppe = "Core",
                TechnischerPfad = "dll/result", Verantwortlicher = "Core", VerantwortlicherEmail = "core@dreif.de",
                CreatedAt = now, Kundensegment = "Internal", DokumentationsLink = "", IsDeleted = false
            },
            new
            {
                Id = a15, Bezeichnung = "Core.Graph.Engine", Typ = AssetTyp.API, Status = (AssetStatus)1,
                Kritikalitaet = AssetKritikalitaet.Hoch, BetroffeneNutzerZahl = 0, SystemGruppe = "Core",
                TechnischerPfad = "dll/graph", Verantwortlicher = "Core", VerantwortlicherEmail = "core@dreif.de",
                CreatedAt = now, Kundensegment = "Internal", DokumentationsLink = "", IsDeleted = false
            },
            new
            {
                Id = a16, Bezeichnung = "Core.Graph.ExplicitStack", Typ = AssetTyp.DLL, Status = (AssetStatus)1,
                Kritikalitaet = AssetKritikalitaet.Mittel, BetroffeneNutzerZahl = 0, SystemGruppe = "Core",
                TechnischerPfad = "dll/stack", Verantwortlicher = "Core", VerantwortlicherEmail = "core@dreif.de",
                CreatedAt = now, Kundensegment = "Internal", DokumentationsLink = "", IsDeleted = false
            },
            new
            {
                Id = a17, Bezeichnung = "Core.Graph.DfsTraversal", Typ = AssetTyp.DLL, Status = (AssetStatus)1,
                Kritikalitaet = AssetKritikalitaet.Mittel, BetroffeneNutzerZahl = 0, SystemGruppe = "Core",
                TechnischerPfad = "dll/dfs", Verantwortlicher = "Core", VerantwortlicherEmail = "core@dreif.de",
                CreatedAt = now, Kundensegment = "Internal", DokumentationsLink = "", IsDeleted = false
            },
            new
            {
                Id = a18, Bezeichnung = "Core.ValueObjects.BlastRadius", Typ = AssetTyp.DLL,
                Status = (AssetStatus)1, Kritikalitaet = AssetKritikalitaet.Niedrig, BetroffeneNutzerZahl = 0,
                SystemGruppe = "Core", TechnischerPfad = "dll/blast", Verantwortlicher = "Core",
                VerantwortlicherEmail = "core@dreif.de", CreatedAt = now, Kundensegment = "Internal",
                DokumentationsLink = "", IsDeleted = false
            },
            new
            {
                Id = a19, Bezeichnung = "Infrastructure.Messaging.RabbitMQ", Typ = AssetTyp.Infrastructure,
                Status = (AssetStatus)1, Kritikalitaet = AssetKritikalitaet.Hoch, BetroffeneNutzerZahl = 0,
                SystemGruppe = "Infrastructure", TechnischerPfad = "svc/rabbitmq", Verantwortlicher = "DBA",
                VerantwortlicherEmail = "dba@dreif.de", CreatedAt = now, Kundensegment = "Internal",
                DokumentationsLink = "", IsDeleted = false
            },

            // === NHÓM 3: Bau-E-Akte Document Management ===
            new
            {
                Id = a20, Bezeichnung = "Dms.Core.BauakteRegistry", Typ = AssetTyp.DLL, Status = (AssetStatus)1,
                Kritikalitaet = AssetKritikalitaet.Hoch, BetroffeneNutzerZahl = 10000, SystemGruppe = "DMS",
                TechnischerPfad = "svc/dms/registry", Verantwortlicher = "DMS-Team",
                VerantwortlicherEmail = "dms@dreif.de", CreatedAt = now, Kundensegment = "Beamte",
                DokumentationsLink = "", IsDeleted = false
            },
            new
            {
                Id = a21, Bezeichnung = "Dms.Service.MetadataExtractor", Typ = AssetTyp.API,
                Status = (AssetStatus)1, Kritikalitaet = AssetKritikalitaet.Mittel, BetroffeneNutzerZahl = 0,
                SystemGruppe = "DMS", TechnischerPfad = "svc/dms/meta", Verantwortlicher = "DMS-Team",
                VerantwortlicherEmail = "dms@dreif.de", CreatedAt = now, Kundensegment = "Internal",
                DokumentationsLink = "", IsDeleted = false
            },
            new
            {
                Id = a22, Bezeichnung = "Dms.Service.VersionControl", Typ = AssetTyp.DLL, Status = (AssetStatus)1,
                Kritikalitaet = AssetKritikalitaet.Mittel, BetroffeneNutzerZahl = 0, SystemGruppe = "DMS",
                TechnischerPfad = "svc/dms/vc", Verantwortlicher = "DMS-Team", VerantwortlicherEmail = "dms@dreif.de",
                CreatedAt = now, Kundensegment = "Internal", DokumentationsLink = "", IsDeleted = false
            },
            new
            {
                Id = a23, Bezeichnung = "Dms.Storage.S3Adapter", Typ = AssetTyp.DLL, Status = (AssetStatus)1,
                Kritikalitaet = AssetKritikalitaet.Hoch, BetroffeneNutzerZahl = 0, SystemGruppe = "DMS",
                TechnischerPfad = "dll/s3", Verantwortlicher = "DMS-Team", VerantwortlicherEmail = "dms@dreif.de",
                CreatedAt = now, Kundensegment = "Internal", DokumentationsLink = "", IsDeleted = false
            },
            new
            {
                Id = a24, Bezeichnung = "Dms.Security.VirusScanner", Typ = AssetTyp.API, Status = (AssetStatus)1,
                Kritikalitaet = AssetKritikalitaet.Hoch, BetroffeneNutzerZahl = 0, SystemGruppe = "DMS",
                TechnischerPfad = "svc/dms/av", Verantwortlicher = "Sec", VerantwortlicherEmail = "sec@dreif.de",
                CreatedAt = now, Kundensegment = "Internal", DokumentationsLink = "", IsDeleted = false
            },
            new
            {
                Id = a25, Bezeichnung = "Dms.Parser.PdfAValidator", Typ = AssetTyp.API, Status = (AssetStatus)1,
                Kritikalitaet = AssetKritikalitaet.Mittel, BetroffeneNutzerZahl = 0, SystemGruppe = "DMS",
                TechnischerPfad = "svc/dms/pdf", Verantwortlicher = "DMS-Team", VerantwortlicherEmail = "dms@dreif.de",
                CreatedAt = now, Kundensegment = "Internal", DokumentationsLink = "", IsDeleted = false
            },
            new
            {
                Id = a26, Bezeichnung = "Dms.Workflow.DigitalSignature", Typ = AssetTyp.API,
                Status = (AssetStatus)1, Kritikalitaet = AssetKritikalitaet.Hoch, BetroffeneNutzerZahl = 0,
                SystemGruppe = "DMS", TechnischerPfad = "svc/dms/sign", Verantwortlicher = "Sec",
                VerantwortlicherEmail = "sec@dreif.de", CreatedAt = now, Kundensegment = "Internal",
                DokumentationsLink = "", IsDeleted = false
            },
            new
            {
                Id = a27, Bezeichnung = "Dms.Archiving.LongTermStore", Typ = AssetTyp.DB,
                Status = (AssetStatus)1, Kritikalitaet = AssetKritikalitaet.Hoch, BetroffeneNutzerZahl = 0,
                SystemGruppe = "DMS", TechnischerPfad = "db/archive", Verantwortlicher = "DMS-Team",
                VerantwortlicherEmail = "dms@dreif.de", CreatedAt = now, Kundensegment = "Internal",
                DokumentationsLink = "", IsDeleted = false
            },
            new
            {
                Id = a28, Bezeichnung = "Dms.Audit.LogManager", Typ = AssetTyp.API, Status = (AssetStatus)1,
                Kritikalitaet = AssetKritikalitaet.Mittel, BetroffeneNutzerZahl = 0, SystemGruppe = "DMS",
                TechnischerPfad = "svc/dms/audit", Verantwortlicher = "DMS-Team",
                VerantwortlicherEmail = "dms@dreif.de", CreatedAt = now, Kundensegment = "Internal",
                DokumentationsLink = "", IsDeleted = false
            },
            new
            {
                Id = a29, Bezeichnung = "Dms.Notification.EmailHub", Typ = AssetTyp.API, Status = (AssetStatus)1,
                Kritikalitaet = AssetKritikalitaet.Mittel, BetroffeneNutzerZahl = 50000, SystemGruppe = "DMS",
                TechnischerPfad = "svc/email", Verantwortlicher = "Core", VerantwortlicherEmail = "core@dreif.de",
                CreatedAt = now, Kundensegment = "Bürger", DokumentationsLink = "", IsDeleted = false
            },

            // === NHÓM 4: XBau Regulatory Process Workflows ===
            new
            {
                Id = a30, Bezeichnung = "Xbau.App.AntragIngress", Typ = AssetTyp.API, Status = (AssetStatus)1,
                Kritikalitaet = AssetKritikalitaet.Hoch, BetroffeneNutzerZahl = 10000, SystemGruppe = "Workflow",
                TechnischerPfad = "svc/xbau/antrag", Verantwortlicher = "WF-Team",
                VerantwortlicherEmail = "wf@dreif.de", CreatedAt = now, Kundensegment = "Bürger",
                DokumentationsLink = "", IsDeleted = false
            },
            new
            {
                Id = a31, Bezeichnung = "Xbau.Engine.ValidationRuleSet", Typ = AssetTyp.DLL,
                Status = (AssetStatus)1, Kritikalitaet = AssetKritikalitaet.Hoch, BetroffeneNutzerZahl = 0,
                SystemGruppe = "Workflow", TechnischerPfad = "dll/xbau/rules", Verantwortlicher = "WF-Team",
                VerantwortlicherEmail = "wf@dreif.de", CreatedAt = now, Kundensegment = "Internal",
                DokumentationsLink = "", IsDeleted = false
            },
            new
            {
                Id = a32, Bezeichnung = "Xbau.Service.FlurstueckCheck", Typ = AssetTyp.API, Status = (AssetStatus)1,
                Kritikalitaet = AssetKritikalitaet.Mittel, BetroffeneNutzerZahl = 0, SystemGruppe = "Workflow",
                TechnischerPfad = "svc/xbau/flur", Verantwortlicher = "WF-Team", VerantwortlicherEmail = "wf@dreif.de",
                CreatedAt = now, Kundensegment = "Internal", DokumentationsLink = "", IsDeleted = false
            },
            new
            {
                Id = a33, Bezeichnung = "Xbau.Service.BaulastenVerzeichnis", Typ = AssetTyp.API,
                Status = (AssetStatus)1, Kritikalitaet = AssetKritikalitaet.Mittel, BetroffeneNutzerZahl = 0,
                SystemGruppe = "Workflow", TechnischerPfad = "svc/xbau/baulast", Verantwortlicher = "WF-Team",
                VerantwortlicherEmail = "wf@dreif.de", CreatedAt = now, Kundensegment = "Internal",
                DokumentationsLink = "", IsDeleted = false
            },
            new
            {
                Id = a34, Bezeichnung = "Xbau.Workflow.Denkmalschutz", Typ = AssetTyp.API, Status = (AssetStatus)1,
                Kritikalitaet = AssetKritikalitaet.Niedrig, BetroffeneNutzerZahl = 0, SystemGruppe = "Workflow",
                TechnischerPfad = "svc/xbau/denkmal", Verantwortlicher = "WF-Team",
                VerantwortlicherEmail = "wf@dreif.de", CreatedAt = now, Kundensegment = "Internal",
                DokumentationsLink = "", IsDeleted = false
            },
            new
            {
                Id = a35, Bezeichnung = "Xbau.Workflow.Umweltamt", Typ = AssetTyp.API, Status = (AssetStatus)1,
                Kritikalitaet = AssetKritikalitaet.Niedrig, BetroffeneNutzerZahl = 0, SystemGruppe = "Workflow",
                TechnischerPfad = "svc/xbau/umwelt", Verantwortlicher = "WF-Team",
                VerantwortlicherEmail = "wf@dreif.de", CreatedAt = now, Kundensegment = "Internal",
                DokumentationsLink = "", IsDeleted = false
            },
            new
            {
                Id = a36, Bezeichnung = "Xbau.Workflow.Brandschutz", Typ = AssetTyp.API, Status = (AssetStatus)1,
                Kritikalitaet = AssetKritikalitaet.Hoch, BetroffeneNutzerZahl = 0, SystemGruppe = "Workflow",
                TechnischerPfad = "svc/xbau/brand", Verantwortlicher = "WF-Team", VerantwortlicherEmail = "wf@dreif.de",
                CreatedAt = now, Kundensegment = "Internal", DokumentationsLink = "", IsDeleted = false
            },
            new
            {
                Id = a37, Bezeichnung = "Xbau.Decision.Matrix", Typ = AssetTyp.API, Status = (AssetStatus)1,
                Kritikalitaet = AssetKritikalitaet.Hoch, BetroffeneNutzerZahl = 0, SystemGruppe = "Workflow",
                TechnischerPfad = "svc/xbau/matrix", Verantwortlicher = "WF-Team",
                VerantwortlicherEmail = "wf@dreif.de", CreatedAt = now, Kundensegment = "Internal",
                DokumentationsLink = "", IsDeleted = false
            },
            new
            {
                Id = a38, Bezeichnung = "Xbau.Export.BescheidGenerator", Typ = AssetTyp.API,
                Status = (AssetStatus)1, Kritikalitaet = AssetKritikalitaet.Mittel, BetroffeneNutzerZahl = 0,
                SystemGruppe = "Workflow", TechnischerPfad = "svc/xbau/bescheid", Verantwortlicher = "WF-Team",
                VerantwortlicherEmail = "wf@dreif.de", CreatedAt = now, Kundensegment = "Internal",
                DokumentationsLink = "", IsDeleted = false
            },
            new
            {
                Id = a39, Bezeichnung = "Xbau.Archiv.ErlassStore", Typ = AssetTyp.DLL, Status = (AssetStatus)1,
                Kritikalitaet = AssetKritikalitaet.Mittel, BetroffeneNutzerZahl = 0, SystemGruppe = "Workflow",
                TechnischerPfad = "db/xbau/erlass", Verantwortlicher = "WF-Team", VerantwortlicherEmail = "wf@dreif.de",
                CreatedAt = now, Kundensegment = "Internal", DokumentationsLink = "", IsDeleted = false
            },

            // === NHÓM 5: UI & Assessment Services ===
            new
            {
                Id = a40, Bezeichnung = "Analyzer.Mvc.Dashboard", Typ = AssetTyp.Web, Status = (AssetStatus)1,
                Kritikalitaet = AssetKritikalitaet.Niedrig, BetroffeneNutzerZahl = 50, SystemGruppe = "UI",
                TechnischerPfad = "web/dashboard", Verantwortlicher = "UI", VerantwortlicherEmail = "ui@dreif.de",
                CreatedAt = now, Kundensegment = "Admin", DokumentationsLink = "", IsDeleted = false
            },
            new
            {
                Id = a41, Bezeichnung = "Analyzer.Mvc.GraphVisualizer", Typ = AssetTyp.Web,
                Status = (AssetStatus)1, Kritikalitaet = AssetKritikalitaet.Niedrig, BetroffeneNutzerZahl = 50,
                SystemGruppe = "UI", TechnischerPfad = "web/graph", Verantwortlicher = "UI",
                VerantwortlicherEmail = "ui@dreif.de", CreatedAt = now, Kundensegment = "Admin",
                DokumentationsLink = "", IsDeleted = false
            },
            new
            {
                Id = a42, Bezeichnung = "Analyzer.Api.DependencyController", Typ = AssetTyp.API,
                Status = (AssetStatus)1, Kritikalitaet = AssetKritikalitaet.Mittel, BetroffeneNutzerZahl = 0,
                SystemGruppe = "UI", TechnischerPfad = "api/deps", Verantwortlicher = "UI",
                VerantwortlicherEmail = "ui@dreif.de", CreatedAt = now, Kundensegment = "Internal",
                DokumentationsLink = "", IsDeleted = false
            },
            new
            {
                Id = a43, Bezeichnung = "Analyzer.Service.RiskEvaluator", Typ = AssetTyp.API,
                Status = (AssetStatus)1, Kritikalitaet = AssetKritikalitaet.Mittel, BetroffeneNutzerZahl = 0,
                SystemGruppe = "UI", TechnischerPfad = "svc/risk", Verantwortlicher = "UI",
                VerantwortlicherEmail = "ui@dreif.de", CreatedAt = now, Kundensegment = "Internal",
                DokumentationsLink = "", IsDeleted = false
            },
            new
            {
                Id = a44, Bezeichnung = "Analyzer.Service.BlastRadiusCalculator", Typ = AssetTyp.API,
                Status = (AssetStatus)1, Kritikalitaet = AssetKritikalitaet.Mittel, BetroffeneNutzerZahl = 0,
                SystemGruppe = "UI", TechnischerPfad = "svc/blast", Verantwortlicher = "UI",
                VerantwortlicherEmail = "ui@dreif.de", CreatedAt = now, Kundensegment = "Internal",
                DokumentationsLink = "", IsDeleted = false
            },
            new
            {
                Id = a45, Bezeichnung = "Analyzer.Export.PdfReporter", Typ = AssetTyp.API, Status = (AssetStatus)1,
                Kritikalitaet = AssetKritikalitaet.Niedrig, BetroffeneNutzerZahl = 0, SystemGruppe = "UI",
                TechnischerPfad = "svc/pdf", Verantwortlicher = "UI", VerantwortlicherEmail = "ui@dreif.de",
                CreatedAt = now, Kundensegment = "Internal", DokumentationsLink = "", IsDeleted = false
            },
            new
            {
                Id = a46, Bezeichnung = "Analyzer.Security.PolicyEnforcer", Typ = AssetTyp.API,
                Status = (AssetStatus)1, Kritikalitaet = AssetKritikalitaet.Hoch, BetroffeneNutzerZahl = 0,
                SystemGruppe = "UI", TechnischerPfad = "svc/policy", Verantwortlicher = "Sec",
                VerantwortlicherEmail = "sec@dreif.de", CreatedAt = now, Kundensegment = "Internal",
                DokumentationsLink = "", IsDeleted = false
            },
            new
            {
                Id = a47, Bezeichnung = "Analyzer.Metrics.Collector", Typ = AssetTyp.API, Status = (AssetStatus)1,
                Kritikalitaet = AssetKritikalitaet.Niedrig, BetroffeneNutzerZahl = 0, SystemGruppe = "UI",
                TechnischerPfad = "svc/metrics", Verantwortlicher = "Core", VerantwortlicherEmail = "core@dreif.de",
                CreatedAt = now, Kundensegment = "Internal", DokumentationsLink = "", IsDeleted = false
            },
            new
            {
                Id = a48, Bezeichnung = "Analyzer.Telemetry.OpenTelemetry", Typ = AssetTyp.API,
                Status = (AssetStatus)1, Kritikalitaet = AssetKritikalitaet.Niedrig, BetroffeneNutzerZahl = 0,
                SystemGruppe = "UI", TechnischerPfad = "svc/otel", Verantwortlicher = "Core",
                VerantwortlicherEmail = "core@dreif.de", CreatedAt = now, Kundensegment = "Internal",
                DokumentationsLink = "", IsDeleted = false
            },
            new
            {
                Id = a49, Bezeichnung = "Analyzer.Worker.BackgroundScanner", Typ = AssetTyp.BatchLauf,
                Status = (AssetStatus)1, Kritikalitaet = AssetKritikalitaet.Mittel, BetroffeneNutzerZahl = 0,
                SystemGruppe = "UI", TechnischerPfad = "worker/scanner", Verantwortlicher = "UI",
                VerantwortlicherEmail = "ui@dreif.de", CreatedAt = now, Kundensegment = "Internal",
                DokumentationsLink = "", IsDeleted = false
            },
            new
            {
                Id = a50, Bezeichnung = "Analyzer.Shared.ConfigRegistry", Typ = AssetTyp.DB,
                Status = (AssetStatus)1, Kritikalitaet = AssetKritikalitaet.Mittel, BetroffeneNutzerZahl = 0,
                SystemGruppe = "UI", TechnischerPfad = "db/config", Verantwortlicher = "UI",
                VerantwortlicherEmail = "ui@dreif.de", CreatedAt = now, Kundensegment = "Internal",
                DokumentationsLink = "", IsDeleted = false
            }
        );

        // 2. INSERT QUAN HỆ (Đồ thị chằng chịt - Mạng lưới Dependency)
        modelBuilder.Entity<AssetAbhaengigkeit>().HasData(
            // Xác thực hệ thống
            new
            {
                QuellAssetId = a01, ZielAssetId = a13, Nutzungskontext = "Authentifizierung via Keycloak",
                IstKritisch = true, CreatedAt = now, IsDeleted = false
            },
            new
            {
                QuellAssetId = a04, ZielAssetId = a01, Nutzungskontext = "Token validierung", IstKritisch = true,
                CreatedAt = now, IsDeleted = false
            },

            // ==========================================
            // BẪY KIM CƯƠNG (DIAMOND TRAP) CỦA XBAU INGRESS
            // Ingress (a02) gọi 2 nhánh Baugenehmigung (a06) và Bauvorbescheid (a07)
            // Cả 2 nhánh hội tụ sập đáy ở Shared DataStore (a10)
            // ==========================================
            new
            {
                QuellAssetId = a02, ZielAssetId = a06, Nutzungskontext = "Weiterleitung Baugenehmigung (Nhánh trái)",
                IstKritisch = true, CreatedAt = now, IsDeleted = false
            },
            new
            {
                QuellAssetId = a02, ZielAssetId = a07, Nutzungskontext = "Weiterleitung Bauvorbescheid (Nhánh phải)",
                IstKritisch = true, CreatedAt = now, IsDeleted = false
            },
            new
            {
                QuellAssetId = a06, ZielAssetId = a10, Nutzungskontext = "Speicherung Antragsdaten (Đáy bẫy)",
                IstKritisch = true, CreatedAt = now, IsDeleted = false
            },
            new
            {
                QuellAssetId = a07, ZielAssetId = a10, Nutzungskontext = "Abruf Vorbescheiddaten (Đáy bẫy)",
                IstKritisch = true, CreatedAt = now, IsDeleted = false
            },

            // Core Engine móc nối
            new
            {
                QuellAssetId = a15, ZielAssetId = a16, Nutzungskontext = "Stack-Verarbeitung ohne Rekursion",
                IstKritisch = true, CreatedAt = now, IsDeleted = false
            },
            new
            {
                QuellAssetId = a15, ZielAssetId = a17, Nutzungskontext = "DFS Algorithmus Nutzung", IstKritisch = true,
                CreatedAt = now, IsDeleted = false
            },
            new
            {
                QuellAssetId = a15, ZielAssetId = a11, Nutzungskontext = "Datenbankverbindung via EF Core",
                IstKritisch = true, CreatedAt = now, IsDeleted = false
            },
            new
            {
                QuellAssetId = a11, ZielAssetId = a10, Nutzungskontext = "SQL Persistenz", IstKritisch = true,
                CreatedAt = now, IsDeleted = false
            },

            // ==========================================
            // CHUỖI DOMINO SẬP NGUỒN CỦA DMS
            // Registry(a20) -> Metadata(a21) -> VirusScan(a24) -> PdfA(a25) -> S3(a23) -> EmailHub(a29)
            // ==========================================
            new
            {
                QuellAssetId = a20, ZielAssetId = a21, Nutzungskontext = "Triggert Metadaten-Extraktion",
                IstKritisch = true, CreatedAt = now, IsDeleted = false
            },
            new
            {
                QuellAssetId = a21, ZielAssetId = a24, Nutzungskontext = "Sicherheitsprüfung der Anhänge",
                IstKritisch = true, CreatedAt = now, IsDeleted = false
            },
            new
            {
                QuellAssetId = a24, ZielAssetId = a25, Nutzungskontext = "Formatprüfung nach PDF/A Standard",
                IstKritisch = true, CreatedAt = now, IsDeleted = false
            },
            new
            {
                QuellAssetId = a25, ZielAssetId = a23, Nutzungskontext = "Ablage in physischem Speicher",
                IstKritisch = true, CreatedAt = now, IsDeleted = false
            },
            new
            {
                QuellAssetId = a23, ZielAssetId = a29, Nutzungskontext = "Asynchrone Benachrichtigung bei Erfolg",
                IstKritisch = false, CreatedAt = now, IsDeleted = false
            },
            new
            {
                QuellAssetId = a20, ZielAssetId = a19, Nutzungskontext = "Event-Publishing via RabbitMQ",
                IstKritisch = true, CreatedAt = now, IsDeleted = false
            },

            // Workflow XBau liên kết
            new
            {
                QuellAssetId = a30, ZielAssetId = a31, Nutzungskontext = "Regelwerksprüfung für Anträge",
                IstKritisch = true, CreatedAt = now, IsDeleted = false
            },
            new
            {
                QuellAssetId = a31, ZielAssetId = a32, Nutzungskontext = "Geodaten-Validierung", IstKritisch = true,
                CreatedAt = now, IsDeleted = false
            },
            new
            {
                QuellAssetId = a31, ZielAssetId = a33, Nutzungskontext = "Prüfung auf Baulasten", IstKritisch = false,
                CreatedAt = now, IsDeleted = false
            },
            new
            {
                QuellAssetId = a37, ZielAssetId = a38, Nutzungskontext = "Bescheid-Generierung nach Entscheidung",
                IstKritisch = true, CreatedAt = now, IsDeleted = false
            },
            new
            {
                QuellAssetId = a38, ZielAssetId = a39, Nutzungskontext = "Archivierung des Bescheids",
                IstKritisch = true, CreatedAt = now, IsDeleted = false
            },

            // Analyzer UI móc ngược xuống Core Graph
            new
            {
                QuellAssetId = a40, ZielAssetId = a42, Nutzungskontext = "Laden der Dashboard-Daten",
                IstKritisch = true, CreatedAt = now, IsDeleted = false
            },
            new
            {
                QuellAssetId = a41, ZielAssetId = a42, Nutzungskontext = "Abfrage der Graph-Knoten", IstKritisch = true,
                CreatedAt = now, IsDeleted = false
            },
            new
            {
                QuellAssetId = a42, ZielAssetId = a15, Nutzungskontext = "Aufruf der Graph Engine", IstKritisch = true,
                CreatedAt = now, IsDeleted = false
            },
            new
            {
                QuellAssetId = a43, ZielAssetId = a44, Nutzungskontext = "Berechnung des Blast-Radius",
                IstKritisch = true, CreatedAt = now, IsDeleted = false
            },
            new
            {
                QuellAssetId = a44, ZielAssetId = a18, Nutzungskontext = "Nutzung des ValueObjects",
                IstKritisch = false, CreatedAt = now, IsDeleted = false
            },
            new
            {
                QuellAssetId = a49, ZielAssetId = a10, Nutzungskontext = "Hintergrund-Scan im DataStore",
                IstKritisch = true, CreatedAt = now, IsDeleted = false
            }
        );
    }

    // -- Sử dụng interceptor để tự cập nhật CreateAt and ModifiedAt lúc gọi SaveChange -- //
    // -- Đồng thời cập nhật cho soft delete -- //
    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        foreach (var entry in ChangeTracker.Entries<BaseEntity>())
        {
            switch (entry.State)
            {
                case EntityState.Added:
                    entry.Entity.CreatedAt = DateTime.UtcNow;
                    break;
                case EntityState.Modified:
                    entry.Entity.ModifiedAt = DateTime.UtcNow;
                    break;
                case EntityState.Deleted:
                    // -- Chặn đứng việc xóa thật ra khỏi DB -- //
                    entry.State = EntityState.Modified;
                    // -- Cập nhật soft delete -- //
                    entry.Entity.IsDeleted = true;
                    entry.Entity.DeletedAt = DateTime.UtcNow;
                    break;
            }
        }

        return base.SaveChangesAsync(cancellationToken);
    }
}