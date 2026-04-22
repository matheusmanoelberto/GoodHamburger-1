using GoodHamburger.Application.UseCases.Pedidos.PreVisualizar;
using MediatR;

namespace GoodHamburger.Application.Notifications.Pedidos.Preview;

public sealed record PedidoPreviewGeradoNotification(
    Guid PreviewId,
    PreVisualizarPedidoResponse Resumo) : INotification;
