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
    public class RecomendacionesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public RecomendacionesController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/Recomendaciones
        [HttpGet]
        [Authorize(Roles = "Admin,Empresa,Usuario")]
        public async Task<ActionResult<IEnumerable<Recomendaciones>>> GetRecomendaciones()
        {
            return await _context.Recomendaciones.ToListAsync();
        }

        // GET: api/Recomendaciones/5
        [HttpGet("{id}")]
        [Authorize(Roles = "Admin,Empresa,Usuario")]
        public async Task<ActionResult<Recomendaciones>> GetRecomendaciones(int id)
        {
            var recomendaciones = await _context.Recomendaciones.FindAsync(id);

            if (recomendaciones == null)
                return NotFound();

            return recomendaciones;
        }

        // POST: api/Recomendaciones
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<Recomendaciones>> PostRecomendaciones(Recomendaciones recomendaciones)
        {
            _context.Recomendaciones.Add(recomendaciones);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetRecomendaciones", new { id = recomendaciones.Id }, recomendaciones);
        }

        // PUT: api/Recomendaciones/5
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> PutRecomendaciones(int id, Recomendaciones recomendaciones)
        {
            if (id != recomendaciones.Id)
                return BadRequest();

            _context.Entry(recomendaciones).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!RecomendacionesExists(id))
                    return NotFound();
                throw;
            }

            return NoContent();
        }

        // DELETE: api/Recomendaciones/5
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteRecomendaciones(int id)
        {
            var recomendaciones = await _context.Recomendaciones.FindAsync(id);
            if (recomendaciones == null)
                return NotFound();

            _context.Recomendaciones.Remove(recomendaciones);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool RecomendacionesExists(int id) =>
            _context.Recomendaciones.Any(e => e.Id == id);
    }
}
