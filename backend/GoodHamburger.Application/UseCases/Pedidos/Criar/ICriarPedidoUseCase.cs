namespace GoodHamburger.Application.UseCases.Pedidos.Criar;

public interface ICriarPedidoUseCase
{
    Task<CriarPedidoResponse> ExecutarAsync(CriarPedidoRequest request, CancellationToken cancellationToken = default);
}
