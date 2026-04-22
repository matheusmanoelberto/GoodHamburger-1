using GoodHamburger.Domain.Entities;
using GoodHamburger.Domain.Enums;
using GoodHamburger.Domain.Exceptions;
using Xunit;

namespace GoodHamburger.Tests.Domain;

public sealed class PedidoDomainRulesTests
{
    [Fact]
    public void Deve_manter_pedido_item_id_quando_mesmo_item_permanece_na_categoria()
    {
        var pedidoItemSanduicheId = Guid.NewGuid();
        var pedidoItemRefrigeranteId = Guid.NewGuid();
        var sanduicheId = Guid.NewGuid();
        var refrigeranteId = Guid.NewGuid();

        var pedido = new Pedido(Guid.NewGuid(),
        [
            new PedidoItem(pedidoItemSanduicheId, sanduicheId, "X Burger", TipoCategoria.Sanduiche, 10m),
            new PedidoItem(pedidoItemRefrigeranteId, refrigeranteId, "Coke", TipoCategoria.Refrigerante, 5m)
        ]);

        pedido.Atualizar(
        [
            new PedidoItem(Guid.NewGuid(), Guid.NewGuid(), "X Egg", TipoCategoria.Sanduiche, 11m),
            new PedidoItem(Guid.NewGuid(), refrigeranteId, "Coke", TipoCategoria.Refrigerante, 5m)
        ]);

        var itemRefrigerante = pedido.Itens.Single(x => x.Categoria == TipoCategoria.Refrigerante);
        var itemSanduiche = pedido.Itens.Single(x => x.Categoria == TipoCategoria.Sanduiche);

        Assert.Equal(pedidoItemRefrigeranteId, itemRefrigerante.Id);
        Assert.NotEqual(pedidoItemSanduicheId, itemSanduiche.Id);
    }

    [Fact]
    public void Deve_rejeitar_remocao_que_deixa_pedido_vazio()
    {
        var pedido = new Pedido(Guid.NewGuid(),
        [
            new PedidoItem(Guid.NewGuid(), Guid.NewGuid(), "Batata", TipoCategoria.Batata, 6m)
        ]);

        var ex = Assert.Throws<PedidoInvalidoException>(() => pedido.RemoverItem(pedido.Itens[0].Id));
        Assert.Equal("O pedido deve conter ao menos um item.", ex.Message);
    }

    [Fact]
    public void Deve_rejeitar_edicao_quando_pedido_finalizado()
    {
        var pedido = new Pedido(Guid.NewGuid(),
        [
            new PedidoItem(Guid.NewGuid(), Guid.NewGuid(), "Batata", TipoCategoria.Batata, 6m)
        ]);
        pedido.Finalizar();

        var ex = Assert.Throws<PedidoFinalizadoException>(() =>
            pedido.Atualizar([new PedidoItem(Guid.NewGuid(), Guid.NewGuid(), "Refri", TipoCategoria.Refrigerante, 4m)]));

        Assert.Equal("Não é possível alterar um pedido finalizado.", ex.Message);
    }
}
