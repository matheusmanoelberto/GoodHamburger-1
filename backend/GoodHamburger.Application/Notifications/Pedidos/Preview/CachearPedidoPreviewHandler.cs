using GoodHamburger.Application.Configurations;
using GoodHamburger.Application.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace GoodHamburger.Application.Notifications.Pedidos.Preview;

public sealed class CachearPedidoPreviewHandler(
    IPedidoPreviewCache cache,
    IOptions<PreviewPedidoOptions> previewOptions,
    ILogger<CachearPedidoPreviewHandler> logger) : INotificationHandler<PedidoPreviewGeradoNotification>
{
    public async Task Handle(PedidoPreviewGeradoNotification notification, CancellationToken cancellationToken)
    {
        try
        {
            var ttlMinutos = previewOptions.Value.TtlMinutos > 0
                ? previewOptions.Value.TtlMinutos
                : 10;
            await cache.SetAsync(notification.PreviewId, notification.Resumo, TimeSpan.FromMinutes(ttlMinutos), cancellationToken);

            logger.LogInformation("Preview de pedido {PreviewId} cacheado com sucesso por {Ttl} minutos.", notification.PreviewId, ttlMinutos);
        }
        catch (Exception ex)
        {
            // O cache falhar não deve impedir a experiência do usuário, então apenas logamos o erro
            logger.LogError(ex, "Erro ao tentar cachear o preview do pedido {PreviewId}.", notification.PreviewId);
        }
    }
}
