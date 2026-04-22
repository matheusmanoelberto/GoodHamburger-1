using GoodHamburger.Domain.Enums;

namespace GoodHamburger.Domain.Entities;

public class PedidoItem
{
    private PedidoItem() { }

    public PedidoItem(Guid id, Guid itemCardapioId, string nomeItem, TipoCategoria categoria, decimal precoUnitario)
    {
        Id = id;
        ItemCardapioId = itemCardapioId;
        NomeItem = nomeItem;
        Categoria = categoria;
        PrecoUnitario = precoUnitario;
    }

    public Guid Id { get; private set; }
    public Guid ItemCardapioId { get; private set; }
    public string NomeItem { get; private set; } = string.Empty;
    public TipoCategoria Categoria { get; private set; }
    public decimal PrecoUnitario { get; private set; }
}

