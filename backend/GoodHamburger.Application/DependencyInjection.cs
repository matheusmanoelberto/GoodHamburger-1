using GoodHamburger.Application.UseCases.Cardapio.AtivarItem;
using GoodHamburger.Application.UseCases.Cardapio.InativarItem;
using GoodHamburger.Application.UseCases.Cardapio.ObterCardapio;
using GoodHamburger.Application.UseCases.Pedidos.Atualizar;
using GoodHamburger.Application.UseCases.Pedidos.Criar;
using GoodHamburger.Application.UseCases.Pedidos.ObterPorId;
using GoodHamburger.Application.UseCases.Pedidos.ObterTodos;
using GoodHamburger.Application.UseCases.Pedidos.Finalizar;
using GoodHamburger.Application.UseCases.Pedidos.PreVisualizar;
using GoodHamburger.Application.UseCases.Pedidos.RemoverItem;
using GoodHamburger.Application.UseCases.Pedidos.Remover;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using GoodHamburger.Application.Configurations;

namespace GoodHamburger.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<PreviewPedidoOptions>(configuration.GetSection(PreviewPedidoOptions.SectionName));
        services.AddScoped<IObterCardapioUseCase, ObterCardapioUseCase>();
        services.AddScoped<IAtivarItemCardapioUseCase, AtivarItemCardapioUseCase>();
        services.AddScoped<IInativarItemCardapioUseCase, InativarItemCardapioUseCase>();
        services.AddScoped<ICriarPedidoUseCase, CriarPedidoUseCase>();
        services.AddScoped<IPreVisualizarPedidoUseCase, PreVisualizarPedidoUseCase>();
        services.AddScoped<IObterTodosPedidosUseCase, ObterTodosPedidosUseCase>();
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(DependencyInjection).Assembly));
        services.AddScoped<IObterPedidoPorIdUseCase, ObterPedidoPorIdUseCase>();
        services.AddScoped<IAtualizarPedidoUseCase, AtualizarPedidoUseCase>();
        services.AddScoped<IRemoverItemPedidoUseCase, RemoverItemPedidoUseCase>();
        services.AddScoped<IFinalizarPedidoUseCase, FinalizarPedidoUseCase>();
        services.AddScoped<IRemoverPedidoUseCase, RemoverPedidoUseCase>();

        return services;
    }
}
