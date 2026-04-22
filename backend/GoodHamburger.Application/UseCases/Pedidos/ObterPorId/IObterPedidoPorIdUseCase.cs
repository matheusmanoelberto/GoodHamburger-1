namespace GoodHamburger.Application.UseCases.Pedidos.ObterPorId;

public interface IObterPedidoPorIdUseCase
{
    Task<ObterPedidoPorIdResponse> ExecutarAsync(Guid id, CancellationToken cancellationToken = default);
}
