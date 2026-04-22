namespace GoodHamburger.Web.Models.Responses;

public sealed record CardapioItemResponse(
    Guid Id,
    string Nome,
    decimal Preco,
    bool Ativo);

public sealed record CardapioCategoriaResponse(
    string Tipo,
    string Nome,
    List<CardapioItemResponse> Itens);

public sealed record CardapioResponse(List<CardapioCategoriaResponse> Categorias);
