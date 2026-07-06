using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GuiasClinicasAPI.Context;
using GuiasClinicasAPI.DTOs;
using GuiasClinicasAPI.DTOs.Casos_Clinicoas_DTOs;
using GuiasClinicasAPI.Models;

namespace GuiasClinicasAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class GuiaClinicasController : ControllerBase
    {
        private readonly AppDbContext _context;

        public GuiaClinicasController(AppDbContext context)
        {
            _context = context;
        }

        // ─────────────────────────────────────────────────────────────────────
        // GET: api/GuiaClinicas
        // Lista todas las guías con el total de casos vinculados.
        // ─────────────────────────────────────────────────────────────────────
        [HttpGet]
        [Authorize(Roles = "Admin,Empresa,Usuario")]
        public async Task<ActionResult<IEnumerable<GuiaClinicaResumenDto>>> GetGuiasClinicas()
        {
            var guias = await _context.GuiasClinicas
                .Include(g => g.CasosClinicos)
                .Select(g => new GuiaClinicaResumenDto
                {
                    Id = g.Id,
                    Titulo = g.Titulo,
                    Descripcion = g.Descripcion,
                    EnlaceDocumento = g.EnlaceDocumento,
                    NivelEvidencia = g.NivelEvidencia,
                    FechaActualizacion = g.FechaActualizacion,
                    TotalCasos = g.CasosClinicos.Count(c => c.Activo)
                })
                .OrderBy(g => g.Titulo)
                .ToListAsync();

            return Ok(guias);
        }

        // ─────────────────────────────────────────────────────────────────────
        // GET: api/GuiaClinicas/5
        // Detalle de una guía con la lista resumida de sus casos vinculados.
        // ─────────────────────────────────────────────────────────────────────
        [HttpGet("{id}")]
        [Authorize(Roles = "Admin,Empresa,Usuario")]
        public async Task<ActionResult<GuiaClinicaDetalleDto>> GetGuiaClinica(int id)
        {
            var guia = await _context.GuiasClinicas
                .Include(g => g.CasosClinicos)
                    .ThenInclude(c => c.Categoria)
                .FirstOrDefaultAsync(g => g.Id == id);

            if (guia == null)
                return NotFound(new { mensaje = "Guía clínica no encontrada." });

            return Ok(new GuiaClinicaDetalleDto
            {
                Id = guia.Id,
                Titulo = guia.Titulo,
                Descripcion = guia.Descripcion,
                EnlaceDocumento = guia.EnlaceDocumento,
                NivelEvidencia = guia.NivelEvidencia,
                FechaActualizacion = guia.FechaActualizacion,
                TotalCasos = guia.CasosClinicos.Count(c => c.Activo),
                Casos = guia.CasosClinicos
                    .Where(c => c.Activo)
                    .OrderBy(c => c.Titulo)
                    .Select(c => new CasoVinculadoDto
                    {
                        Id = c.Id,
                        Titulo = c.Titulo,
                        Enfoque = c.Enfoque,
                        Dificultad = c.Dificultad,
                        CategoriaNombre = c.Categoria.Nombre,
                        Activo = c.Activo
                    }).ToList()
            });
        }

        // ─────────────────────────────────────────────────────────────────────
        // GET: api/GuiaClinicas/5/casos
        // Devuelve los casos clínicos vinculados a esta guía en formato tarjeta.
        // ?soloActivos=false permite a Admin ver también los inactivos.
        // ─────────────────────────────────────────────────────────────────────
        [HttpGet("{id}/casos")]
        [Authorize(Roles = "Admin,Empresa,Usuario")]
        public async Task<ActionResult<IEnumerable<CasoClinicoResumenDto>>> GetCasosDeGuia(
            int id,
            [FromQuery] bool soloActivos = true)
        {
            bool guiaExiste = await _context.GuiasClinicas.AnyAsync(g => g.Id == id);
            if (!guiaExiste)
                return NotFound(new { mensaje = "Guía clínica no encontrada." });

            var query = _context.CasosClinicos
                .Include(c => c.Categoria)
                .Include(c => c.Respuestas)
                .Include(c => c.GuiaClinica)
                .Where(c => c.GuiaClinicaId == id);

            if (soloActivos || !User.IsInRole("Admin"))
                query = query.Where(c => c.Activo);

            var casos = await query
                .OrderByDescending(c => c.FechaCreacion)
                .Select(c => new CasoClinicoResumenDto
                {
                    Id = c.Id,
                    Titulo = c.Titulo,
                    Enfoque = c.Enfoque,
                    Dificultad = c.Dificultad,
                    Activo = c.Activo,
                    FechaCreacion = c.FechaCreacion,
                    CategoriaNombre = c.Categoria.Nombre,
                    TieneImagen = c.ImagenDatos != null && c.ImagenDatos.Length > 0,
                    TotalRespuestas = c.Respuestas.Count,
                    GuiaClinicaId = c.GuiaClinicaId,
                    GuiaClinicaTitulo = c.GuiaClinica != null ? c.GuiaClinica.Titulo : null
                })
                .ToListAsync();

            return Ok(casos);
        }

        // ─────────────────────────────────────────────────────────────────────
        // POST: api/GuiaClinicas
        // ─────────────────────────────────────────────────────────────────────
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<GuiaClinicaResumenDto>> PostGuiaClinica(GuiaClinicaCreateUpdateDto dto)
        {
            var guia = new GuiaClinica
            {
                Titulo = dto.Titulo.Trim(),
                Descripcion = dto.Descripcion?.Trim(),
                EnlaceDocumento = dto.EnlaceDocumento?.Trim(),
                NivelEvidencia = dto.NivelEvidencia?.Trim(),
                FechaActualizacion = DateTime.Now
            };

            _context.GuiasClinicas.Add(guia);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetGuiaClinica), new { id = guia.Id }, new GuiaClinicaResumenDto
            {
                Id = guia.Id,
                Titulo = guia.Titulo,
                Descripcion = guia.Descripcion,
                EnlaceDocumento = guia.EnlaceDocumento,
                NivelEvidencia = guia.NivelEvidencia,
                FechaActualizacion = guia.FechaActualizacion,
                TotalCasos = 0
            });
        }

        // ─────────────────────────────────────────────────────────────────────
        // PUT: api/GuiaClinicas/5
        // ─────────────────────────────────────────────────────────────────────
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> PutGuiaClinica(int id, GuiaClinicaCreateUpdateDto dto)
        {
            var guia = await _context.GuiasClinicas.FindAsync(id);
            if (guia == null)
                return NotFound(new { mensaje = "Guía clínica no encontrada." });

            guia.Titulo = dto.Titulo.Trim();
            guia.Descripcion = dto.Descripcion?.Trim();
            guia.EnlaceDocumento = dto.EnlaceDocumento?.Trim();
            guia.NivelEvidencia = dto.NivelEvidencia?.Trim();
            guia.FechaActualizacion = DateTime.Now;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        // ─────────────────────────────────────────────────────────────────────
        // DELETE: api/GuiaClinicas/5
        // Solo elimina si no tiene casos vinculados; si los tiene, rechaza con 409.
        // ─────────────────────────────────────────────────────────────────────
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteGuiaClinica(int id)
        {
            var guia = await _context.GuiasClinicas
                .Include(g => g.CasosClinicos)
                .FirstOrDefaultAsync(g => g.Id == id);

            if (guia == null)
                return NotFound(new { mensaje = "Guía clínica no encontrada." });

            if (guia.CasosClinicos.Any())
                return Conflict(new
                {
                    mensaje = $"No se puede eliminar la guía porque tiene {guia.CasosClinicos.Count} caso(s) vinculado(s). Desvincúlalos primero."
                });

            _context.GuiasClinicas.Remove(guia);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}