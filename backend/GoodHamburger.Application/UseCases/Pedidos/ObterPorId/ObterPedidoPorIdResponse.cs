namespace GoodHamburger.Application.UseCases.Pedidos.ObterPorId;

public sealed record ObterPedidoPorIdItemResponse(
    Guid PedidoItemId,
    Guid ItemCardapioId,
    string Nome,
    string Categoria,
    decimal PrecoUnitario);

public sealed record ObterPedidoPorIdResponse(
    Guid Id,
    string Status,
    List<ObterPedidoPorIdItemResponse> Itens,
    decimal Subtotal,
    int PercentualDesconto,
    decimal ValorDesconto,
    decimal Total);
