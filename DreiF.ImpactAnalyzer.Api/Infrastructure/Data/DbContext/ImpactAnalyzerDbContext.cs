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