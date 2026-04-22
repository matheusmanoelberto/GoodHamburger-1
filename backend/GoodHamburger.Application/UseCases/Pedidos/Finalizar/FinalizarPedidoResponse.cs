namespace GoodHamburger.Application.UseCases.Pedidos.Finalizar;

public sealed record FinalizarPedidoItemResponse(
    Guid PedidoItemId,
    Guid ItemCardapioId,
    string Nome,
    string Categoria,
    decimal PrecoUnitario);

public sealed record FinalizarPedidoResponse(
    Guid Id,
    string Status,
    List<FinalizarPedidoItemResponse> Itens,
    decimal Subtotal,
    int PercentualDesconto,
    decimal ValorDesconto,
    decimal Total);
