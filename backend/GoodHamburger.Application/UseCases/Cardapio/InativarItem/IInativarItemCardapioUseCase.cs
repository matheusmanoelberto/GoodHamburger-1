namespace GoodHamburger.Application.UseCases.Cardapio.InativarItem;

public interface IInativarItemCardapioUseCase
{
    Task ExecutarAsync(Guid itemId, CancellationToken cancellationToken = default);
}
