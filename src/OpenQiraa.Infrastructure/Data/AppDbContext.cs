using Microsoft.EntityFrameworkCore;
using OpenQiraa.Application.Common.Interfaces;
using OpenQiraa.Domain.Entities;
using OpenQiraa.Domain.Entities.Library;
using OpenQiraa.Domain.Entities.Progress;

namespace OpenQiraa.Infrastructure.Data;

public sealed class AppDbContext : DbContext, IAppDbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options) { }

    public DbSet<Lemma> Lemmas { get; set; }
    public DbSet<Root> Roots { get; set; }
    public DbSet<UserLemma> UserLemmas { get; set; }
    public DbSet<Word> Words { get; set; }
    public DbSet<DailyVocabularyProgress> DailyVocabularyProgresses { get; set; }
    public DbSet<Book> Books { get; set; }
    public DbSet<Publisher> Publishers { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}
