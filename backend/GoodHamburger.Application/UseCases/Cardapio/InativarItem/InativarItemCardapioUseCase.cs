using GoodHamburger.Application.Interfaces;
using GoodHamburger.Domain.Exceptions;

namespace GoodHamburger.Application.UseCases.Cardapio.InativarItem;

public sealed class InativarItemCardapioUseCase(
    IItemCardapioRepository itemCardapioRepository,
    IUnitOfWork unitOfWork) : IInativarItemCardapioUseCase
{
    public async Task ExecutarAsync(Guid itemId, CancellationToken cancellationToken = default)
    {
        var item = await itemCardapioRepository.ObterPorIdAsync(itemId, cancellationToken);
        if (item is null)
            throw new ItemCardapioInvalidoException("Item do cardápio não encontrado.");

        item.Desativar();
        await itemCardapioRepository.AtualizarAsync(item, cancellationToken);
        await unitOfWork.CommitAsync(cancellationToken);
    }
}
