using Microsoft.EntityFrameworkCore;
using OpenQiraa.Domain.Entities;

namespace OpenQiraa.Application.Common;

public interface IAppDbContext
{
    DbSet<Lemma> Lemmas { get; }
    DbSet<Root> Roots { get; }
    DbSet<UserLemma> UserLemmas { get; }
    DbSet<Word> Words { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}
