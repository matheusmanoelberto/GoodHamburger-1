namespace GoodHamburger.Application.UseCases.Pedidos.PreVisualizar;

public record PreVisualizarPedidoResponse(
    List<PreVisualizarPedidoItemResponse> Itens,
    decimal Subtotal,
    int PercentualDesconto,
    decimal ValorDesconto,
    decimal Total);

public record PreVisualizarPedidoItemResponse(string Nome, string Categoria, string CategoriaTipo, decimal PrecoUnitario);
