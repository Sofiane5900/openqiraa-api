using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OpenQiraa.Domain.Entities;

namespace OpenQiraa.Infrastructure.Configurations;

public sealed class RootConfiguration : IEntityTypeConfiguration<Root>
{
    public void Configure(EntityTypeBuilder<Root> builder)
    {
        builder.HasKey(r => r.Id);
        builder.Property(r => r.ArabicLetters).HasMaxLength(5).IsRequired();
        builder.HasIndex(r => r.ArabicLetters).IsUnique();
    }
}
