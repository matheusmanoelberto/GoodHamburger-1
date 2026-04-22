using GoodHamburger.Application.UseCases.Cardapio.AtivarItem;
using GoodHamburger.Application.UseCases.Cardapio.InativarItem;
using GoodHamburger.Application.UseCases.Cardapio.ObterCardapio;
using Microsoft.AspNetCore.Mvc;

namespace GoodHamburger.Api.Controllers;

[ApiController]
[Route("api/cardapio")]
public sealed class CardapioController(
    IObterCardapioUseCase obterCardapioUseCase,
    IAtivarItemCardapioUseCase ativarItemCardapioUseCase,
    IInativarItemCardapioUseCase inativarItemCardapioUseCase) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<ObterCardapioResponse>> Get(CancellationToken cancellationToken)
    {
        var response = await obterCardapioUseCase.ExecutarAsync(cancellationToken);
        return Ok(response);
    }

    [HttpPatch("itens/{itemId:guid}/ativar")]
    public async Task<IActionResult> AtivarItem(Guid itemId, CancellationToken cancellationToken)
    {
        await ativarItemCardapioUseCase.ExecutarAsync(itemId, cancellationToken);
        return NoContent();
    }

    [HttpPatch("itens/{itemId:guid}/inativar")]
    public async Task<IActionResult> InativarItem(Guid itemId, CancellationToken cancellationToken)
    {
        await inativarItemCardapioUseCase.ExecutarAsync(itemId, cancellationToken);
        return NoContent();
    }
}
