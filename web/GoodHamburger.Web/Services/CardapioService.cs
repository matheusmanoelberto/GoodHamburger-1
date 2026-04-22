using System.Net.Http.Json;
using GoodHamburger.Web.Models.Responses;

namespace GoodHamburger.Web.Services;

public sealed class CardapioService(HttpClient http) : ICardapioService
{
    public async Task<CardapioResponse> ObterAsync(CancellationToken cancellationToken = default)
    {
        var response = await http.GetAsync("api/cardapio", cancellationToken);
        if (!response.IsSuccessStatusCode)
        {
            var payload = await response.Content.ReadFromJsonAsync<ApiErrorResponse>(cancellationToken: cancellationToken);
            var mensagem = !string.IsNullOrWhiteSpace(payload?.Erro)
                ? payload.Erro
                : $"Falha na API ({(int)response.StatusCode} - {response.StatusCode}).";

            throw new HttpRequestException(mensagem, null, response.StatusCode);
        }

        var data = await response.Content.ReadFromJsonAsync<CardapioResponse>(cancellationToken: cancellationToken);
        return data ?? new CardapioResponse([]);
    }

    private sealed record ApiErrorResponse(string Erro);
}
