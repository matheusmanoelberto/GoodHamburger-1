using GoodHamburger.Domain.Entities;
using GoodHamburger.Domain.Enums;
using GoodHamburger.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace GoodHamburger.Infrastructure.Seed;

public static class CardapioSeed
{
    private static readonly Guid ItemXBurgerId = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaa1");
    private static readonly Guid ItemXEggId = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaa2");
    private static readonly Guid ItemXBaconId = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaa3");
    private static readonly Guid ItemBatataFritaId = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbb1");
    private static readonly Guid ItemRefrigeranteId = Guid.Parse("cccccccc-cccc-cccc-cccc-ccccccccccc1");

    public static async Task SeedAsync(GoodHamburgerDbContext context, CancellationToken cancellationToken = default)
    {
        var itensPadrao = new List<ItemCardapio>
        {
            new(ItemXBurgerId, "X Burger", 5.00m, TipoCategoria.Sanduiche, true),
            new(ItemXEggId, "X Egg", 4.50m, TipoCategoria.Sanduiche, true),
            new(ItemXBaconId, "X Bacon", 7.00m, TipoCategoria.Sanduiche, true),
            new(ItemBatataFritaId, "Batata frita", 2.00m, TipoCategoria.Batata, true),
            new(ItemRefrigeranteId, "Refrigerante", 2.50m, TipoCategoria.Refrigerante, true)
        };

        var itemIdsExistentes = await context.ItensCardapio
            .Select(x => x.Id)
            .ToListAsync(cancellationToken);

        var itensFaltantes = itensPadrao
            .Where(i => !itemIdsExistentes.Contains(i.Id))
            .ToList();

        if (itensFaltantes.Count > 0)
        {
            await context.ItensCardapio.AddRangeAsync(itensFaltantes, cancellationToken);
            await context.SaveChangesAsync(cancellationToken);
        }
    }
}
