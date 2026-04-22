namespace GoodHamburger.Application.Interfaces;

public interface IPedidoPreviewCache
{
    Task SetAsync<T>(Guid previewId, T data, TimeSpan? ttl = null, CancellationToken cancellationToken = default);
}
