namespace GoodHamburger.Domain.Exceptions;

public sealed class PedidoInvalidoException(string mensagem) : ExcecaoDominio(mensagem);
