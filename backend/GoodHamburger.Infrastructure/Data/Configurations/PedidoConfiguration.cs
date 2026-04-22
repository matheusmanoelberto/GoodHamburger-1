using GoodHamburger.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GoodHamburger.Infrastructure.Data.Configurations;

public sealed class PedidoConfiguration : IEntityTypeConfiguration<Pedido>
{
    public void Configure(EntityTypeBuilder<Pedido> builder)
    {
        builder.ToTable("Pedidos");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Status)
            .HasConversion<int>()
            .IsRequired();

        builder.OwnsMany(x => x.Itens, itens =>
        {
            itens.ToTable("PedidoItens");

            itens.WithOwner().HasForeignKey("PedidoId");

            itens.HasKey(x => x.Id);
            itens.Property(x => x.Id)
                .ValueGeneratedNever();

            itens.HasIndex("PedidoId");

            itens.Property(x => x.NomeItem)
                .HasMaxLength(120)
                .IsRequired();

            itens.Property(x => x.Categoria)
                .HasConversion<int>()
                .IsRequired();

            itens.Property(x => x.PrecoUnitario)
                .HasColumnType("decimal(10,2)")
                .IsRequired();

            itens.Property(x => x.ItemCardapioId)
                .IsRequired();
        });

        builder.Navigation(x => x.Itens).AutoInclude();
    }
}