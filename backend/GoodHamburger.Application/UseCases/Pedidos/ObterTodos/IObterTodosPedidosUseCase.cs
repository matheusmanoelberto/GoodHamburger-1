namespace GoodHamburger.Application.UseCases.Pedidos.ObterTodos;

public interface IObterTodosPedidosUseCase
{
    Task<List<ObterTodosPedidosResponse>> ExecutarAsync(CancellationToken cancellationToken = default);
}
