using GestaoDePedidos.Models;
using GestaoDePedidos.Services;
using Microsoft.AspNetCore.Mvc;

namespace GestaoDePedidos.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProdutosController : ControllerBase
    {
        private readonly ProdutoService _produtoService;
        public ProdutosController(ProdutoService produtoService)
        {
            _produtoService = produtoService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll() => Ok(await _produtoService.GetAllAsync());

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var produto = await _produtoService.GetByIdAsync(id);
            if (produto == null) return NotFound();
            return Ok(produto);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Produto produto)
        {
            var id = await _produtoService.CreateAsync(produto);
            produto.Id = id;
            return CreatedAtAction(nameof(GetById), new { id }, produto);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Produto produto)
        {
            produto.Id = id;
            var updated = await _produtoService.UpdateAsync(produto);
            if (!updated) return NotFound();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _produtoService.DeleteAsync(id);
            if (!deleted) return NotFound();
            return NoContent();
        }
    }

}
