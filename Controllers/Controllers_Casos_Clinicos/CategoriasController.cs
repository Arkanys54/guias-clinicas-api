using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GuiasClinicasAPI.Context;
using GuiasClinicasAPI.DTOs;
using GuiasClinicasAPI.Models;
using GuiasClinicasAPI.DTOs.Casos_Clinicoas_DTOs;

namespace GuiasClinicasAPI.Controllers.Controllers_Casos_Clinicos
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CategoriasController : ControllerBase
    {
        private readonly AppDbContext _context;

        public CategoriasController(AppDbContext context)
        {
            _context = context;
        }

        // ─────────────────────────────────────────────────────────────────────
        // GET: api/Categorias
        // Todos los roles ven el listado de categorías activas.
        // ─────────────────────────────────────────────────────────────────────
        [HttpGet]
        [Authorize(Roles = "Admin,Empresa,Usuario")]
        public async Task<ActionResult<IEnumerable<CategoriaDto>>> GetCategorias(
            [FromQuery] bool soloActivas = true)
        {
            var query = _context.Categorias
                .Include(c => c.CasosClinicos)
                .AsQueryable();

            if (soloActivas)
                query = query.Where(c => c.Activa);

            var categorias = await query
                .Select(c => new CategoriaDto
                {
                    Id = c.Id,
                    Nombre = c.Nombre,
                    Descripcion = c.Descripcion,
                    Icono = c.Icono,
                    Activa = c.Activa,
                    TotalCasos = c.CasosClinicos.Count(cc => cc.Activo)
                })
                .OrderBy(c => c.Nombre)
                .ToListAsync();

            return Ok(categorias);
        }

        // ─────────────────────────────────────────────────────────────────────
        // GET: api/Categorias/5
        // ─────────────────────────────────────────────────────────────────────
        [HttpGet("{id}")]
        [Authorize(Roles = "Admin,Empresa,Usuario")]
        public async Task<ActionResult<CategoriaDto>> GetCategoria(int id)
        {
            var categoria = await _context.Categorias
                .Include(c => c.CasosClinicos)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (categoria == null)
                return NotFound(new { mensaje = "Categoría no encontrada." });

            return Ok(new CategoriaDto
            {
                Id = categoria.Id,
                Nombre = categoria.Nombre,
                Descripcion = categoria.Descripcion,
                Icono = categoria.Icono,
                Activa = categoria.Activa,
                TotalCasos = categoria.CasosClinicos.Count(cc => cc.Activo)
            });
        }

        // ─────────────────────────────────────────────────────────────────────
        // POST: api/Categorias
        // Solo Admin puede crear categorías.
        // ─────────────────────────────────────────────────────────────────────
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<CategoriaDto>> PostCategoria(CategoriaCreateDto dto)
        {
            bool existe = await _context.Categorias
                .AnyAsync(c => c.Nombre.ToLower() == dto.Nombre.ToLower());

            if (existe)
                return Conflict(new { mensaje = "Ya existe una categoría con ese nombre." });

            var categoria = new Categorias
            {
                Nombre = dto.Nombre.Trim(),
                Descripcion = dto.Descripcion?.Trim(),
                Icono = dto.Icono,
                Activa = true
            };

            _context.Categorias.Add(categoria);
            await _context.SaveChangesAsync();

            var result = new CategoriaDto
            {
                Id = categoria.Id,
                Nombre = categoria.Nombre,
                Descripcion = categoria.Descripcion,
                Icono = categoria.Icono,
                Activa = categoria.Activa,
                TotalCasos = 0
            };

            return CreatedAtAction(nameof(GetCategoria), new { id = categoria.Id }, result);
        }

        // ─────────────────────────────────────────────────────────────────────
        // PUT: api/Categorias/5
        // ─────────────────────────────────────────────────────────────────────
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> PutCategoria(int id, CategoriaUpdateDto dto)
        {
            var categoria = await _context.Categorias.FindAsync(id);
            if (categoria == null)
                return NotFound(new { mensaje = "Categoría no encontrada." });

            bool nombreDuplicado = await _context.Categorias
                .AnyAsync(c => c.Id != id && c.Nombre.ToLower() == dto.Nombre.ToLower());

            if (nombreDuplicado)
                return Conflict(new { mensaje = "Ya existe otra categoría con ese nombre." });

            categoria.Nombre = dto.Nombre.Trim();
            categoria.Descripcion = dto.Descripcion?.Trim();
            categoria.Icono = dto.Icono;
            categoria.Activa = dto.Activa;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        // ─────────────────────────────────────────────────────────────────────
        // DELETE: api/Categorias/5  (soft-delete: desactiva la categoría)
        // ─────────────────────────────────────────────────────────────────────
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteCategoria(int id)
        {
            var categoria = await _context.Categorias
                .Include(c => c.CasosClinicos)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (categoria == null)
                return NotFound(new { mensaje = "Categoría no encontrada." });

            if (categoria.CasosClinicos.Any())
            {
                // No eliminar físicamente si tiene casos; solo desactivar
                categoria.Activa = false;
                await _context.SaveChangesAsync();
                return Ok(new { mensaje = "Categoría desactivada porque contiene casos clínicos." });
            }

            _context.Categorias.Remove(categoria);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}