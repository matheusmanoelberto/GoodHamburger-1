using GoodHamburger.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GoodHamburger.Infrastructure.Data.Configurations;

public sealed class ItemCardapioConfiguration : IEntityTypeConfiguration<ItemCardapio>
{
    public void Configure(EntityTypeBuilder<ItemCardapio> builder)
    {
        builder.ToTable("ItensCardapio");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Nome)
            .HasMaxLength(120)
            .IsRequired();

        builder.Property(x => x.Preco)
            .HasColumnType("decimal(10,2)")
            .IsRequired();

        builder.Property(x => x.Categoria)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(x => x.Ativo)
            .IsRequired();
    }
}
