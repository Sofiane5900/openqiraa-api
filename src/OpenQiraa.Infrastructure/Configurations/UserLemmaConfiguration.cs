using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OpenQiraa.Domain.Entities;

namespace OpenQiraa.Infrastructure.Configurations;

public sealed class UserLemmaConfiguration : IEntityTypeConfiguration<UserLemma>
{
    public void Configure(EntityTypeBuilder<UserLemma> builder)
    {
        builder.HasKey(ul => ul.Id);
        builder.Property(ul => ul.Status).IsRequired();
        builder.Property(ul => ul.StatusChangedAt).IsRequired();
        builder.Property(ul => ul.UserId).HasMaxLength(255).IsRequired();
        // Business rule: a user has at most one progress entry per lemma.
        builder.HasIndex(ul => new { ul.UserId, ul.LemmaId }).IsUnique();
        builder
            .HasOne<Lemma>()
            .WithMany()
            .HasForeignKey(ul => ul.LemmaId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
