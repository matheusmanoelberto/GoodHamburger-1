using GoodHamburger.Application.Interfaces;

namespace GoodHamburger.Application.UseCases.Pedidos.ObterTodos;

public sealed class ObterTodosPedidosUseCase(IPedidoRepository pedidoRepository) : IObterTodosPedidosUseCase
{
    public async Task<List<ObterTodosPedidosResponse>> ExecutarAsync(CancellationToken cancellationToken = default)
    {
        var pedidos = await pedidoRepository.ObterTodosAsync(cancellationToken);

        return pedidos
            .Select(p =>
            {
                var resumo = p.ObterResumoPreco();
                return new ObterTodosPedidosResponse(
                    p.Id,
                    p.Status.ToString(),
                    p.Itens
                        .Select(i => new ObterTodosPedidosItemResponse(i.Id, i.ItemCardapioId, i.NomeItem, i.Categoria.ToString(), i.PrecoUnitario))
                        .ToList(),
                    resumo.Subtotal.Valor,
                    resumo.PercentualDesconto,
                    resumo.ValorDesconto.Valor,
                    resumo.Total.Valor);
            })
            .ToList();
    }
}
