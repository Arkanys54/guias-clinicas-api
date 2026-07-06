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
    public class ReglasController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ReglasController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/Reglas
        [HttpGet]
        [Authorize(Roles = "Admin,Empresa,Usuario")]
        public async Task<ActionResult<IEnumerable<Reglas>>> GetReglas()
        {
            return await _context.Reglas.ToListAsync();
        }

        // GET: api/Reglas/5
        [HttpGet("{id}")]
        [Authorize(Roles = "Admin,Empresa,Usuario")]
        public async Task<ActionResult<Reglas>> GetReglas(int id)
        {
            var reglas = await _context.Reglas.FindAsync(id);

            if (reglas == null)
                return NotFound();

            return reglas;
        }

        // POST: api/Reglas
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<Reglas>> PostReglas(Reglas reglas)
        {
            _context.Reglas.Add(reglas);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetReglas", new { id = reglas.Id }, reglas);
        }

        // PUT: api/Reglas/5
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> PutReglas(int id, Reglas reglas)
        {
            if (id != reglas.Id)
                return BadRequest();

            _context.Entry(reglas).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ReglasExists(id))
                    return NotFound();
                throw;
            }

            return NoContent();
        }

        // DELETE: api/Reglas/5
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteReglas(int id)
        {
            var reglas = await _context.Reglas.FindAsync(id);
            if (reglas == null)
                return NotFound();

            _context.Reglas.Remove(reglas);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool ReglasExists(int id) =>
            _context.Reglas.Any(e => e.Id == id);
    }
}