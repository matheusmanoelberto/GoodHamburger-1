using GoodHamburger.Domain.Entities;
using GoodHamburger.Domain.Enums;
using GoodHamburger.Domain.Exceptions;
using Xunit;

namespace GoodHamburger.Tests.Domain;

public sealed class PedidoTests
{
    [Fact]
    public void Deve_rejeitar_pedido_vazio()
    {
        var ex = Assert.Throws<PedidoInvalidoException>(() => new Pedido(Guid.NewGuid(), new List<PedidoItem>()));
        Assert.Equal("O pedido deve conter ao menos um item.", ex.Message);
    }

    [Fact]
    public void Deve_calcular_desconto_0_para_item_unico()
    {
        var pedido = NovoPedido(
            NovoItem(TipoCategoria.Batata, 2.00m));

        var resumo = pedido.ObterResumoPreco();
        Assert.Equal(0, resumo.PercentualDesconto);
        Assert.Equal(2.00m, resumo.Subtotal.Valor);
        Assert.Equal(0.00m, resumo.ValorDesconto.Valor);
        Assert.Equal(2.00m, resumo.Total.Valor);
    }

    [Fact]
    public void Deve_calcular_desconto_10_para_sanduiche_e_batata()
    {
        var pedido = NovoPedido(
            NovoItem(TipoCategoria.Sanduiche, 5.00m),
            NovoItem(TipoCategoria.Batata, 2.00m));

        var resumo = pedido.ObterResumoPreco();
        Assert.Equal(10, resumo.PercentualDesconto);
        Assert.Equal(7.00m, resumo.Subtotal.Valor);
        Assert.Equal(0.70m, resumo.ValorDesconto.Valor);
        Assert.Equal(6.30m, resumo.Total.Valor);
    }

    [Fact]
    public void Deve_calcular_desconto_15_para_sanduiche_e_refrigerante_com_arredondamento()
    {
        var pedido = NovoPedido(
            NovoItem(TipoCategoria.Sanduiche, 7.00m),
            NovoItem(TipoCategoria.Refrigerante, 2.50m));

        var resumo = pedido.ObterResumoPreco();
        Assert.Equal(15, resumo.PercentualDesconto);
        Assert.Equal(9.50m, resumo.Subtotal.Valor);
        Assert.Equal(1.43m, resumo.ValorDesconto.Valor);
        Assert.Equal(8.07m, resumo.Total.Valor);
    }

    [Fact]
    public void Deve_calcular_desconto_20_para_combo_completo()
    {
        var pedido = NovoPedido(
            NovoItem(TipoCategoria.Sanduiche, 5.00m),
            NovoItem(TipoCategoria.Batata, 2.00m),
            NovoItem(TipoCategoria.Refrigerante, 2.50m));

        var resumo = pedido.ObterResumoPreco();
        Assert.Equal(20, resumo.PercentualDesconto);
        Assert.Equal(9.50m, resumo.Subtotal.Valor);
        Assert.Equal(1.90m, resumo.ValorDesconto.Valor);
        Assert.Equal(7.60m, resumo.Total.Valor);
    }

    [Fact]
    public void Deve_rejeitar_duplicidade_de_categoria()
    {
        var itens = new List<PedidoItem>
        {
            NovoItem(TipoCategoria.Sanduiche, 5.00m),
            NovoItem(TipoCategoria.Sanduiche, 4.50m)
        };

        var ex = Assert.Throws<PedidoInvalidoException>(() => new Pedido(Guid.NewGuid(), itens));
        Assert.Contains("categoria Sanduiche", ex.Message);
    }

    private static Pedido NovoPedido(params PedidoItem[] itens)
        => new(Guid.NewGuid(), itens.ToList());

    private static PedidoItem NovoItem(TipoCategoria categoria, decimal preco)
        => new(Guid.NewGuid(), Guid.NewGuid(), categoria.ToString(), categoria, preco);
}
