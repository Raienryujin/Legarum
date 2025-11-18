using Legarum.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Legarum.Infrastructure.Persistence.Configurations;

public class ObligationItemConfiguration : IEntityTypeConfiguration<ObligationItem>
{
    public void Configure(EntityTypeBuilder<ObligationItem> builder)
    {
        builder.ToTable("ObligationItems");
        
        builder.HasKey(o => o.Id);
        
        builder.Property(o => o.Type)
            .IsRequired()
            .HasMaxLength(50);
            
        builder.Property(o => o.Party)
            .IsRequired()
            .HasMaxLength(200);
            
        builder.Property(o => o.Description)
            .IsRequired()
            .HasMaxLength(2000);
            
        builder.Property(o => o.ReferencedText)
            .HasMaxLength(1000);
            
        builder.Property(o => o.Deadline)
            .HasMaxLength(200);

        // Index
        builder.HasIndex(o => o.DocumentAnalysisId);
    }
}