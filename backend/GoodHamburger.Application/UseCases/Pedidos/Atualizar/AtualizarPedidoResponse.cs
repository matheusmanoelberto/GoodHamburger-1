namespace GoodHamburger.Application.UseCases.Pedidos.Atualizar;

public sealed record AtualizarPedidoItemResponse(
    Guid PedidoItemId,
    Guid ItemCardapioId,
    string Nome,
    string Categoria,
    decimal PrecoUnitario);

public sealed record AtualizarPedidoResponse(
    Guid Id,
    string Status,
    List<AtualizarPedidoItemResponse> Itens,
    decimal Subtotal,
    int PercentualDesconto,
    decimal ValorDesconto,
    decimal Total);
