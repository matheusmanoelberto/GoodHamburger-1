using GoodHamburger.Application.Interfaces;
using GoodHamburger.Domain.Enums;

namespace GoodHamburger.Application.UseCases.Cardapio.ObterCardapio;

public sealed class ObterCardapioUseCase(IItemCardapioRepository itemCardapioRepository) : IObterCardapioUseCase
{
    public async Task<ObterCardapioResponse> ExecutarAsync(CancellationToken cancellationToken = default)
    {
        var itens = await itemCardapioRepository.ObterTodosAsync(cancellationToken);

        return new ObterCardapioResponse(
            itens
                .GroupBy(i => i.Categoria)
                .OrderBy(g => g.Key)
                .Select(g => new ObterCardapioCategoriaResponse(
                    g.Key.ToString(),
                    ObterNomeCategoria(g.Key),
                    g
                        .OrderBy(i => i.Nome)
                        .Select(i => new ObterCardapioItemResponse(i.Id, i.Nome, i.Preco, i.Ativo))
                        .ToList()))
                .ToList());
    }

    private static string ObterNomeCategoria(TipoCategoria categoria)
        => categoria switch
        {
            TipoCategoria.Sanduiche => "Sanduíche",
            TipoCategoria.Batata => "Batata",
            TipoCategoria.Refrigerante => "Refrigerante",
            _ => categoria.ToString()
        };
}
