namespace GoodHamburger.Application.UseCases.Pedidos.ObterTodos;

public sealed record ObterTodosPedidosItemResponse(
    Guid PedidoItemId,
    Guid ItemCardapioId,
    string Nome,
    string Categoria,
    decimal PrecoUnitario);

public sealed record ObterTodosPedidosResponse(
    Guid Id,
    string Status,
    List<ObterTodosPedidosItemResponse> Itens,
    decimal Subtotal,
    int PercentualDesconto,
    decimal ValorDesconto,
    decimal Total);
