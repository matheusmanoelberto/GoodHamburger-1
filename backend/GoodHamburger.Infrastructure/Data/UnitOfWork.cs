using GoodHamburger.Application.Interfaces;

namespace GoodHamburger.Infrastructure.Data;

public sealed class UnitOfWork(GoodHamburgerDbContext context) : IUnitOfWork
{
    public async Task CommitAsync(CancellationToken cancellationToken = default)
        => await context.SaveChangesAsync(cancellationToken);

    public Task RollbackAsync(CancellationToken cancellationToken = default)
        => Task.CompletedTask;
}
