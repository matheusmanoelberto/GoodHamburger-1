using GoodHamburger.Domain.Entities;

namespace GoodHamburger.Application.Interfaces;

public interface IPedidoRepository
{
    Task CriarAsync(Pedido pedido, CancellationToken cancellationToken = default);
    Task<List<Pedido>> ObterTodosAsync(CancellationToken cancellationToken = default);
    Task<Pedido?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task AtualizarAsync(Pedido pedido, CancellationToken cancellationToken = default);
    Task RemoverAsync(Pedido pedido, CancellationToken cancellationToken = default);
}
