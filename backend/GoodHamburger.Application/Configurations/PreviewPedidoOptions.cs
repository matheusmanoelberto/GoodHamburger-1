namespace GoodHamburger.Application.Configurations;

public sealed class PreviewPedidoOptions
{
    public const string SectionName = "PreviewPedido";
    public int TtlMinutos { get; init; } = 10;
}
