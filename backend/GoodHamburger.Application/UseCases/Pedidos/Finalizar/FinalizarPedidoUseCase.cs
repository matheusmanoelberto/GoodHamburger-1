using GoodHamburger.Application.Interfaces;
using GoodHamburger.Domain.Exceptions;

namespace GoodHamburger.Application.UseCases.Pedidos.Finalizar;

public sealed class FinalizarPedidoUseCase(
    IPedidoRepository pedidoRepository,
    IUnitOfWork unitOfWork) : IFinalizarPedidoUseCase
{
    public async Task<FinalizarPedidoResponse> ExecutarAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var pedido = await pedidoRepository.ObterPorIdAsync(id, cancellationToken);
        if (pedido is null)
            throw new PedidoNaoEncontradoException("Pedido não encontrado.");

        pedido.Finalizar();
        await pedidoRepository.AtualizarAsync(pedido, cancellationToken);
        await unitOfWork.CommitAsync(cancellationToken);

        var resumo = pedido.ObterResumoPreco();
        return new FinalizarPedidoResponse(
            pedido.Id,
            pedido.Status.ToString(),
            pedido.Itens
                .Select(x => new FinalizarPedidoItemResponse(x.Id, x.ItemCardapioId, x.NomeItem, x.Categoria.ToString(), x.PrecoUnitario))
                .ToList(),
            resumo.Subtotal.Valor,
            resumo.PercentualDesconto,
            resumo.ValorDesconto.Valor,
            resumo.Total.Valor);
    }
}
