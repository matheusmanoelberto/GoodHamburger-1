using System.Net;
using System.Text.Json;
using GoodHamburger.Domain.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace GoodHamburger.Api.Middleware;

public sealed class ErrorHandlerMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }

    private static Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var statusCode = exception switch
        {
            PedidoNaoEncontradoException => HttpStatusCode.NotFound,
            PedidoInvalidoException => HttpStatusCode.BadRequest,
            ItemCardapioInvalidoException => HttpStatusCode.BadRequest,
            PedidoFinalizadoException => HttpStatusCode.Conflict,
            DbUpdateConcurrencyException => HttpStatusCode.Conflict,
            _ => HttpStatusCode.InternalServerError
        };

        var message = exception switch
        {
            DbUpdateConcurrencyException => "O pedido foi alterado por outra operação. Recarregue e tente novamente.",
            _ when statusCode == HttpStatusCode.InternalServerError => "Erro interno no servidor.",
            _ => exception.Message
        };

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)statusCode;

        var payload = JsonSerializer.Serialize(new { erro = message });
        return context.Response.WriteAsync(payload);
    }
}
