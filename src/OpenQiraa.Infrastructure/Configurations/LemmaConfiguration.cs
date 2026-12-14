using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OpenQiraa.Domain.Entities;

namespace OpenQiraa.Infrastructure.Configurations;

public sealed class LemmaConfiguration : IEntityTypeConfiguration<Lemma>
{
    public void Configure(EntityTypeBuilder<Lemma> builder)
    {
        builder.HasKey(l => l.Id);
        builder.Property(l => l.ArabicText).HasMaxLength(50).IsRequired();
        builder
            .HasOne(l => l.Root)
            .WithMany()
            .HasForeignKey(l => l.RootId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
