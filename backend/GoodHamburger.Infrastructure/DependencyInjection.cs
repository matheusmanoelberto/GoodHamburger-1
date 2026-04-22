using GoodHamburger.Application.Interfaces;
using GoodHamburger.Infrastructure.Caching;
using GoodHamburger.Infrastructure.Data;
using GoodHamburger.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace GoodHamburger.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var provider = configuration["Database:Provider"]?.Trim().ToLowerInvariant() ?? "sqlite";
        var connectionString = configuration.GetConnectionString("Default") ?? "Data Source=goodhamburger.db";

        services.AddDbContext<GoodHamburgerDbContext>(options =>
        {
            if (provider == "sqlserver")
            {
                options.UseSqlServer(connectionString);
                return;
            }

            options.UseSqlite(connectionString);
        });

        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<IItemCardapioRepository, ItemCardapioRepository>();
        services.AddScoped<IPedidoRepository, PedidoRepository>();
        services.AddScoped<IPedidoPreviewCache, PedidoPreviewCache>();
        services.AddDistributedMemoryCache();

        return services;
    }
}
