using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VidaPlus.Models;

namespace VidaPlus.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UnidadesSaudeController : ControllerBase
    {
        private readonly HospitalContext _context;

        public UnidadesSaudeController(HospitalContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<UnidadeSaude>>> GetUnidades()
        {
            return await _context.UnidadesSaude.ToListAsync();
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<UnidadeSaude>> GetUnidade(int id)
        {
            var unidade = await _context.UnidadesSaude.FindAsync(id);
            if (unidade == null)
                return NotFound();

            return unidade;
        }

        [HttpPost]
        public async Task<ActionResult<UnidadeSaude>> PostUnidade(UnidadeSaude unidade)
        {
            _context.UnidadesSaude.Add(unidade);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetUnidade), new { id = unidade.Id }, unidade);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> PutUnidade(int id, UnidadeSaude unidade)
        {
            if (id != unidade.Id)
                return BadRequest();

            _context.Entry(unidade).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.UnidadesSaude.Any(e => e.Id == id))
                    return NotFound();
                else
                    throw;
            }

            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteUnidade(int id)
        {
            var unidade = await _context.UnidadesSaude.FindAsync(id);
            if (unidade == null)
                return NotFound();

            _context.UnidadesSaude.Remove(unidade);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
