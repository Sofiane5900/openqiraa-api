using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OpenQiraa.Domain.Entities.Library;

namespace OpenQiraa.Infrastructure.Configurations;

public sealed class BookConfiguration : IEntityTypeConfiguration<Book>
{
    public void Configure(EntityTypeBuilder<Book> builder)
    {
        builder.HasKey(b => b.Id);
        builder.Property(b => b.Title).HasMaxLength(255).IsRequired();
        builder.Property(b => b.Author).HasMaxLength(255).IsRequired();
        builder.Property(b => b.Level).IsRequired();
        builder.Property(b => b.CoverUrl).HasMaxLength(500);
        builder.HasIndex(b => new { b.PublisherId, b.Title }).IsUnique();
        builder
            .HasOne(b => b.Publisher)
            .WithMany()
            .HasForeignKey(b => b.PublisherId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
