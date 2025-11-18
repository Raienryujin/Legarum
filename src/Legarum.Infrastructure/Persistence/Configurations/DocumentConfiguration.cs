using Legarum.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Legarum.Infrastructure.Persistence.Configurations;

public class DocumentConfiguration : IEntityTypeConfiguration<Document>
{
    public void Configure(EntityTypeBuilder<Document> builder)
    {
        builder.ToTable("Documents");
        
        builder.HasKey(d => d.Id);
        
        builder.Property(d => d.Title)
            .IsRequired()
            .HasMaxLength(200);
            
        builder.Property(d => d.Description)
            .HasMaxLength(1000);
            
        builder.Property(d => d.FileName)
            .IsRequired()
            .HasMaxLength(255);
            
        builder.Property(d => d.FileType)
            .IsRequired()
            .HasMaxLength(100);
            
        builder.Property(d => d.StoragePath)
            .IsRequired()
            .HasMaxLength(500);
            
        builder.Property(d => d.Status)
            .IsRequired()
            .HasConversion<string>();

        // Relationships
        builder.HasMany(d => d.Versions)
            .WithOne(v => v.Document)
            .HasForeignKey(v => v.DocumentId)
            .OnDelete(DeleteBehavior.Cascade);
            
        builder.HasOne(d => d.Analysis)
            .WithOne(a => a.Document)
            .HasForeignKey<DocumentAnalysis>(a => a.DocumentId)
            .OnDelete(DeleteBehavior.Cascade);

        // Index for faster queries
        builder.HasIndex(d => d.Status);
        builder.HasIndex(d => d.UserId);
        builder.HasIndex(d => d.UploadedAt);
    }
}