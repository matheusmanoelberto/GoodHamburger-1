using System.Net;
using System.Net.Http.Json;
using GoodHamburger.Web.Models.Requests;
using GoodHamburger.Web.Models.Responses;

namespace GoodHamburger.Web.Services;

public sealed class PedidoService(HttpClient http) : IPedidoService
{
    public Task<PedidoResponse> CriarAsync(CriarPedidoRequest request, CancellationToken cancellationToken = default)
        => SendForJsonAsync<PedidoResponse>(() => http.PostAsJsonAsync("api/pedidos", request, cancellationToken), cancellationToken);

    public Task<PreVisualizarPedidoResponse> PreVisualizarAsync(PreVisualizarPedidoRequest request, CancellationToken cancellationToken = default)
        => SendForJsonAsync<PreVisualizarPedidoResponse>(() => http.PostAsJsonAsync("api/pedidos/pre-visualizar", request, cancellationToken), cancellationToken);

    public Task<List<PedidoResponse>> ObterTodosAsync(CancellationToken cancellationToken = default)
        => SendForJsonAsync<List<PedidoResponse>>(() => http.GetAsync("api/pedidos", cancellationToken), cancellationToken);

    public Task<PedidoResponse> ObterPorIdAsync(Guid id, CancellationToken cancellationToken = default)
        => SendForJsonAsync<PedidoResponse>(() => http.GetAsync($"api/pedidos/{id}", cancellationToken), cancellationToken);

    public Task<PedidoResponse> AtualizarAsync(Guid id, AtualizarPedidoRequest request, CancellationToken cancellationToken = default)
        => SendForJsonAsync<PedidoResponse>(() => http.PutAsJsonAsync($"api/pedidos/{id}", request, cancellationToken), cancellationToken);

    public Task<PedidoResponse> RemoverItemAsync(Guid pedidoId, Guid pedidoItemId, CancellationToken cancellationToken = default)
        => SendForJsonAsync<PedidoResponse>(() => http.DeleteAsync($"api/pedidos/{pedidoId}/itens/{pedidoItemId}", cancellationToken), cancellationToken);

    public Task<PedidoResponse> FinalizarAsync(Guid id, CancellationToken cancellationToken = default)
        => SendForJsonAsync<PedidoResponse>(
            () => http.SendAsync(new HttpRequestMessage(HttpMethod.Patch, $"api/pedidos/{id}/finalizar"), cancellationToken),
            cancellationToken);

    public async Task RemoverAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var resp = await http.DeleteAsync($"api/pedidos/{id}", cancellationToken);
        if (!resp.IsSuccessStatusCode)
            await ThrowFriendlyExceptionAsync(resp, cancellationToken);
    }

    private static async Task<T> SendForJsonAsync<T>(Func<Task<HttpResponseMessage>> send, CancellationToken cancellationToken)
    {
        var resp = await send();
        if (!resp.IsSuccessStatusCode)
            await ThrowFriendlyExceptionAsync(resp, cancellationToken);

        var data = await resp.Content.ReadFromJsonAsync<T>(cancellationToken: cancellationToken);
        return data ?? throw new HttpRequestException("Resposta da API vazia.");
    }

    private static async Task ThrowFriendlyExceptionAsync(HttpResponseMessage resp, CancellationToken cancellationToken)
    {
        var mensagem = await TryReadApiErrorAsync(resp, cancellationToken)
            ?? $"Falha na API ({(int)resp.StatusCode} - {resp.StatusCode}).";

        throw new HttpRequestException(mensagem, null, resp.StatusCode);
    }

    private static async Task<string?> TryReadApiErrorAsync(HttpResponseMessage resp, CancellationToken cancellationToken)
    {
        try
        {
            var payload = await resp.Content.ReadFromJsonAsync<ApiErrorResponse>(cancellationToken: cancellationToken);
            if (!string.IsNullOrWhiteSpace(payload?.Erro))
                return payload.Erro;

            if (!string.IsNullOrWhiteSpace(payload?.Mensagem))
                return payload.Mensagem;

            if (!string.IsNullOrWhiteSpace(payload?.Detail))
                return payload.Detail;

            if (!string.IsNullOrWhiteSpace(payload?.Title))
                return payload.Title;
        }
        catch
        {
            // ignora parse json e tenta texto cru
        }

        var raw = await resp.Content.ReadAsStringAsync(cancellationToken);
        return string.IsNullOrWhiteSpace(raw) ? null : raw;
    }

    private sealed record ApiErrorResponse(string? Erro, string? Mensagem, string? Title, string? Detail);
}
