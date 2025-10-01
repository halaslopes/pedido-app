using GestaoDePedidos.Models;
using GestaoDePedidos.Services;
using Microsoft.AspNetCore.Mvc;

namespace GestaoDePedidos.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PromocoesController : ControllerBase
    {
        private readonly PromocaoService _promocaoService;
        public PromocoesController(PromocaoService promocaoService)
        {
            _promocaoService = promocaoService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll() => Ok(await _promocaoService.GetAllAsync());

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var promo = await _promocaoService.GetByIdAsync(id);
            if (promo == null) return NotFound();
            return Ok(promo);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Promocao promo)
        {
            var id = await _promocaoService.CreateAsync(promo);
            promo.Id = id;
            return CreatedAtAction(nameof(GetById), new { id }, promo);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Promocao promo)
        {
            promo.Id = id;
            var updated = await _promocaoService.UpdateAsync(promo);
            if (!updated) return NotFound();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _promocaoService.DeleteAsync(id);
            if (!deleted) return NotFound();
            return NoContent();
        }
    }

}
