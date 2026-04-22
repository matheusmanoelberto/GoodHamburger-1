using GoodHamburger.Domain.Enums;
using GoodHamburger.Domain.Exceptions;
using GoodHamburger.Domain.ValueObjects;

namespace GoodHamburger.Domain.Entities;

public class Pedido
{
    private Pedido() { }

    public Pedido(Guid id, List<ItemCardapio> itensCardapio)
    {
        Id = id;
        Status = StatusPedido.EmEdicao;

        foreach (var item in itensCardapio)
        {
            Itens.Add(new PedidoItem(
                Guid.NewGuid(),
                item.Id,
                item.Nome,
                item.Categoria,
                item.Preco));
        }

        Validar();
    }

    public Pedido(Guid id, List<PedidoItem> itens)
    {
        Id = id;
        Itens = itens;
        Status = StatusPedido.EmEdicao;
        Validar();
    }

    public Guid Id { get; private set; }
    public List<PedidoItem> Itens { get; private set; } = new();
    public StatusPedido Status { get; private set; } = StatusPedido.EmEdicao;

    public void Validar()
    {
        if (Itens is null || Itens.Count == 0)
            throw new PedidoInvalidoException("O pedido deve conter ao menos um item.");

        if (Itens.Any(i => !Enum.IsDefined(typeof(TipoCategoria), i.Categoria)))
            throw new PedidoInvalidoException("O pedido contém uma categoria inválida.");

        var categoriaDuplicada = Itens
            .GroupBy(i => i.Categoria)
            .Where(g => g.Count() > 1)
            .Select(g => g.Key.ToString())
            .FirstOrDefault();

        if (!string.IsNullOrWhiteSpace(categoriaDuplicada))
            throw new PedidoInvalidoException($"O pedido permite apenas um item da categoria {categoriaDuplicada}.");
    }

    public Dinheiro CalcularSubtotal()
        => new(Itens.Sum(i => i.PrecoUnitario));

    public int CalcularPercentualDesconto()
    {
        var temSanduiche = Itens.Any(i => i.Categoria == TipoCategoria.Sanduiche);
        var temBatata = Itens.Any(i => i.Categoria == TipoCategoria.Batata);
        var temRefrigerante = Itens.Any(i => i.Categoria == TipoCategoria.Refrigerante);

        if (temSanduiche && temBatata && temRefrigerante) return 20;
        if (temSanduiche && temRefrigerante) return 15;
        if (temSanduiche && temBatata) return 10;
        return 0;
    }

    public Dinheiro CalcularValorDesconto()
    {
        var subtotal = CalcularSubtotal();
        var percentual = CalcularPercentualDesconto();
        return new(subtotal.Valor * percentual / 100m);
    }

    public Dinheiro CalcularTotal()
    {
        var subtotal = CalcularSubtotal();
        var desconto = CalcularValorDesconto();
        return new(subtotal.Valor - desconto.Valor);
    }

    public ResumoPrecoPedido ObterResumoPreco()
    {
        var subtotal = CalcularSubtotal();
        var percentual = CalcularPercentualDesconto();
        var desconto = CalcularValorDesconto();
        var total = CalcularTotal();
        return new ResumoPrecoPedido(subtotal, percentual, desconto, total);
    }

    public void Atualizar(List<ItemCardapio> itensCardapio)
    {
        if (Status == StatusPedido.Finalizado)
            throw new PedidoFinalizadoException("Não é possível alterar um pedido finalizado.");

        if (itensCardapio is null || itensCardapio.Count == 0)
            throw new PedidoInvalidoException("O pedido deve conter ao menos um item.");

        var novosItens = itensCardapio
            .Select(item => new PedidoItem(
                Guid.NewGuid(),
                item.Id,
                item.Nome,
                item.Categoria,
                item.Preco))
            .ToList();

        SincronizarItens(novosItens);
    }

    public void Atualizar(List<PedidoItem> novosItens)
    {
        if (Status == StatusPedido.Finalizado)
            throw new PedidoFinalizadoException("Não é possível alterar um pedido finalizado.");

        if (novosItens is null || novosItens.Count == 0)
            throw new PedidoInvalidoException("O pedido deve conter ao menos um item.");

        SincronizarItens(novosItens);
    }

    public void RemoverItem(Guid pedidoItemId)
    {
        if (Status == StatusPedido.Finalizado)
            throw new PedidoFinalizadoException("Não é possível remover item de um pedido finalizado.");

        var item = Itens.FirstOrDefault(x => x.Id == pedidoItemId);
        if (item is null)
            throw new PedidoInvalidoException("Item do pedido não encontrado.");

        Itens.Remove(item);

        Validar();
    }

    public void Finalizar()
    {
        if (Status == StatusPedido.Finalizado)
            throw new PedidoFinalizadoException("O pedido já está finalizado.");

        Validar();
        Status = StatusPedido.Finalizado;
    }

    private void SincronizarItens(List<PedidoItem> novosItens)
    {
        var itensAtuaisPorCategoria = Itens.ToDictionary(item => item.Categoria, item => item);
        var itensAtualizados = new List<PedidoItem>(novosItens.Count);

        foreach (var novo in novosItens)
        {
            if (itensAtuaisPorCategoria.TryGetValue(novo.Categoria, out var atual) &&
                atual.ItemCardapioId == novo.ItemCardapioId)
            {
                itensAtualizados.Add(atual);
                continue;
            }

            itensAtualizados.Add(novo);
        }

        Itens = itensAtualizados;
        Validar();
    }
}
