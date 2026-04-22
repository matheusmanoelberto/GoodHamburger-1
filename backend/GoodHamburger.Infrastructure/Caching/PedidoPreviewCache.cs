using System.Text.Json;
using GoodHamburger.Application.Interfaces;
using Microsoft.Extensions.Caching.Distributed;

namespace GoodHamburger.Infrastructure.Caching;

public sealed class PedidoPreviewCache(IDistributedCache cache) : IPedidoPreviewCache
{
    public async Task SetAsync<T>(Guid previewId, T data, TimeSpan? ttl = null, CancellationToken cancellationToken = default)
    {
        var options = new DistributedCacheEntryOptions();
        if (ttl.HasValue)
            options.SetAbsoluteExpiration(ttl.Value);

        var jsonData = JsonSerializer.Serialize(data);
        await cache.SetStringAsync($"pedido-preview:{previewId}", jsonData, options, cancellationToken);
    }
}
