using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GuiasClinicasAPI.Context;
using GuiasClinicasAPI.Models;

namespace GuiasClinicasAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class HallazgosController : ControllerBase
    {
        private readonly AppDbContext _context;

        public HallazgosController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/Hallazgos
        [HttpGet]
        [Authorize(Roles = "Admin,Empresa,Usuario")]
        public async Task<ActionResult<IEnumerable<Hallazgos>>> GetHallazgos()
        {
            return await _context.Hallazgos.ToListAsync();
        }

        // GET: api/Hallazgos/5
        [HttpGet("{id}")]
        [Authorize(Roles = "Admin,Empresa,Usuario")]
        public async Task<ActionResult<Hallazgos>> GetHallazgos(int id)
        {
            var hallazgos = await _context.Hallazgos.FindAsync(id);

            if (hallazgos == null)
                return NotFound();

            return hallazgos;
        }

        // POST: api/Hallazgos
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<Hallazgos>> PostHallazgos(Hallazgos hallazgos)
        {
            _context.Hallazgos.Add(hallazgos);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetHallazgos", new { id = hallazgos.Id }, hallazgos);
        }

        // PUT: api/Hallazgos/5
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> PutHallazgos(int id, Hallazgos hallazgos)
        {
            if (id != hallazgos.Id)
                return BadRequest();

            _context.Entry(hallazgos).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!HallazgosExists(id))
                    return NotFound();
                throw;
            }

            return NoContent();
        }

        // DELETE: api/Hallazgos/5
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteHallazgos(int id)
        {
            var hallazgos = await _context.Hallazgos.FindAsync(id);
            if (hallazgos == null)
                return NotFound();

            _context.Hallazgos.Remove(hallazgos);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool HallazgosExists(int id) =>
            _context.Hallazgos.Any(e => e.Id == id);
    }
}