using GoodHamburger.Application.Interfaces;
using GoodHamburger.Domain.Entities;
using GoodHamburger.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace GoodHamburger.Infrastructure.Repositories;

public sealed class PedidoRepository(GoodHamburgerDbContext context) : IPedidoRepository
{
    public async Task CriarAsync(Pedido pedido, CancellationToken cancellationToken = default)
    {
        await context.Pedidos.AddAsync(pedido, cancellationToken);
    }

    public async Task<List<Pedido>> ObterTodosAsync(CancellationToken cancellationToken = default)
        => await context.Pedidos
            .AsNoTracking()
            .ToListAsync(cancellationToken);

    public async Task<Pedido?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken = default)
        => await context.Pedidos
            .Include(x => x.Itens)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);


    public Task AtualizarAsync(Pedido pedido, CancellationToken cancellationToken = default)
    {
        return Task.CompletedTask;
    }


    public Task RemoverAsync(Pedido pedido, CancellationToken cancellationToken = default)
    {
        context.Pedidos.Remove(pedido);
        return Task.CompletedTask;
    }
}
