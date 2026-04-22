namespace GoodHamburger.Application.UseCases.Pedidos.Finalizar;

public interface IFinalizarPedidoUseCase
{
    Task<FinalizarPedidoResponse> ExecutarAsync(Guid id, CancellationToken cancellationToken = default);
}
