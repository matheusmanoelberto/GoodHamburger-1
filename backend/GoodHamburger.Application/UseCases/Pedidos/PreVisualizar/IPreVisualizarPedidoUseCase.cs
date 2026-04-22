namespace GoodHamburger.Application.UseCases.Pedidos.PreVisualizar;

public interface IPreVisualizarPedidoUseCase
{
    Task<PreVisualizarPedidoResponse> ExecutarAsync(PreVisualizarPedidoRequest request, CancellationToken cancellationToken = default);
}
