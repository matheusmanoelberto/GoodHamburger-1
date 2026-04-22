namespace GoodHamburger.Domain.ValueObjects;

public sealed record ResumoPrecoPedido(
    Dinheiro Subtotal,
    int PercentualDesconto,
    Dinheiro ValorDesconto,
    Dinheiro Total);
