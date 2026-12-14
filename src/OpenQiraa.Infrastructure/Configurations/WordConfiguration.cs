using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OpenQiraa.Domain.Entities;

namespace OpenQiraa.Infrastructure.Configurations;

public sealed class WordConfiguration : IEntityTypeConfiguration<Word>
{
    public void Configure(EntityTypeBuilder<Word> builder)
    {
        builder.HasKey(w => w.Id);
        builder.Property(w => w.ArabicText).HasMaxLength(50).IsRequired();
        builder
            .HasOne<Lemma>()
            .WithMany()
            .HasForeignKey(w => w.LemmaId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
