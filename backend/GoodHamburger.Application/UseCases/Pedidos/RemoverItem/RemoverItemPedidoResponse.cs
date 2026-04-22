namespace GoodHamburger.Application.UseCases.Pedidos.RemoverItem;

public sealed record RemoverItemPedidoItemResponse(
    Guid PedidoItemId,
    Guid ItemCardapioId,
    string Nome,
    string Categoria,
    decimal PrecoUnitario);

public sealed record RemoverItemPedidoResponse(
    Guid Id,
    string Status,
    List<RemoverItemPedidoItemResponse> Itens,
    decimal Subtotal,
    int PercentualDesconto,
    decimal ValorDesconto,
    decimal Total);
