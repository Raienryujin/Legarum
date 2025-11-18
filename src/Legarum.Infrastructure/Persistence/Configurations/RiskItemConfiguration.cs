using Legarum.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Legarum.Infrastructure.Persistence.Configurations;

public class RiskItemConfiguration : IEntityTypeConfiguration<RiskItem>
{
    public void Configure(EntityTypeBuilder<RiskItem> builder)
    {
        builder.ToTable("RiskItems");
        
        builder.HasKey(r => r.Id);
        
        builder.Property(r => r.Type)
            .IsRequired()
            .HasConversion<string>();
            
        builder.Property(r => r.Severity)
            .IsRequired()
            .HasConversion<string>();
            
        builder.Property(r => r.Title)
            .IsRequired()
            .HasMaxLength(200);
            
        builder.Property(r => r.Description)
            .IsRequired()
            .HasMaxLength(2000);
            
        builder.Property(r => r.ReferencedText)
            .HasMaxLength(1000);

        // Indexes
        builder.HasIndex(r => r.DocumentAnalysisId);
        builder.HasIndex(r => r.Type);
        builder.HasIndex(r => r.Severity);
    }
}