using GoodHamburger.Application.Interfaces;
using GoodHamburger.Domain.Entities;
using GoodHamburger.Domain.Exceptions;

namespace GoodHamburger.Application.UseCases.Pedidos.Criar;

public sealed class CriarPedidoUseCase(
    IItemCardapioRepository itemCardapioRepository,
    IPedidoRepository pedidoRepository,
    IUnitOfWork unitOfWork) : ICriarPedidoUseCase
{
    public async Task<CriarPedidoResponse> ExecutarAsync(CriarPedidoRequest request, CancellationToken cancellationToken = default)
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
        await pedidoRepository.CriarAsync(pedido, cancellationToken);
        await unitOfWork.CommitAsync(cancellationToken);


        var resumo = pedido.ObterResumoPreco();

        return new CriarPedidoResponse(
            pedido.Id,
            pedido.Status.ToString(),
            pedido.Itens
                .Select(x => new CriarPedidoItemResponse(x.Id, x.ItemCardapioId, x.NomeItem, x.Categoria.ToString(), x.PrecoUnitario))
                .ToList(),
            resumo.Subtotal.Valor,
            resumo.PercentualDesconto,
            resumo.ValorDesconto.Valor,
            resumo.Total.Valor);
    }
}
