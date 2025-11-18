using Legarum.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Legarum.Infrastructure.Persistence.Configurations;

public class DocumentAnalysisConfiguration : IEntityTypeConfiguration<DocumentAnalysis>
{
    public void Configure(EntityTypeBuilder<DocumentAnalysis> builder)
    {
        builder.ToTable("DocumentAnalyses");
        
        builder.HasKey(a => a.Id);
        
        builder.Property(a => a.Summary)
            .IsRequired()
            .HasMaxLength(5000);
            
        builder.Property(a => a.OverallRiskScore)
            .IsRequired()
            .HasPrecision(5, 2);
            
        builder.Property(a => a.AnalysisMetadata)
            .HasColumnType("text");

        // Relationships
        builder.HasMany(a => a.Risks)
            .WithOne(r => r.DocumentAnalysis)
            .HasForeignKey(r => r.DocumentAnalysisId)
            .OnDelete(DeleteBehavior.Cascade);
            
        builder.HasMany(a => a.Obligations)
            .WithOne(o => o.DocumentAnalysis)
            .HasForeignKey(o => o.DocumentAnalysisId)
            .OnDelete(DeleteBehavior.Cascade);

        // Index
        builder.HasIndex(a => a.DocumentId).IsUnique();
    }
}