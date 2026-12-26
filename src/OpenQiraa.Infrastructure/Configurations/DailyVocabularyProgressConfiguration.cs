using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OpenQiraa.Domain.Entities.Progress;

namespace OpenQiraa.Infrastructure.Configurations;

public sealed class DailyVocabularyProgressConfiguration
    : IEntityTypeConfiguration<DailyVocabularyProgress>
{
    public void Configure(EntityTypeBuilder<DailyVocabularyProgress> builder)
    {
        builder.HasKey(dv => dv.Id);
        builder.Property(dv => dv.UserId).HasMaxLength(255).IsRequired();
        builder.Property(dv => dv.Date).IsRequired();
        builder.Property(dv => dv.KnownLemmaCount).IsRequired();
        builder.HasIndex(dv => new { dv.UserId, dv.Date }).IsUnique();
    }
}
