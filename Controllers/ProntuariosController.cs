using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VidaPlus.Models;

namespace VidaPlus.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProntuariosController : ControllerBase
    {
        private readonly HospitalContext _context;

        public ProntuariosController(HospitalContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Prontuario>>> GetProntuarios()
        {
            return await _context.Prontuarios
                .Include(p => p.Paciente)
                .Include(p => p.Registros)
                .ToListAsync();
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<Prontuario>> GetProntuario(int id)
        {
            var prontuario = await _context.Prontuarios
                .Include(p => p.Paciente)
                .Include(p => p.Registros)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (prontuario == null)
                return NotFound();

            return prontuario;
        }

        [HttpPost]
        public async Task<ActionResult<Prontuario>> PostProntuario(Prontuario prontuario)
        {
            _context.Prontuarios.Add(prontuario);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetProntuario), new { id = prontuario.Id }, prontuario);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> PutProntuario(int id, Prontuario prontuario)
        {
            if (id != prontuario.Id)
                return BadRequest();

            _context.Entry(prontuario).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Prontuarios.Any(e => e.Id == id))
                    return NotFound();
                else
                    throw;
            }

            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteProntuario(int id)
        {
            var prontuario = await _context.Prontuarios.FindAsync(id);
            if (prontuario == null)
                return NotFound();

            _context.Prontuarios.Remove(prontuario);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
