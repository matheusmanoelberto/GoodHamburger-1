namespace GoodHamburger.Application.UseCases.Pedidos.Criar;

public sealed record CriarPedidoRequest(List<Guid> ItensIds);
