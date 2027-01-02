using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OpenQiraa.Domain.Entities.Library;

namespace OpenQiraa.Infrastructure.Configurations;

public sealed class PublisherConfiguration : IEntityTypeConfiguration<Publisher>
{
    public void Configure(EntityTypeBuilder<Publisher> builder)
    {
        builder.HasKey(p => p.Id);
        builder.Property(p => p.Name).HasMaxLength(255).IsRequired();
        builder.Property(p => p.License).HasMaxLength(100).IsRequired();
        builder.Property(p => p.OriginalAuthor).HasMaxLength(255);
        builder.HasIndex(p => p.Name).IsUnique();
    }
}
