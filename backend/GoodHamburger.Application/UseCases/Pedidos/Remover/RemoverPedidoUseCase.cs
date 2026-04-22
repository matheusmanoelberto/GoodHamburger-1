using GoodHamburger.Application.Interfaces;
using GoodHamburger.Domain.Exceptions;

namespace GoodHamburger.Application.UseCases.Pedidos.Remover;

public sealed class RemoverPedidoUseCase(
    IPedidoRepository pedidoRepository,
    IUnitOfWork unitOfWork) : IRemoverPedidoUseCase
{
    public async Task ExecutarAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var pedido = await pedidoRepository.ObterPorIdAsync(id, cancellationToken);
        if (pedido is null)
            throw new PedidoNaoEncontradoException("Pedido não encontrado.");

        await pedidoRepository.RemoverAsync(pedido, cancellationToken);
        await unitOfWork.CommitAsync(cancellationToken);
    }
}
