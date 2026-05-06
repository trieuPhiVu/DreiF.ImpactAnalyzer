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
    public DbSet<SoftwareAsset>  SoftwareAssets { get; set; }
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
            entity.ToTable(t => t.HasCheckConstraint("CK_SoftwareAsset_NutzerZahl_Positive", "[BetroffeneNutzerZahl] >= 0"));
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
            entity.Property(e=>e.Kritikalitaet)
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
    }
    
    // -- Sử dụng interceptor để tự cập nhật CreateAt and ModifiedAt lúc gọi SaveChange
    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var entries = ChangeTracker
            .Entries()
            .Where(e => e.Entity is BaseEntity && (e.State == EntityState.Added || e.State == EntityState.Modified));

        foreach (var entityEntry in entries)
        {
            ((BaseEntity)entityEntry.Entity).ModifiedAt = DateTime.UtcNow;

            if (entityEntry.State == EntityState.Added)
            {
                ((BaseEntity)entityEntry.Entity).CreatedAt = DateTime.UtcNow;
            }
        }

        return base.SaveChangesAsync(cancellationToken);
    }
}