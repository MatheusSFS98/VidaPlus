using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VidaPlus.Models;

namespace VidaPlus.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PrescricoesController : ControllerBase
    {
        private readonly HospitalContext _context;

        public PrescricoesController(HospitalContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Prescricao>>> GetPrescricoes()
        {
            return await _context.Prescricoes
                .Include(p => p.Consulta)
                .Include(p => p.Profissional)
                .Include(p => p.Itens)
                .ToListAsync();
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<Prescricao>> GetPrescricao(int id)
        {
            var prescricao = await _context.Prescricoes
                .Include(p => p.Consulta)
                .Include(p => p.Profissional)
                .Include(p => p.Itens)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (prescricao == null)
                return NotFound();

            return prescricao;
        }

        [HttpPost]
        public async Task<ActionResult<Prescricao>> PostPrescricao(Prescricao prescricao)
        {
            _context.Prescricoes.Add(prescricao);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetPrescricao), new { id = prescricao.Id }, prescricao);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> PutPrescricao(int id, Prescricao prescricao)
        {
            if (id != prescricao.Id)
                return BadRequest();

            _context.Entry(prescricao).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Prescricoes.Any(e => e.Id == id))
                    return NotFound();
                else
                    throw;
            }

            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeletePrescricao(int id)
        {
            var prescricao = await _context.Prescricoes.FindAsync(id);
            if (prescricao == null)
                return NotFound();

            _context.Prescricoes.Remove(prescricao);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
