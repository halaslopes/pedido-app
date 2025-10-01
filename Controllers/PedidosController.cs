using GestaoDePedidos.Services;
using Microsoft.AspNetCore.Mvc;

namespace GestaoDePedidos.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PedidosController : ControllerBase
    {
        private readonly PedidoService _pedidoService;
        public PedidosController(PedidoService pedidoService)
        {
            _pedidoService = pedidoService;
        }

        [HttpGet("{produtoId}/calcular-preco")]
        public async Task<IActionResult> CalcularPreco(int produtoId, [FromQuery] int qtd)
        {
            var (preco, desconto) = await _pedidoService.CalcularPrecoFinalAsync(produtoId, qtd);
            return Ok(new { ProdutoId = produtoId, PrecoUnitario = preco, Desconto = desconto });
        }

        [HttpPost("{pedidoId}/reservar-estoque")]
        public async Task<IActionResult> ReservarEstoque(int pedidoId, [FromQuery] int produtoId, [FromQuery] int qtd)
        {
            var resultado = await _pedidoService.ReservarEstoqueAsync(pedidoId, produtoId, qtd);
            if (resultado != "OK") return BadRequest(resultado);
            return Ok(resultado);
        }

        [HttpPost("{pedidoId}/confirmar")]
        public async Task<IActionResult> ConfirmarPedido(int pedidoId)
        {
            var resultado = await _pedidoService.ConfirmarPedidoAsync(pedidoId);
            if (resultado != "OK") return BadRequest(resultado);
            return Ok(resultado);
        }

        [HttpPost("{pedidoId}/cancelar")]
        public async Task<IActionResult> CancelarPedido(int pedidoId)
        {
            var resultado = await _pedidoService.CancelarPedidoAsync(pedidoId);
            if (resultado != "OK") return BadRequest(resultado);
            return Ok(resultado);
        }
    }

}
