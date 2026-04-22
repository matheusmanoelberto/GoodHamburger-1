namespace GoodHamburger.Web.Models.Responses;

public sealed record PedidoItemResponse(
    Guid PedidoItemId,
    Guid ItemCardapioId,
    string Nome,
    string Categoria,
    decimal PrecoUnitario);

public sealed record PedidoResponse(
    Guid Id,
    string Status,
    List<PedidoItemResponse> Itens,
    decimal Subtotal,
    int PercentualDesconto,
    decimal ValorDesconto,
    decimal Total);
