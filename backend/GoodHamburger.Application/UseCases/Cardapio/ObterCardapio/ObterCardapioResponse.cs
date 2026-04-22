namespace GoodHamburger.Application.UseCases.Cardapio.ObterCardapio;

public sealed record ObterCardapioItemResponse(
    Guid Id,
    string Nome,
    decimal Preco,
    bool Ativo);

public sealed record ObterCardapioCategoriaResponse(
    string Tipo,
    string Nome,
    List<ObterCardapioItemResponse> Itens);

public sealed record ObterCardapioResponse(List<ObterCardapioCategoriaResponse> Categorias);
