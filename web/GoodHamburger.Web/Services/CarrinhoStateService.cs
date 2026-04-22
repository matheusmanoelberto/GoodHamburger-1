namespace GoodHamburger.Web.Services;

public sealed record CarrinhoItemState(string CategoriaTipo, Guid ItemId, string Nome, decimal Preco, string CategoriaNome);

public sealed class CarrinhoStateService
{
    private readonly Dictionary<string, Dictionary<string, CarrinhoItemState>> _estadoPorContexto = [];

    public List<CarrinhoItemState> Obter(string contexto)
    {
        if (!_estadoPorContexto.TryGetValue(contexto, out var itens))
            return [];

        return itens.Values.ToList();
    }

    public void Salvar(string contexto, IEnumerable<CarrinhoItemState> itens)
    {
        _estadoPorContexto[contexto] = itens.ToDictionary(x => x.CategoriaTipo, x => x);
    }

    public void Limpar(string contexto)
    {
        _estadoPorContexto.Remove(contexto);
    }
}
