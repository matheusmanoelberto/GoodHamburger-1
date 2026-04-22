using GoodHamburger.Web.Models.Requests;
using GoodHamburger.Web.Models.Responses;

namespace GoodHamburger.Web.Services;

public interface IPedidoService
{
    Task<PedidoResponse> CriarAsync(CriarPedidoRequest request, CancellationToken cancellationToken = default);
    Task<PreVisualizarPedidoResponse> PreVisualizarAsync(PreVisualizarPedidoRequest request, CancellationToken cancellationToken = default);
    Task<List<PedidoResponse>> ObterTodosAsync(CancellationToken cancellationToken = default);
    Task<PedidoResponse> ObterPorIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<PedidoResponse> AtualizarAsync(Guid id, AtualizarPedidoRequest request, CancellationToken cancellationToken = default);
    Task<PedidoResponse> RemoverItemAsync(Guid pedidoId, Guid pedidoItemId, CancellationToken cancellationToken = default);
    Task<PedidoResponse> FinalizarAsync(Guid id, CancellationToken cancellationToken = default);
    Task RemoverAsync(Guid id, CancellationToken cancellationToken = default);
}
