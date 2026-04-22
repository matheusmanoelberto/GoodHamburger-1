using GoodHamburger.Application.Interfaces;
using GoodHamburger.Domain.Exceptions;

namespace GoodHamburger.Application.UseCases.Pedidos.ObterPorId;

public sealed class ObterPedidoPorIdUseCase(IPedidoRepository pedidoRepository) : IObterPedidoPorIdUseCase
{
    public async Task<ObterPedidoPorIdResponse> ExecutarAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var pedido = await pedidoRepository.ObterPorIdAsync(id, cancellationToken);
        if (pedido is null)
            throw new PedidoNaoEncontradoException("Pedido não encontrado.");

        var resumo = pedido.ObterResumoPreco();

        return new ObterPedidoPorIdResponse(
            pedido.Id,
            pedido.Status.ToString(),
            pedido.Itens
                .Select(i => new ObterPedidoPorIdItemResponse(i.Id, i.ItemCardapioId, i.NomeItem, i.Categoria.ToString(), i.PrecoUnitario))
                .ToList(),
            resumo.Subtotal.Valor,
            resumo.PercentualDesconto,
            resumo.ValorDesconto.Valor,
            resumo.Total.Valor);
    }
}
