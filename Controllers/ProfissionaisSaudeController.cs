using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VidaPlus.Models;

namespace VidaPlus.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProfissionaisSaudeController : ControllerBase
    {
        private readonly HospitalContext _context;

        public ProfissionaisSaudeController(HospitalContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProfissionalSaude>>> GetProfissionais()
        {
            return await _context.ProfissionaisSaude
                .Include(p => p.Usuario)
                .ToListAsync();
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<ProfissionalSaude>> GetProfissional(int id)
        {
            var profissional = await _context.ProfissionaisSaude
                .Include(p => p.Usuario)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (profissional == null)
                return NotFound();

            return profissional;
        }

        [HttpPost]
        public async Task<ActionResult<ProfissionalSaude>> PostProfissional(ProfissionalSaude profissional)
        {
            _context.ProfissionaisSaude.Add(profissional);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetProfissional), new { id = profissional.Id }, profissional);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> PutProfissional(int id, ProfissionalSaude profissional)
        {
            if (id != profissional.Id)
                return BadRequest();

            _context.Entry(profissional).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.ProfissionaisSaude.Any(e => e.Id == id))
                    return NotFound();
                else
                    throw;
            }

            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteProfissional(int id)
        {
            var profissional = await _context.ProfissionaisSaude.FindAsync(id);
            if (profissional == null)
                return NotFound();

            _context.ProfissionaisSaude.Remove(profissional);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
