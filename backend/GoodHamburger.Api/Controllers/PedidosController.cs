using GoodHamburger.Application.UseCases.Pedidos.Atualizar;
using GoodHamburger.Application.UseCases.Pedidos.Criar;
using GoodHamburger.Application.UseCases.Pedidos.Finalizar;
using GoodHamburger.Application.UseCases.Pedidos.ObterPorId;
using GoodHamburger.Application.UseCases.Pedidos.ObterTodos;
using GoodHamburger.Application.UseCases.Pedidos.PreVisualizar;
using GoodHamburger.Application.UseCases.Pedidos.RemoverItem;
using GoodHamburger.Application.UseCases.Pedidos.Remover;
using Microsoft.AspNetCore.Mvc;

namespace GoodHamburger.Api.Controllers;

[ApiController]
[Route("api/pedidos")]
public sealed class PedidosController(
    ICriarPedidoUseCase criarPedidoUseCase,
    IPreVisualizarPedidoUseCase preVisualizarPedidoUseCase,
    IObterTodosPedidosUseCase obterTodosPedidosUseCase,
    IObterPedidoPorIdUseCase obterPedidoPorIdUseCase,
    IAtualizarPedidoUseCase atualizarPedidoUseCase,
    IRemoverItemPedidoUseCase removerItemPedidoUseCase,
    IFinalizarPedidoUseCase finalizarPedidoUseCase,
    IRemoverPedidoUseCase removerPedidoUseCase) : ControllerBase
{
    [HttpPost("pre-visualizar")]
    public async Task<ActionResult<PreVisualizarPedidoResponse>> PreVisualizar([FromBody] PreVisualizarPedidoRequest request, CancellationToken cancellationToken)
    {
        var response = await preVisualizarPedidoUseCase.ExecutarAsync(request, cancellationToken);
        return Ok(response);
    }

    [HttpPost]
    public async Task<ActionResult<CriarPedidoResponse>> Post([FromBody] CriarPedidoRequest request, CancellationToken cancellationToken)
    {
        var response = await criarPedidoUseCase.ExecutarAsync(request, cancellationToken);
        return Created($"/api/pedidos/{response.Id}", response);
    }

    [HttpGet]
    public async Task<ActionResult<List<ObterTodosPedidosResponse>>> Get(CancellationToken cancellationToken)
    {
        var response = await obterTodosPedidosUseCase.ExecutarAsync(cancellationToken);
        return Ok(response);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ObterPedidoPorIdResponse>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var response = await obterPedidoPorIdUseCase.ExecutarAsync(id, cancellationToken);
        return Ok(response);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<AtualizarPedidoResponse>> Put(Guid id, [FromBody] AtualizarPedidoRequest request, CancellationToken cancellationToken)
    {
        var response = await atualizarPedidoUseCase.ExecutarAsync(id, request, cancellationToken);
        return Ok(response);
    }

    [HttpDelete("{pedidoId:guid}/itens/{pedidoItemId:guid}")]
    public async Task<ActionResult<RemoverItemPedidoResponse>> DeleteItem(Guid pedidoId, Guid pedidoItemId, CancellationToken cancellationToken)
    {
        var response = await removerItemPedidoUseCase.ExecutarAsync(pedidoId, pedidoItemId, cancellationToken);
        return Ok(response);
    }

    [HttpPatch("{id:guid}/finalizar")]
    public async Task<ActionResult<FinalizarPedidoResponse>> Finalizar(Guid id, CancellationToken cancellationToken)
    {
        var response = await finalizarPedidoUseCase.ExecutarAsync(id, cancellationToken);
        return Ok(response);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await removerPedidoUseCase.ExecutarAsync(id, cancellationToken);
        return NoContent();
    }
}
