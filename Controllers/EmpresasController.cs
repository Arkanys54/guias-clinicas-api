#nullable enable
using GuiasClinicasAPI.Context;
using System.Security.Claims;
using GuiasClinicasAPI.DTOs;
using GuiasClinicasAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GuiasClinicasAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class EmpresasController : ControllerBase
    {
        private readonly AppDbContext _context;

        public EmpresasController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/Empresas
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<IEnumerable<EmpresaResponseDTO>>> GetEmpresas()
        {
            var empresas = await _context.Empresas
                .Include(e => e.Usuarios)
                .Select(e => new EmpresaResponseDTO
                {
                    Id = e.Id,
                    Nombre = e.Nombre,
                    NIT = e.NIT,
                    Direccion = e.Direccion,
                    Telefono = e.Telefono,
                    Email = e.Email,
                    Activa = e.Activa,
                    FechaRegistro = e.FechaRegistro,
                    TotalUsuarios = e.Usuarios.Count
                })
                .ToListAsync();

            return Ok(empresas);
        }

        // GET: api/Empresas/5
        [HttpGet("{id}")]
        [Authorize(Roles = "Admin,Empresa")]
        public async Task<ActionResult<EmpresaResponseDTO>> GetEmpresa(int id)
        {
            var usuarioActual = await ObtenerUsuarioActualAsync();
            if (usuarioActual == null)
                return Unauthorized(new { mensaje = "Token inválido o expirado." });

            if (User.IsInRole("Empresa") && usuarioActual.EmpresaId != id)
                return Forbid();

            var empresa = await _context.Empresas
                .Include(e => e.Usuarios)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (empresa == null)
                return NotFound(new { mensaje = "Empresa no encontrada." });

            return Ok(new EmpresaResponseDTO
            {
                Id = empresa.Id,
                Nombre = empresa.Nombre,
                NIT = empresa.NIT,
                Direccion = empresa.Direccion,
                Telefono = empresa.Telefono,
                Email = empresa.Email,
                Activa = empresa.Activa,
                FechaRegistro = empresa.FechaRegistro,
                TotalUsuarios = empresa.Usuarios.Count
            });
        }

        // POST: api/Empresas
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<EmpresaResponseDTO>> PostEmpresa(EmpresaCreateUpdateDTO dto)
        {
            // Validar NIT duplicado si se proporcionó
            if (!string.IsNullOrWhiteSpace(dto.NIT))
            {
                bool nitExiste = await _context.Empresas
                    .AnyAsync(e => e.NIT == dto.NIT.Trim());

                if (nitExiste)
                    return Conflict(new { mensaje = "Ya existe una empresa registrada con ese NIT." });
            }

            var empresa = new Empresas
            {
                Nombre = dto.Nombre.Trim(),
                NIT = dto.NIT != null ? dto.NIT.Trim() : null,
                Direccion = dto.Direccion != null ? dto.Direccion.Trim() : null,
                Telefono = dto.Telefono != null ? dto.Telefono.Trim() : null,
                Email = dto.Email != null ? dto.Email.Trim().ToLower() : null,
                Activa = dto.Activa,
                FechaRegistro = DateTime.UtcNow
            };

            _context.Empresas.Add(empresa);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetEmpresa), new { id = empresa.Id }, new EmpresaResponseDTO
            {
                Id = empresa.Id,
                Nombre = empresa.Nombre,
                NIT = empresa.NIT,
                Direccion = empresa.Direccion,
                Telefono = empresa.Telefono,
                Email = empresa.Email,
                Activa = empresa.Activa,
                FechaRegistro = empresa.FechaRegistro,
                TotalUsuarios = 0
            });
        }

        // PUT: api/Empresas/5
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> PutEmpresa(int id, EmpresaCreateUpdateDTO dto)
        {
            var empresa = await _context.Empresas.FindAsync(id);
            if (empresa == null)
                return NotFound(new { mensaje = "Empresa no encontrada." });

            // Validar NIT duplicado en otra empresa
            if (!string.IsNullOrWhiteSpace(dto.NIT))
            {
                bool nitDuplicado = await _context.Empresas
                    .AnyAsync(e => e.NIT == dto.NIT.Trim() && e.Id != id);

                if (nitDuplicado)
                    return Conflict(new { mensaje = "El NIT ya está en uso por otra empresa." });
            }

            empresa.Nombre = dto.Nombre.Trim();
            empresa.NIT = dto.NIT != null ? dto.NIT.Trim() : null;
            empresa.Direccion = dto.Direccion != null ? dto.Direccion.Trim() : null;
            empresa.Telefono = dto.Telefono != null ? dto.Telefono.Trim() : null;
            empresa.Email = dto.Email != null ? dto.Email.Trim().ToLower() : null;
            empresa.Activa = dto.Activa;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!EmpresaExiste(id))
                    return NotFound(new { mensaje = "Empresa no encontrada." });
                throw;
            }

            return NoContent();
        }

        // DELETE: api/Empresas/5  (borrado lógico)
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteEmpresa(int id)
        {
            var empresa = await _context.Empresas
                .Include(e => e.Usuarios)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (empresa == null)
                return NotFound(new { mensaje = "Empresa no encontrada." });

            if (empresa.Usuarios.Any(u => u.Activo))
                return BadRequest(new { mensaje = "No se puede eliminar una empresa con usuarios activos." });

            // Borrado lógico
            empresa.Activa = false;
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // GET: api/Empresas/5/usuarios
        [HttpGet("{id}/usuarios")]
        [Authorize(Roles = "Admin,Empresa")]
        public async Task<ActionResult<IEnumerable<UsuarioResponseDTO>>> GetUsuariosDeEmpresa(int id)
        {
            var usuarioActual = await ObtenerUsuarioActualAsync();
            if (usuarioActual == null)
                return Unauthorized(new { mensaje = "Token inválido o expirado." });

            if (User.IsInRole("Empresa") && usuarioActual.EmpresaId != id)
                return Forbid();

            bool empresaExiste = await _context.Empresas.AnyAsync(e => e.Id == id);
            if (!empresaExiste)
                return NotFound(new { mensaje = "Empresa no encontrada." });

            var usuarios = await _context.Usuarios
                .Where(u => u.EmpresaId == id)
                .Select(u => new UsuarioResponseDTO
                {
                    Id = u.Id,
                    EmpresaId = u.EmpresaId,
                    NombreEmpresa = u.Empresa.Nombre,
                    Nombre = u.Nombre,
                    Apellido = u.Apellido,
                    Email = u.Email,
                    Rol = u.Rol,
                    Activo = u.Activo,
                    FechaRegistro = u.FechaRegistro,
                    UltimoAcceso = u.UltimoAcceso
                })
                .ToListAsync();

            return Ok(usuarios);
        }

        private bool EmpresaExiste(int id) =>
            _context.Empresas.Any(e => e.Id == id);

        private async Task<Usuarios?> ObtenerUsuarioActualAsync()
        {
            var claim = User.FindFirst(ClaimTypes.NameIdentifier) ?? User.FindFirst("sub");
            if (claim == null || !int.TryParse(claim.Value, out var usuarioId))
                return null;

            return await _context.Usuarios.FirstOrDefaultAsync(u => u.Id == usuarioId && u.Activo);
        }
    }
}
