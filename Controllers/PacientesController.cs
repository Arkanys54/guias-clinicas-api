using System.Security.Claims;
using GuiasClinicasAPI.Context;
using GuiasClinicasAPI.DTOs.EventosClinicos;
using GuiasClinicasAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GuiasClinicasAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class PacientesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public PacientesController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        [Authorize(Roles = "Admin,Empresa,Usuario")]
        public async Task<ActionResult<IEnumerable<PacienteResumenDto>>> GetPacientes(
            [FromQuery] int? medicoId = null,
            [FromQuery] bool? activo = null)
        {
            var usuarioActual = await ObtenerUsuarioActualAsync();
            if (usuarioActual == null)
                return Unauthorized(new { mensaje = "Token inválido o expirado." });

            var query = _context.Pacientes
                .AsNoTracking()
                .Include(p => p.MedicoResponsable)
                .AsQueryable();

            if (!User.IsInRole("Admin"))
                query = query.Where(p => p.EmpresaId == usuarioActual.EmpresaId);

            if (User.IsInRole("Usuario"))
                query = query.Where(p => p.MedicoResponsableId == usuarioActual.Id);

            if (medicoId.HasValue)
                query = query.Where(p => p.MedicoResponsableId == medicoId.Value);

            if (activo.HasValue)
                query = query.Where(p => p.Activo == activo.Value);

            var pacientes = await query
                .OrderBy(p => p.Nombre)
                .ThenBy(p => p.Apellido)
                .ToListAsync();

            return Ok(pacientes.Select(MapearPaciente));
        }

        [HttpGet("catalogo-simulacion")]
        [Authorize(Roles = "Admin,Empresa,Usuario")]
        public async Task<ActionResult<CatalogoSimulacionClinicaDto>> GetCatalogoSimulacion()
        {
            var usuarioActual = await ObtenerUsuarioActualAsync();
            if (usuarioActual == null)
                return Unauthorized(new { mensaje = "Token inválido o expirado." });

            var pacientesQuery = _context.Pacientes
                .AsNoTracking()
                .Include(p => p.MedicoResponsable)
                .Where(p => p.Activo);

            var medicosQuery = _context.Usuarios
                .AsNoTracking()
                .Where(u => u.Activo && (u.Rol == "Usuario" || u.Rol == "Empresa" || u.Rol == "Admin"));

            if (!User.IsInRole("Admin"))
            {
                pacientesQuery = pacientesQuery.Where(p => p.EmpresaId == usuarioActual.EmpresaId);
                medicosQuery = medicosQuery.Where(u => u.EmpresaId == usuarioActual.EmpresaId);
            }

            if (User.IsInRole("Usuario"))
            {
                pacientesQuery = pacientesQuery.Where(p => p.MedicoResponsableId == usuarioActual.Id);
                medicosQuery = medicosQuery.Where(u => u.Id == usuarioActual.Id);
            }

            var pacientes = await pacientesQuery
                .OrderBy(p => p.Nombre)
                .ThenBy(p => p.Apellido)
                .ToListAsync();

            var medicos = await medicosQuery
                .OrderBy(u => u.Nombre)
                .ThenBy(u => u.Apellido)
                .ToListAsync();

            return Ok(new CatalogoSimulacionClinicaDto
            {
                Pacientes = pacientes.Select(MapearPaciente).ToList(),
                Medicos = medicos.Select(m => new MedicoReferenciaDto
                {
                    Id = m.Id,
                    NombreCompleto = $"{m.Nombre} {m.Apellido}".Trim(),
                    Email = m.Email,
                    Rol = m.Rol
                }).ToList()
            });
        }

        [HttpGet("{id:int}")]
        [Authorize(Roles = "Admin,Empresa,Usuario")]
        public async Task<ActionResult<PacienteResumenDto>> GetPaciente(int id)
        {
            var usuarioActual = await ObtenerUsuarioActualAsync();
            if (usuarioActual == null)
                return Unauthorized(new { mensaje = "Token inválido o expirado." });

            var paciente = await _context.Pacientes
                .AsNoTracking()
                .Include(p => p.MedicoResponsable)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (paciente == null)
                return NotFound(new { mensaje = "Paciente no encontrado." });

            if (!User.IsInRole("Admin") && paciente.EmpresaId != usuarioActual.EmpresaId)
                return Forbid();

            if (User.IsInRole("Usuario") && paciente.MedicoResponsableId != usuarioActual.Id)
                return Forbid();

            return Ok(MapearPaciente(paciente));
        }

        [HttpPost]
        [Authorize(Roles = "Admin,Empresa")]
        public async Task<ActionResult<PacienteResumenDto>> PostPaciente(PacienteCreateUpdateDto dto)
        {
            var usuarioActual = await ObtenerUsuarioActualAsync();
            if (usuarioActual == null)
                return Unauthorized(new { mensaje = "Token inválido o expirado." });

            var empresaId = User.IsInRole("Admin") ? dto.EmpresaId : usuarioActual.EmpresaId;
            if (!User.IsInRole("Admin") && dto.EmpresaId != 0 && dto.EmpresaId != usuarioActual.EmpresaId)
                return BadRequest(new { mensaje = "No puedes crear pacientes en otra empresa." });

            var empresaExiste = await _context.Empresas.AnyAsync(e => e.Id == empresaId && e.Activa);
            if (!empresaExiste)
                return BadRequest(new { mensaje = "La empresa seleccionada no existe o está inactiva." });

            var medico = await _context.Usuarios
                .FirstOrDefaultAsync(u => u.Id == dto.MedicoResponsableId && u.Activo);
            if (medico == null)
                return BadRequest(new { mensaje = "El médico responsable no existe o está inactivo." });

            if (!User.IsInRole("Admin") && medico.EmpresaId != usuarioActual.EmpresaId)
                return BadRequest(new { mensaje = "El médico responsable debe pertenecer a la misma empresa." });

            var documentoDuplicado = await _context.Pacientes.AnyAsync(p =>
                p.EmpresaId == empresaId &&
                p.Documento == dto.Documento.Trim());

            if (documentoDuplicado)
                return Conflict(new { mensaje = "Ya existe un paciente con ese documento en la empresa." });

            var paciente = new Pacientes
            {
                EmpresaId = empresaId,
                MedicoResponsableId = dto.MedicoResponsableId,
                Nombre = dto.Nombre.Trim(),
                Apellido = dto.Apellido.Trim(),
                Documento = dto.Documento.Trim(),
                HistoriaClinica = dto.HistoriaClinica?.Trim(),
                Sexo = dto.Sexo?.Trim(),
                FechaNacimiento = dto.FechaNacimiento,
                Activo = dto.Activo,
                FechaRegistro = DateTime.UtcNow
            };

            _context.Pacientes.Add(paciente);
            await _context.SaveChangesAsync();

            await _context.Entry(paciente).Reference(p => p.MedicoResponsable).LoadAsync();

            return CreatedAtAction(nameof(GetPaciente), new { id = paciente.Id }, MapearPaciente(paciente));
        }

        [HttpPut("{id:int}")]
        [Authorize(Roles = "Admin,Empresa")]
        public async Task<IActionResult> PutPaciente(int id, PacienteCreateUpdateDto dto)
        {
            var usuarioActual = await ObtenerUsuarioActualAsync();
            if (usuarioActual == null)
                return Unauthorized(new { mensaje = "Token inválido o expirado." });

            var paciente = await _context.Pacientes.FindAsync(id);
            if (paciente == null)
                return NotFound(new { mensaje = "Paciente no encontrado." });

            if (!User.IsInRole("Admin") && paciente.EmpresaId != usuarioActual.EmpresaId)
                return Forbid();

            var empresaId = User.IsInRole("Admin") ? dto.EmpresaId : paciente.EmpresaId;

            var medico = await _context.Usuarios
                .FirstOrDefaultAsync(u => u.Id == dto.MedicoResponsableId && u.Activo);
            if (medico == null)
                return BadRequest(new { mensaje = "El médico responsable no existe o está inactivo." });

            if (!User.IsInRole("Admin") && medico.EmpresaId != usuarioActual.EmpresaId)
                return BadRequest(new { mensaje = "El médico responsable debe pertenecer a la misma empresa." });

            var documentoDuplicado = await _context.Pacientes.AnyAsync(p =>
                p.Id != id &&
                p.EmpresaId == empresaId &&
                p.Documento == dto.Documento.Trim());

            if (documentoDuplicado)
                return Conflict(new { mensaje = "Ya existe otro paciente con ese documento en la empresa." });

            paciente.EmpresaId = empresaId;
            paciente.MedicoResponsableId = dto.MedicoResponsableId;
            paciente.Nombre = dto.Nombre.Trim();
            paciente.Apellido = dto.Apellido.Trim();
            paciente.Documento = dto.Documento.Trim();
            paciente.HistoriaClinica = dto.HistoriaClinica?.Trim();
            paciente.Sexo = dto.Sexo?.Trim();
            paciente.FechaNacimiento = dto.FechaNacimiento;
            paciente.Activo = dto.Activo;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Admin,Empresa")]
        public async Task<IActionResult> DeletePaciente(int id)
        {
            var usuarioActual = await ObtenerUsuarioActualAsync();
            if (usuarioActual == null)
                return Unauthorized(new { mensaje = "Token inválido o expirado." });

            var paciente = await _context.Pacientes.FindAsync(id);
            if (paciente == null)
                return NotFound(new { mensaje = "Paciente no encontrado." });

            if (!User.IsInRole("Admin") && paciente.EmpresaId != usuarioActual.EmpresaId)
                return Forbid();

            paciente.Activo = false;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        private async Task<Usuarios?> ObtenerUsuarioActualAsync()
        {
            var claim = User.FindFirst(ClaimTypes.NameIdentifier) ?? User.FindFirst("sub");
            if (claim == null || !int.TryParse(claim.Value, out var usuarioId))
                return null;

            return await _context.Usuarios.FirstOrDefaultAsync(u => u.Id == usuarioId && u.Activo);
        }

        private static PacienteResumenDto MapearPaciente(Pacientes paciente)
        {
            return new PacienteResumenDto
            {
                Id = paciente.Id,
                EmpresaId = paciente.EmpresaId,
                NombreCompleto = $"{paciente.Nombre} {paciente.Apellido}".Trim(),
                Documento = paciente.Documento,
                HistoriaClinica = paciente.HistoriaClinica,
                Sexo = paciente.Sexo,
                FechaNacimiento = paciente.FechaNacimiento,
                Edad = CalcularEdad(paciente.FechaNacimiento),
                Activo = paciente.Activo,
                MedicoResponsableId = paciente.MedicoResponsableId,
                MedicoResponsableNombre = $"{paciente.MedicoResponsable?.Nombre} {paciente.MedicoResponsable?.Apellido}".Trim(),
                FechaRegistro = paciente.FechaRegistro
            };
        }

        private static int? CalcularEdad(DateTime? fechaNacimiento)
        {
            if (!fechaNacimiento.HasValue)
                return null;

            var hoy = DateTime.Today;
            var edad = hoy.Year - fechaNacimiento.Value.Year;

            if (fechaNacimiento.Value.Date > hoy.AddYears(-edad))
                edad--;

            return edad;
        }
    }
}

