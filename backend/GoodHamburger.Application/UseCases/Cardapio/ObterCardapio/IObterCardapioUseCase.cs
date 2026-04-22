namespace GoodHamburger.Application.UseCases.Cardapio.ObterCardapio;

public interface IObterCardapioUseCase
{
    Task<ObterCardapioResponse> ExecutarAsync(CancellationToken cancellationToken = default);
}
