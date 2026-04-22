namespace GoodHamburger.Application.UseCases.Pedidos.Remover;

public interface IRemoverPedidoUseCase
{
    Task ExecutarAsync(Guid id, CancellationToken cancellationToken = default);
}
