using Microsoft.EntityFrameworkCore;
using OpenQiraa.Domain.Entities;

namespace OpenQiraa.Application.Common;

public interface IAppDbContext
{
    DbSet<Lemma> Lemmas { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}
