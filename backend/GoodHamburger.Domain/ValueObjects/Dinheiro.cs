namespace GoodHamburger.Domain.ValueObjects;

public readonly record struct Dinheiro
{
    public decimal Valor { get; }

    public Dinheiro(decimal valor)
    {
        Valor = Math.Round(valor, 2, MidpointRounding.AwayFromZero);
    }

    public static Dinheiro Zero => new(0m);

    public static Dinheiro operator +(Dinheiro a, Dinheiro b) => new(a.Valor + b.Valor);
    public static Dinheiro operator -(Dinheiro a, Dinheiro b) => new(a.Valor - b.Valor);
    public static implicit operator decimal(Dinheiro d) => d.Valor;
    public override string ToString() => Valor.ToString("0.00");
}
