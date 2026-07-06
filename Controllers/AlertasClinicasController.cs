using System.Security.Claims;
using GuiasClinicasAPI.Context;
using GuiasClinicasAPI.Options;
using GuiasClinicasAPI.DTOs.EventosClinicos;
using GuiasClinicasAPI.Models;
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
    public class AlertasClinicasController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IEventosClinicosService _eventosClinicosService;

        public AlertasClinicasController(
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

        [HttpGet]
        [Authorize(Roles = "Admin,Empresa")]
        public async Task<ActionResult<IEnumerable<AlertaClinicaResumenDto>>> GetAlertasClinicas(
            [FromQuery] int? medicoId = null,
            [FromQuery] int? pacienteId = null,
            [FromQuery] bool? leida = null,
            [FromQuery] bool? resuelta = null,
            [FromQuery] bool? soloCriticas = null)
        {
            var usuarioActual = await ObtenerUsuarioActualAsync();
            if (usuarioActual == null)
                return Unauthorized(new { mensaje = "Token inválido o expirado." });

            var query = ConstruirQueryAlertas();

            if (!User.IsInRole("Admin"))
                query = query.Where(a => a.Paciente.EmpresaId == usuarioActual.EmpresaId);

            if (medicoId.HasValue)
                query = query.Where(a => a.MedicoId == medicoId.Value);

            if (pacienteId.HasValue)
                query = query.Where(a => a.PacienteId == pacienteId.Value);

            if (leida.HasValue)
                query = query.Where(a => a.Leida == leida.Value);

            if (resuelta.HasValue)
                query = query.Where(a => a.Resuelta == resuelta.Value);

            if (soloCriticas == true)
                query = query.Where(a => a.Nivel == "alta");

            var alertas = await query
                .OrderByDescending(a => a.FechaCreacion)
                .ThenByDescending(a => a.Id)
                .ToListAsync();

            return Ok(alertas.Select(_eventosClinicosService.ConstruirResumenAlerta));
        }

        [HttpGet("mias")]
        [Authorize(Roles = "Admin,Empresa,Usuario")]
        public async Task<ActionResult<IEnumerable<AlertaClinicaResumenDto>>> GetMisAlertas(
            [FromQuery] bool? soloNoLeidas = null,
            [FromQuery] bool? soloNoResueltas = null)
        {
            var usuarioActual = await ObtenerUsuarioActualAsync();
            if (usuarioActual == null)
                return Unauthorized(new { mensaje = "Token inválido o expirado." });

            var query = ConstruirQueryAlertas()
                .Where(a => a.MedicoId == usuarioActual.Id);

            if (soloNoLeidas == true)
                query = query.Where(a => !a.Leida);

            if (soloNoResueltas == true)
                query = query.Where(a => !a.Resuelta);

            var alertas = await query
                .OrderByDescending(a => a.FechaCreacion)
                .ThenByDescending(a => a.Id)
                .ToListAsync();

            return Ok(alertas.Select(_eventosClinicosService.ConstruirResumenAlerta));
        }

        [HttpGet("poll")]
        [Authorize(Roles = "Admin,Empresa,Usuario")]
        public async Task<ActionResult<PollAlertasClinicasDto>> PollNuevasAlertas(
            [FromQuery] DateTime? desde = null,
            [FromQuery] int? ultimoId = null)
        {
            var usuarioActual = await ObtenerUsuarioActualAsync();
            if (usuarioActual == null)
                return Unauthorized(new { mensaje = "Token inválido o expirado." });

            var queryBase = ConstruirQueryAlertas()
                .Where(a => a.MedicoId == usuarioActual.Id);

            var cantidadNoLeidas = await queryBase.CountAsync(a => !a.Leida);

            if (desde.HasValue)
            {
                queryBase = queryBase.Where(a =>
                    a.FechaCreacion > desde.Value ||
                    (a.FechaCreacion == desde.Value && (!ultimoId.HasValue || a.Id > ultimoId.Value)));
            }
            else if (ultimoId.HasValue)
            {
                queryBase = queryBase.Where(a => a.Id > ultimoId.Value);
            }
            else
            {
                queryBase = queryBase.Where(a => !a.Leida);
            }

            var alertasNuevas = await queryBase
                .OrderByDescending(a => a.FechaCreacion)
                .ThenByDescending(a => a.Id)
                .Take(20)
                .ToListAsync();

            var resumenes = alertasNuevas
                .Select(_eventosClinicosService.ConstruirResumenAlerta)
                .ToList();

            return Ok(new PollAlertasClinicasDto
            {
                HayNuevasAlertas = resumenes.Any(),
                CantidadNuevas = resumenes.Count,
                CantidadNoLeidas = cantidadNoLeidas,
                FechaServidor = DateTime.UtcNow,
                UltimaFechaAlerta = resumenes.OrderByDescending(a => a.FechaCreacion).FirstOrDefault()?.FechaCreacion,
                Alertas = resumenes
            });
        }

        [HttpGet("{id:int}")]
        [Authorize(Roles = "Admin,Empresa,Usuario")]
        public async Task<ActionResult<AlertaClinicaDetalleDto>> GetAlertaClinica(int id)
        {
            var usuarioActual = await ObtenerUsuarioActualAsync();
            if (usuarioActual == null)
                return Unauthorized(new { mensaje = "Token inválido o expirado." });

            var alerta = await ConstruirQueryAlertas()
                .FirstOrDefaultAsync(a => a.Id == id);

            if (alerta == null)
                return NotFound(new { mensaje = "Alerta clínica no encontrada." });

            if (!User.IsInRole("Admin") && alerta.Paciente.EmpresaId != usuarioActual.EmpresaId)
                return Forbid();

            if (User.IsInRole("Usuario") && alerta.MedicoId != usuarioActual.Id)
                return Forbid();

            return Ok(await _eventosClinicosService.ConstruirDetalleAlertaAsync(alerta));
        }

        [HttpPut("{id:int}/marcar-leida")]
        [Authorize(Roles = "Admin,Empresa,Usuario")]
        public async Task<IActionResult> MarcarLeida(int id)
        {
            var usuarioActual = await ObtenerUsuarioActualAsync();
            if (usuarioActual == null)
                return Unauthorized(new { mensaje = "Token inválido o expirado." });

            var alerta = await _context.AlertasClinicas
                .Include(a => a.Paciente)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (alerta == null)
                return NotFound(new { mensaje = "Alerta clínica no encontrada." });

            if (!User.IsInRole("Admin") && alerta.Paciente.EmpresaId != usuarioActual.EmpresaId)
                return Forbid();

            if (User.IsInRole("Usuario") && alerta.MedicoId != usuarioActual.Id)
                return Forbid();

            alerta.Leida = true;
            alerta.FechaLectura = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpPut("{id:int}/resolver")]
        [Authorize(Roles = "Admin,Empresa,Usuario")]
        public async Task<IActionResult> Resolver(int id)
        {
            var usuarioActual = await ObtenerUsuarioActualAsync();
            if (usuarioActual == null)
                return Unauthorized(new { mensaje = "Token inválido o expirado." });

            var alerta = await _context.AlertasClinicas
                .Include(a => a.Paciente)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (alerta == null)
                return NotFound(new { mensaje = "Alerta clínica no encontrada." });

            if (!User.IsInRole("Admin") && alerta.Paciente.EmpresaId != usuarioActual.EmpresaId)
                return Forbid();

            if (User.IsInRole("Usuario") && alerta.MedicoId != usuarioActual.Id)
                return Forbid();

            alerta.Resuelta = true;
            alerta.FechaResolucion = DateTime.UtcNow;

            if (!alerta.Leida)
            {
                alerta.Leida = true;
                alerta.FechaLectura = DateTime.UtcNow;
            }

            await _context.SaveChangesAsync();
            return NoContent();
        }

        private IQueryable<AlertasClinicas> ConstruirQueryAlertas()
        {
            return _context.AlertasClinicas
                .AsNoTracking()
                .Include(a => a.Paciente)
                .Include(a => a.Medico)
                .Include(a => a.AlgoritmoSugerido)
                .Include(a => a.EventoClinico)
                    .ThenInclude(e => e.Paciente)
                .Include(a => a.EventoClinico)
                    .ThenInclude(e => e.Medico);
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
