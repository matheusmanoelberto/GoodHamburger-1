namespace GoodHamburger.Domain.Exceptions;

public sealed class PedidoNaoEncontradoException(string mensagem) : ExcecaoDominio(mensagem);
