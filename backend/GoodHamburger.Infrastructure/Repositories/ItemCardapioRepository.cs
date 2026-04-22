using GoodHamburger.Application.Interfaces;
using GoodHamburger.Domain.Entities;
using GoodHamburger.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace GoodHamburger.Infrastructure.Repositories;

public sealed class ItemCardapioRepository(GoodHamburgerDbContext context) : IItemCardapioRepository
{
    public async Task<List<ItemCardapio>> ObterTodosAsync(CancellationToken cancellationToken = default)
        => await context.ItensCardapio
            .AsNoTracking()
            .ToListAsync(cancellationToken);

    public async Task<List<ItemCardapio>> ObterPorIdsAsync(IEnumerable<Guid> ids, CancellationToken cancellationToken = default)
    {
        var idList = ids.Distinct().ToList();
        return await context.ItensCardapio
            .Where(x => idList.Contains(x.Id))
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }

    public async Task<ItemCardapio?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken = default)
        => await context.ItensCardapio
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

    public Task AtualizarAsync(ItemCardapio item, CancellationToken cancellationToken = default)
    {
        context.ItensCardapio.Update(item);
        return Task.CompletedTask;
    }
}
