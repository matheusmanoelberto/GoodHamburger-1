using GoodHamburger.Domain.Entities;

namespace GoodHamburger.Application.Interfaces;

public interface IItemCardapioRepository
{
    Task<List<ItemCardapio>> ObterTodosAsync(CancellationToken cancellationToken = default);
    Task<List<ItemCardapio>> ObterPorIdsAsync(IEnumerable<Guid> ids, CancellationToken cancellationToken = default);
    Task<ItemCardapio?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task AtualizarAsync(ItemCardapio item, CancellationToken cancellationToken = default);
}
