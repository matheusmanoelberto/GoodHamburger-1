using GoodHamburger.Application.Interfaces;
using GoodHamburger.Domain.Entities;
using GoodHamburger.Domain.Exceptions;

namespace GoodHamburger.Application.UseCases.Pedidos.Atualizar;

public sealed class AtualizarPedidoUseCase(
    IItemCardapioRepository itemCardapioRepository,
    IPedidoRepository pedidoRepository,
    IUnitOfWork unitOfWork) : IAtualizarPedidoUseCase
{
    public async Task<AtualizarPedidoResponse> ExecutarAsync(Guid id, AtualizarPedidoRequest request, CancellationToken cancellationToken = default)
    {
        var pedido = await pedidoRepository.ObterPorIdAsync(id, cancellationToken);
        if (pedido is null)
            throw new PedidoNaoEncontradoException("Pedido não encontrado.");

        if (request.ItensIds is null || request.ItensIds.Count == 0)
            throw new PedidoInvalidoException("O pedido deve conter ao menos um item.");

        var itens = await itemCardapioRepository.ObterPorIdsAsync(request.ItensIds, cancellationToken);

        var encontrados = itens.Select(i => i.Id).ToHashSet();
        var faltando = request.ItensIds.FirstOrDefault(itemId => !encontrados.Contains(itemId));
        if (faltando != Guid.Empty)
            throw new ItemCardapioInvalidoException("Item do cardápio não encontrado.");

        if (itens.Any(i => !i.Ativo))
            throw new ItemCardapioInvalidoException("Item do cardápio está inativo.");

        pedido.Atualizar(itens);
        await pedidoRepository.AtualizarAsync(pedido, cancellationToken);
        await unitOfWork.CommitAsync(cancellationToken);


        var resumo = pedido.ObterResumoPreco();

        return new AtualizarPedidoResponse(
            pedido.Id,
            pedido.Status.ToString(),
            pedido.Itens
                .Select(x => new AtualizarPedidoItemResponse(x.Id, x.ItemCardapioId, x.NomeItem, x.Categoria.ToString(), x.PrecoUnitario))
                .ToList(),
            resumo.Subtotal.Valor,
            resumo.PercentualDesconto,
            resumo.ValorDesconto.Valor,
            resumo.Total.Valor);
    }
}
