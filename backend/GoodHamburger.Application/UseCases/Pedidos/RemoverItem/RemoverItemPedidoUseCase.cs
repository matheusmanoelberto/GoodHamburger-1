using GoodHamburger.Application.Interfaces;
using GoodHamburger.Domain.Exceptions;

namespace GoodHamburger.Application.UseCases.Pedidos.RemoverItem;

public sealed class RemoverItemPedidoUseCase(
    IPedidoRepository pedidoRepository,
    IUnitOfWork unitOfWork) : IRemoverItemPedidoUseCase
{
    public async Task<RemoverItemPedidoResponse> ExecutarAsync(Guid pedidoId, Guid pedidoItemId, CancellationToken cancellationToken = default)
    {
        var pedido = await pedidoRepository.ObterPorIdAsync(pedidoId, cancellationToken);
        if (pedido is null)
            throw new PedidoNaoEncontradoException("Pedido não encontrado.");

        pedido.RemoverItem(pedidoItemId);
        await pedidoRepository.AtualizarAsync(pedido, cancellationToken);
        await unitOfWork.CommitAsync(cancellationToken);

        var resumo = pedido.ObterResumoPreco();
        return new RemoverItemPedidoResponse(
            pedido.Id,
            pedido.Status.ToString(),
            pedido.Itens
                .Select(x => new RemoverItemPedidoItemResponse(x.Id, x.ItemCardapioId, x.NomeItem, x.Categoria.ToString(), x.PrecoUnitario))
                .ToList(),
            resumo.Subtotal.Valor,
            resumo.PercentualDesconto,
            resumo.ValorDesconto.Valor,
            resumo.Total.Valor);
    }
}
