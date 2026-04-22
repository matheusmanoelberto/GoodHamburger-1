using GoodHamburger.Domain.Enums;
using GoodHamburger.Domain.Exceptions;

namespace GoodHamburger.Domain.Entities;

public class ItemCardapio
{
    private ItemCardapio() { }

    public ItemCardapio(Guid id, string nome, decimal preco, TipoCategoria categoria, bool ativo)
    {
        if (string.IsNullOrWhiteSpace(nome))
            throw new ItemCardapioInvalidoException("Nome do item do cardápio é obrigatório.");

        if (preco <= 0)
            throw new ItemCardapioInvalidoException("Preço do item do cardápio deve ser maior que zero.");

        if (!Enum.IsDefined(categoria))
            throw new ItemCardapioInvalidoException("Categoria do item do cardápio é inválida.");

        Id = id;
        Nome = nome.Trim();
        Preco = preco;
        Categoria = categoria;
        Ativo = ativo;
    }

    public Guid Id { get; private set; }
    public string Nome { get; private set; } = string.Empty;
    public decimal Preco { get; private set; }
    public TipoCategoria Categoria { get; private set; }
    public bool Ativo { get; private set; }

    public void Ativar() => Ativo = true;
    public void Desativar() => Ativo = false;
}
