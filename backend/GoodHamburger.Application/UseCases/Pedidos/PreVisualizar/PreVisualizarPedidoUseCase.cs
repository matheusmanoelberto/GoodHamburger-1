using GoodHamburger.Application.Notifications.Pedidos.Preview;
using GoodHamburger.Application.Interfaces;
using GoodHamburger.Domain.Entities;
using GoodHamburger.Domain.Exceptions;
using MediatR;

namespace GoodHamburger.Application.UseCases.Pedidos.PreVisualizar;

public sealed class PreVisualizarPedidoUseCase(
    IItemCardapioRepository itemCardapioRepository,
    IMediator mediator) : IPreVisualizarPedidoUseCase
{
    public async Task<PreVisualizarPedidoResponse> ExecutarAsync(PreVisualizarPedidoRequest request, CancellationToken cancellationToken = default)
    {
        if (request.ItensIds is null || request.ItensIds.Count == 0)
            throw new PedidoInvalidoException("O pedido deve conter ao menos um item.");

        var itens = await itemCardapioRepository.ObterPorIdsAsync(request.ItensIds, cancellationToken);

        var encontrados = itens.Select(i => i.Id).ToHashSet();
        var faltando = request.ItensIds.FirstOrDefault(id => !encontrados.Contains(id));
        if (faltando != Guid.Empty)
            throw new ItemCardapioInvalidoException("Item do cardápio não encontrado.");

        if (itens.Any(i => !i.Ativo))
            throw new ItemCardapioInvalidoException("Item do cardápio está inativo.");

        var pedido = new Pedido(Guid.NewGuid(), itens);

        var resumo = pedido.ObterResumoPreco();

        var response = new PreVisualizarPedidoResponse(
            pedido.Itens
                .Select(x => new PreVisualizarPedidoItemResponse(
                    x.NomeItem,
                    x.Categoria.ToString(),
                    x.Categoria.ToString(),
                    x.PrecoUnitario))
                .ToList(),

            resumo.Subtotal.Valor,
            resumo.PercentualDesconto,
            resumo.ValorDesconto.Valor,
            resumo.Total.Valor);

        await mediator.Publish(new PedidoPreviewGeradoNotification(Guid.NewGuid(), response), cancellationToken);

        return response;
    }
}
