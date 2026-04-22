using GoodHamburger.Web.Models.Responses;

namespace GoodHamburger.Web.Services;

public interface ICardapioService
{
    Task<CardapioResponse> ObterAsync(CancellationToken cancellationToken = default);
}
