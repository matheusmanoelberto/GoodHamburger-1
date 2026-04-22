namespace GoodHamburger.Application.UseCases.Cardapio.AtivarItem;

public interface IAtivarItemCardapioUseCase
{
    Task ExecutarAsync(Guid itemId, CancellationToken cancellationToken = default);
}
