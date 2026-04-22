namespace GoodHamburger.Application.UseCases.Pedidos.RemoverItem;

public interface IRemoverItemPedidoUseCase
{
    Task<RemoverItemPedidoResponse> ExecutarAsync(Guid pedidoId, Guid pedidoItemId, CancellationToken cancellationToken = default);
}
