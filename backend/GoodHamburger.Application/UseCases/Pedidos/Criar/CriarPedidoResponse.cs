namespace GoodHamburger.Application.UseCases.Pedidos.Criar;

public sealed record CriarPedidoItemResponse(
    Guid PedidoItemId,
    Guid ItemCardapioId,
    string Nome,
    string Categoria,
    decimal PrecoUnitario);

public sealed record CriarPedidoResponse(
    Guid Id,
    string Status,
    List<CriarPedidoItemResponse> Itens,
    decimal Subtotal,
    int PercentualDesconto,
    decimal ValorDesconto,
    decimal Total);
