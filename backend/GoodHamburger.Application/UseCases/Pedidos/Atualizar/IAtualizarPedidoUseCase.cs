namespace GoodHamburger.Application.UseCases.Pedidos.Atualizar;

public interface IAtualizarPedidoUseCase
{
    Task<AtualizarPedidoResponse> ExecutarAsync(Guid id, AtualizarPedidoRequest request, CancellationToken cancellationToken = default);
}
