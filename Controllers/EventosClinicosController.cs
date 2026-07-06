using System.Security.Claims;
using GuiasClinicasAPI.Context;
using GuiasClinicasAPI.DTOs.EventosClinicos;
using GuiasClinicasAPI.Models;
using GuiasClinicasAPI.Options;
using GuiasClinicasAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace GuiasClinicasAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class EventosClinicosController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IEventosClinicosService _eventosClinicosService;

        public EventosClinicosController(
            AppDbContext context,
            IConfiguration configuration,
            ILoggerFactory loggerFactory)
        {
            _context = context;
            var pushOptions = configuration
                .GetSection("PushNotifications")
                .Get<PushNotificationsOptions>() ?? new PushNotificationsOptions();

            var pushService = new PushNotificationService(
                context,
                new HttpClient(),
                Microsoft.Extensions.Options.Options.Create(pushOptions),
                loggerFactory.CreateLogger<PushNotificationService>());

            _eventosClinicosService = new EventosClinicosService(
                context,
                new BuscadorService(context),
                pushService);
        }

        [HttpPost("simular")]
        [Authorize(Roles = "Admin,Empresa")]
        public async Task<ActionResult<EventoClinicoDetalleDto>> SimularEvento(SimularEventoClinicoRequestDto dto)
        {
            var usuarioActual = await ObtenerUsuarioActualAsync();
            if (usuarioActual == null)
                return Unauthorized(new { mensaje = "Token inválido o expirado." });

            try
            {
                var detalle = await _eventosClinicosService.SimularEventoAsync(dto, usuarioActual, User.IsInRole("Admin"));
                return CreatedAtAction(nameof(GetEventoClinico), new { id = detalle.Id }, detalle);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }

        [HttpGet]
        [Authorize(Roles = "Admin,Empresa")]
        public async Task<ActionResult<IEnumerable<EventoClinicoResumenDto>>> GetEventosClinicos(
            [FromQuery] int? pacienteId = null,
            [FromQuery] int? medicoId = null,
            [FromQuery] string? estado = null,
            [FromQuery] bool? soloCriticos = null)
        {
            var usuarioActual = await ObtenerUsuarioActualAsync();
            if (usuarioActual == null)
                return Unauthorized(new { mensaje = "Token inválido o expirado." });

            var query = _context.EventosClinicos
                .AsNoTracking()
                .Include(e => e.Paciente)
                .Include(e => e.Medico)
                .Include(e => e.AlertasClinicas)
                .AsQueryable();

            if (!User.IsInRole("Admin"))
                query = query.Where(e => e.Paciente.EmpresaId == usuarioActual.EmpresaId);

            if (pacienteId.HasValue)
                query = query.Where(e => e.PacienteId == pacienteId.Value);

            if (medicoId.HasValue)
                query = query.Where(e => e.MedicoId == medicoId.Value);

            if (!string.IsNullOrWhiteSpace(estado))
                query = query.Where(e => e.Estado.ToLower() == estado.ToLower());

            if (soloCriticos == true)
                query = query.Where(e => e.EsCritico);

            var eventos = await query
                .OrderByDescending(e => e.FechaEvento)
                .ThenByDescending(e => e.Id)
                .ToListAsync();

            return Ok(eventos.Select(_eventosClinicosService.ConstruirResumenEvento));
        }

        [HttpGet("{id:int}")]
        [Authorize(Roles = "Admin,Empresa,Usuario")]
        public async Task<ActionResult<EventoClinicoDetalleDto>> GetEventoClinico(int id)
        {
            var usuarioActual = await ObtenerUsuarioActualAsync();
            if (usuarioActual == null)
                return Unauthorized(new { mensaje = "Token inválido o expirado." });

            var evento = await _context.EventosClinicos
                .AsNoTracking()
                .Include(e => e.Paciente)
                .Include(e => e.Medico)
                .Include(e => e.AlertasClinicas)
                    .ThenInclude(a => a.Paciente)
                .Include(e => e.AlertasClinicas)
                    .ThenInclude(a => a.Medico)
                .Include(e => e.AlertasClinicas)
                    .ThenInclude(a => a.AlgoritmoSugerido)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (evento == null)
                return NotFound(new { mensaje = "Evento clínico no encontrado." });

            if (!User.IsInRole("Admin") && evento.Paciente.EmpresaId != usuarioActual.EmpresaId)
                return Forbid();

            if (User.IsInRole("Usuario") && evento.MedicoId != usuarioActual.Id)
                return Forbid();

            return Ok(await _eventosClinicosService.ConstruirDetalleEventoAsync(evento));
        }

        private async Task<Usuarios?> ObtenerUsuarioActualAsync()
        {
            var claim = User.FindFirst(ClaimTypes.NameIdentifier) ?? User.FindFirst("sub");
            if (claim == null || !int.TryParse(claim.Value, out var usuarioId))
                return null;

            return await _context.Usuarios.FirstOrDefaultAsync(u => u.Id == usuarioId && u.Activo);
        }
    }
}
